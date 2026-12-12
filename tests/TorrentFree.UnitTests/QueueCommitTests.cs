using TorrentFree.Models;
using TorrentFree.Services;
using Xunit;

namespace TorrentFree.UnitTests;

internal static class TestPayload
{
    internal static void MarkTestPayload(this TorrentItem torrent, string path)
    {
        using var file = File.OpenHandle(path, share: FileShare.ReadWrite | FileShare.Delete);
        torrent.RecordCreatedPayload(path, PayloadIdentity.Read(file));
    }
}

public sealed class QueueCommitTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Removal_PreservesReplacementAndLegacyFilesAfterReopen(bool legacy)
    {
        await using var fixture = new CoreServiceFixture();
        var metadata = await fixture.PrepareTorrentAsync(isPrivate: true);
        var item = (await fixture.Service.AddTorrentFileAsync(metadata, startPaused: true))!;
        var path = Path.Combine(item.SavePath, "payload.bin");
        File.Delete(path);
        await fixture.Service.StartTorrentAsync(item);
        await fixture.WriteBlockAsync(item, 0, [1]);
        await fixture.Service.StopTorrentAsync(item);
        if (legacy)
        {
            item.CreatedFileIds = [];
            await fixture.Storage.SaveTorrentsAsync([item]);
        }
        await fixture.Service.DisposeAsync();
        if (!legacy)
        {
            File.Move(path, path + ".moved");
            await File.WriteAllTextAsync(path, "personal file", TestContext.Current.CancellationToken);
        }
        using var storage = new StorageService(fixture.Directory.StoragePaths);
        await using var service = new TorrentService(storage, fixture.Notifications, new Background(), ImmediateDispatcher.Instance);
        await service.InitializeAsync();
        var restored = Assert.Single(service.Torrents);
        var result = await service.RemoveTorrentAsync(restored, deleteFiles: true);
        Assert.True(result.DownloadedFilesLeftInPlace);
        Assert.True(File.Exists(path));
        if (!legacy) Assert.Equal("personal file", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task StateWriteFailure_LeavesBothQueueAndFilesRetryable()
    {
        await using var fixture = new CoreServiceFixture();
        var metadata = await fixture.PrepareTorrentAsync(isPrivate: true);
        var source = Path.Combine(fixture.Directory.Path, "payload.bin.torrent");
        metadata = metadata with { SourceFilePath = source };
        await fixture.Service.InitializeAsync();
        var block = Directory.CreateDirectory(Path.Combine(fixture.Directory.Path, "torrents.json.tmp"));
        Assert.NotNull(await Record.ExceptionAsync(() => fixture.Service.AddTorrentFileAsync(metadata)));
        Assert.Empty(fixture.Service.Torrents);
        block.Delete();
        var item = (await fixture.Service.AddTorrentFileAsync(metadata, startPaused: true))!;
        var payload = Path.Combine(item.SavePath, "payload.bin");
        item.MarkTestPayload(payload);
        block.Create();
        Assert.NotNull(await Record.ExceptionAsync(() => fixture.Service.RemoveTorrentAsync(item, true, true)));
        Assert.Same(item, Assert.Single(fixture.Service.Torrents));
        Assert.True(File.Exists(source));
        Assert.True(File.Exists(payload));
        block.Delete();
        using var other = new StorageService(fixture.Directory.StoragePaths);
        Assert.Equal(item.Id, Assert.Single(await other.LoadTorrentsAsync()).Id);
        await fixture.Service.RemoveTorrentAsync(item, true, true);
        Assert.Empty(fixture.Service.Torrents);
        Assert.False(File.Exists(source));
        Assert.False(File.Exists(payload));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Preview_IsNotSavedOrStartableUntilConfirmed(bool confirm)
    {
        await using var fixture = new CoreServiceFixture();
        var metadata = await fixture.PrepareTorrentAsync(isPrivate: true);
        var item = (await fixture.Service.AddTorrentFileAsync(metadata, awaitingSelection: true))!;
        var files = await fixture.Service.GetTorrentFilesAsync(item, TestContext.Current.CancellationToken);
        Assert.False(item.CanStartInBulk);
        await fixture.Service.StartTorrentAsync(item);
        Assert.Equal(DownloadStatus.Paused, item.Status);
        Assert.Empty(await fixture.Storage.LoadTorrentsAsync());
        if (confirm)
        {
            await fixture.Service.SetTorrentFileSelectionAsync(item, files.Select(f => f.Path).ToArray());
            Assert.True(item.CanStartInBulk);
            Assert.Single(await fixture.Storage.LoadTorrentsAsync());
        }
        else
        {
            await fixture.Service.RemoveTorrentAsync(item);
            Assert.Empty(await fixture.Storage.LoadTorrentsAsync());
            Assert.NotNull(await fixture.Service.AddTorrentFileAsync(metadata, startPaused: true));
        }
    }

    [Theory]
    [InlineData("de-AT", "de-DE")]
    [InlineData("de-CH", "de-DE")]
    [InlineData("nl-BE", "nl-NL")]
    [InlineData("it-CH", "it-IT")]
    [InlineData("no-NO", "nb-NO")]
    [InlineData("pt-PT", "pt-BR")]
    [InlineData("zh-SG", "zh-CN")]
    [InlineData("zh-Hant", "zh-Hant")]
    [InlineData("fr-CA", "fr-CA")]
    public void SelectsCompatibleResourceCulture(string region, string expected)
    {
        var culture = System.Globalization.CultureInfo.GetCultureInfo(region);
        Assert.Equal(expected, LocalizationResourceManager.ResourceCulture(culture).Name);
    }

    [Fact]
    public void DiagnosticSummary_ExcludesPathsUrlsAndExceptionText()
    {
        Assert.True(DiagnosticLog.IsSupportLine("HRESULT=0x80004005"));
        Assert.True(DiagnosticLog.IsSupportLine("2026-12-12T08:09:30+00:00 thread=1 Import.Magnet"));
        Assert.False(DiagnosticLog.IsSupportLine("HRESULT=0x80004005 /private/path"));
        Assert.False(DiagnosticLog.IsSupportLine("magnet:?xt=secret"));
        Assert.False(DiagnosticLog.IsSupportLine("2026-12-12T08:09:30+00:00 thread=1 Import.File secret"));
    }

    [Fact]
    public void SortingAndFiltering_KeepTheUnderlyingQueueOrder()
    {
        System.Collections.ObjectModel.ObservableCollection<TorrentItem> items = [];
        using var list = new DownloadListViewModel(items);
        for (int j = 10; j > 0; j--) items.Add(new TorrentItem { Name = $"item {j}", TotalSize = j });
        list.OrderByColumnCommand.Execute("Size");
        Assert.Equal(1, list.DisplayTorrents[0].TotalSize);
        list.OrderByColumnCommand.Execute("Size");
        Assert.Equal(10, list.DisplayTorrents[0].TotalSize);
        list.DownloadSearchText = "item 1";
        Assert.Equal(2, list.DisplayTorrents.Count);
        items.Add(new TorrentItem { Name = "item 12", TotalSize = 12 });
        Assert.Equal(12, list.DisplayTorrents[0].TotalSize);
        Assert.Equal(10, items[0].TotalSize);
        Assert.Equal(11, items.Count);
    }

    [Fact]
    public void FileAvailabilityAndDeletePreview_RefreshAfterMove()
    {
        using var scratch = new CoreTestDirectory();
        var item = new TorrentItem { Name = "book", Status = DownloadStatus.Completed, Progress = 100, SavePath = scratch.Path };
        var path = item.DownloadedFilePath;
        File.WriteAllBytes(path, [1, 2, 3]);
        item.MarkTestPayload(path);
        Assert.True(item.CanOpenDownloadedFile);
        Assert.Equal((1, 3L), DeleteTorrentDialogViewModel.DescribePayload(item));
        File.Move(path, path + ".moved");
        Assert.False(item.RefreshFileAvailability());
        File.WriteAllBytes(path, [4, 5, 6]);
        Assert.Equal((0, 0L), DeleteTorrentDialogViewModel.DescribePayload(item));
    }

    private sealed class Background : IBackgroundDownloadService
    {
        public bool Start() => true;
        public void Stop() { }
    }
}
