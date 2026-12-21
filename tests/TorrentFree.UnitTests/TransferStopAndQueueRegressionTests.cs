using MonoTorrent.Client;
using TorrentFree.Models;
using TorrentFree.Services;
using Xunit;

namespace TorrentFree.UnitTests;

public sealed class TransferStopAndQueueRegressionTests
{
    [Fact]
    public async Task FailedStop_ResumesMonitoringAndCanBeRetried()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        var torrent = await StartDownloadAsync(fixture, "active.bin");

        service.StopFailure = StopFailure.StillRunning;
        await Assert.ThrowsAsync<IOException>(() => service.StopTorrentAsync(torrent));
        await AssertMonitoredAsync(torrent);

        service.StopFailure = StopFailure.None;
        await service.StopTorrentAsync(torrent);
        Assert.Equal(DownloadStatus.Stopped, torrent.Status);
        Assert.Equal(TorrentState.Stopped, Assert.Single(fixture.Engine.Torrents).State);
    }

    [Fact]
    public async Task FailedPause_ResumesMonitoringAndCanBeRetried()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        // Pausing a magnet which is still looking for metadata has to stop its manager.
        var torrent = (await service.AddTorrentAsync(
            "magnet:?xt=urn:btih:0123456789abcdef0123456789abcdef01234567&tr=http%3A%2F%2F127.0.0.1%3A9%2Fannounce"))!;
        await service.StartTorrentAsync(torrent);
        var manager = Assert.Single(fixture.Engine.Torrents);
        await CoreServiceFixture.WaitUntilAsync(() => manager.State == TorrentState.Metadata);

        service.StopFailure = StopFailure.StillRunning;
        await Assert.ThrowsAsync<IOException>(() => service.PauseTorrentAsync(torrent));
        await AssertMonitoredAsync(torrent);

        service.StopFailure = StopFailure.None;
        await service.PauseTorrentAsync(torrent);
        Assert.Equal(DownloadStatus.Paused, torrent.Status);
        Assert.Equal(TorrentState.Stopped, manager.State);
    }

    [Fact]
    public async Task StopWhichFailsAfterTheEngineStopped_CompletesAndCanRestart()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        var torrent = await StartDownloadAsync(fixture, "active.bin");

        // For example, fast-resume data could not be written because the file is locked.
        service.StopFailure = StopFailure.AfterStopping;
        await service.StopTorrentAsync(torrent);

        Assert.Equal(DownloadStatus.Stopped, torrent.Status);
        Assert.Null(torrent.ErrorMessage);
        service.StopFailure = StopFailure.None;
        await service.StartTorrentAsync(torrent);
        await CoreServiceFixture.WaitUntilAsync(() => Assert.Single(fixture.Engine.Torrents).State == TorrentState.Downloading);
    }

    [Fact]
    public async Task SeedingLimit_IsRetriedAfterAFailedStop()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        await service.InitializeAsync();
        var torrent = (await service.AddTorrentFileAsync(await fixture.PrepareTorrentAsync("seed.bin")))!;
        await service.StartTorrentAsync(torrent);
        await CoreServiceFixture.WaitUntilAsync(() => torrent.Status == DownloadStatus.Seeding);

        service.StopFailure = StopFailure.StillRunning;
        torrent.UploadedSize = torrent.TotalSize * 2;
        torrent.MaxSeedRatio = 1;
        await CoreServiceFixture.WaitUntilAsync(() => service.FailedStops > 0);
        Assert.Equal(DownloadStatus.Seeding, torrent.Status);

        service.StopFailure = StopFailure.None;
        await CoreServiceFixture.WaitUntilAsync(() => torrent.Status == DownloadStatus.Completed);
        Assert.Equal(TorrentState.Stopped, Assert.Single(fixture.Engine.Torrents).State);
    }

    [Fact]
    public async Task LoweredQueueLimit_IsRetriedAfterAFailedStop()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        var first = await StartDownloadAsync(fixture, "first.bin");
        var second = await StartDownloadAsync(fixture, "second.bin");
        second.DateAdded = first.DateAdded.AddMinutes(1);
        var secondManager = fixture.Engine.Torrents.Single(manager => manager.Torrent!.Name == "second.bin");

        service.StopFailure = StopFailure.StillRunning;
        service.UpdateQueueLimits(1, 1);
        await CoreServiceFixture.WaitUntilAsync(() => service.FailedStops > 0);
        service.StopFailure = StopFailure.None;

        await CoreServiceFixture.WaitUntilAsync(() => secondManager.State == TorrentState.Stopped);
        Assert.Equal(DownloadStatus.Queued, second.Status);
        Assert.Equal(DownloadStatus.Downloading, first.Status);
    }

    [Fact]
    public async Task StopTorrents_NeverStartsQueuedTorrentsWhichAreAlsoBeingStopped()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        service.UpdateQueueLimits(1, 1);
        var active = await StartDownloadAsync(fixture, "active.bin");
        var queued = new[] { await QueueAsync(fixture, "queued-1.bin"), await QueueAsync(fixture, "queued-2.bin") };
        var startsBefore = service.ManagerStarts;

        await service.StopTorrentsAsync([active, .. queued]);

        Assert.All([active, .. queued], torrent => Assert.Equal(DownloadStatus.Stopped, torrent.Status));
        Assert.Equal(startsBefore, service.ManagerStarts);
    }

    [Fact]
    public async Task StopTorrents_AttemptsEveryTorrentThenStartsRemainingQueue()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        service.UpdateQueueLimits(2, 1);
        var stuck = await StartDownloadAsync(fixture, "stuck.bin");
        var active = await StartDownloadAsync(fixture, "active.bin");
        var waiting = await QueueAsync(fixture, "not-selected.bin");
        service.FailOnlyFor = "stuck.bin";
        service.StopFailure = StopFailure.StillRunning;

        var error = await Assert.ThrowsAsync<AggregateException>(() => service.StopTorrentsAsync([stuck, active]));

        Assert.IsType<IOException>(Assert.Single(error.InnerExceptions));
        Assert.Equal(DownloadStatus.Downloading, stuck.Status);
        Assert.Equal(DownloadStatus.Stopped, active.Status);
        Assert.Equal(DownloadStatus.Downloading, waiting.Status);
        service.StopFailure = StopFailure.None;
    }

    [Fact]
    public async Task QueuedTorrentWaitingForMetadata_DoesNotBlockTheRestOfTheQueue()
    {
        await using var fixture = CreateFixture();
        var service = (ControlledService)fixture.Service;
        await service.InitializeAsync();
        const string hash = "0123456789abcdef0123456789abcdef01234567";
        var unavailable = new TorrentItem
        {
            InfoHash = hash,
            MagnetLink = $"magnet:?xt=urn:btih:{hash}",
            Name = "unavailable",
            SavePath = fixture.Storage.GetDefaultDownloadPath(),
            SelectedFilePaths = ["payload.bin"],
            Status = DownloadStatus.Queued,
            DateAdded = DateTime.Now.AddDays(-1)
        };
        service.Torrents.Add(unavailable);
        var ready = await QueueAsync(fixture, "ready.bin", start: false);
        var cancellation = TestContext.Current.CancellationToken;

        await service.StartQueuedTorrentsAsync().WaitAsync(TimeSpan.FromSeconds(10), cancellation);

        Assert.Equal(DownloadStatus.Downloading, unavailable.Status);
        Assert.Equal(DownloadStatus.Downloading, ready.Status);
        Assert.Equal(1, service.ManagerStarts);

        // The lookup keeps its slot, stays under user control and does not delay other commands.
        await service.StopTorrentAsync(unavailable).WaitAsync(TimeSpan.FromSeconds(10), cancellation);
        Assert.Equal(DownloadStatus.Stopped, unavailable.Status);
    }

    private static async Task AssertMonitoredAsync(TorrentItem torrent)
    {
        Assert.Equal(DownloadStatus.Downloading, torrent.Status);
        var samples = 0;
        torrent.DownloadSpeedHistory.CollectionChanged += (_, _) => Interlocked.Increment(ref samples);
        await CoreServiceFixture.WaitUntilAsync(() => Volatile.Read(ref samples) > 0);
    }

    private static CoreServiceFixture CreateFixture() => new(serviceFactory: (storage, notifications, background, clock)
        => new ControlledService(storage, notifications, background, clock));

    private static async Task<TorrentItem> StartDownloadAsync(CoreServiceFixture fixture, string name)
    {
        var torrent = await QueueAsync(fixture, name);
        await CoreServiceFixture.WaitUntilAsync(() => torrent.Status == DownloadStatus.Downloading
            && fixture.Engine.Torrents.Any(manager => manager.Torrent?.Name == name && manager.State == TorrentState.Downloading));
        return torrent;
    }

    private static async Task<TorrentItem> QueueAsync(CoreServiceFixture fixture, string name, bool start = true)
    {
        await fixture.Service.InitializeAsync();
        var torrent = (await fixture.Service.AddTorrentFileAsync(await fixture.PrepareTorrentAsync(name)))!;
        File.Delete(Path.Combine(torrent.SavePath, name));
        if (start) await fixture.Service.StartTorrentAsync(torrent);
        return torrent;
    }

    private enum StopFailure { None, StillRunning, AfterStopping }

    private sealed class ControlledService(IStorageService storage, INotificationService notifications,
        IBackgroundDownloadService background, TimeProvider clock)
        : TorrentService(storage, notifications, background, ImmediateDispatcher.Instance, clock)
    {
        private int _failedStops;
        private int _managerStarts;
        public volatile StopFailure StopFailure;
        public string? FailOnlyFor;
        public int FailedStops => Volatile.Read(ref _failedStops);
        public int ManagerStarts => Volatile.Read(ref _managerStarts);

        protected override Task StartManagerAsync(TorrentManager manager)
        {
            Interlocked.Increment(ref _managerStarts);
            return base.StartManagerAsync(manager);
        }

        protected override async Task StopManagerAsync(TorrentManager manager)
        {
            var failure = FailOnlyFor is null || manager.Torrent?.Name == FailOnlyFor ? StopFailure : StopFailure.None;
            if (failure != StopFailure.StillRunning) await base.StopManagerAsync(manager);
            if (failure == StopFailure.None) return;
            Interlocked.Increment(ref _failedStops);
            throw new IOException("Injected stop failure");
        }

        // A lookup without peers: it ends only when the service cancels it.
        protected override async Task<ReadOnlyMemory<byte>> DownloadFileSelectionMetadataAsync(
            ClientEngine engine, MonoTorrent.MagnetLink magnet, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException();
        }
    }
}
