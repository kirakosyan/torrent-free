# Microsoft Store listings

## Version 1.26.0

Submission **24** (`1152921505702686238`) entered **certification on December 12, 2026** with both **1.26.0.0** x64 and ARM64 packages validated. Publication is automatic on approval. A fresh export verified 31 locale columns, six current app screenshots with translated captions, new descriptions and keywords, and preserved logos. [Release evidence](release-notes-1.26.0.md)

## Version 1.25.3

Submission **23** (`1152921505702441783`) entered certification on November 18, 2026 with the validated **1.25.3.0** x64 and ARM64 packages. The publisher selected automatic publication after certification. A fresh export confirmed that only the release notes changed across the 31 locale columns covering 24 languages. Both held 1.25.2.0 packages were removed from the submission. [Release record](release-notes-1.25.3.md)

## Version 1.25.2

Submission **23** (`1152921505702441783`) entered **certification** on November 18, 2026. MSIX **1.25.2.0** targets x64 and ARM64. Certification was canceled after an immediate-stop failure reproduced on Windows. Partner Center showed **In draft** for submission 23 and submission 22 remained live. The final export matched the new release notes in all 31 locale columns, with every other field identical. [Release record](release-notes-1.25.2.md)

## Version 1.25.1 (submitted November 15, 2026)

**1.25.1 / build 31 / MSIX 1.25.1.0 (x64 and ARM64)** reached the Store as
submission **22** (`1152921505702410872`), verified November 18.
Both packages validated. Export comparison verified only release notes changed
across 24 languages (31 populated locale columns); all other text and assets were
preserved. Localized notes are in `release-notes-1.25.1.json`; see the
[release record](release-notes-1.25.1.md) for hashes, smoke tests and source traceability.

## Version 1.24 (verified November 15, 2026)

**1.24 / build 29 / MSIX 1.24.0.0 (x64 and ARM64)** was submitted on
**November 7, 2026** as submission **21** (`1152921505702342637`). Partner Center
now shows it as the **live** Store presence. Both
packages validated. A fresh export verified all 31 localized release notes and
preserved the remaining listing fields and assets. Desktop and Windows Team
availability were retained. See the [1.24 release record](release-notes-1.24.md).

## Version 1.23

**1.23 / build 28 / MSIX 1.23.0.0 (x64 and ARM64)** was initially submitted on
**October 8, 2026**, submission **20** (`1152921505702078202`). Microsoft rejected
the legacy search keyword `torrent free` under policy **10.1.3 Search Terms**.

**Resubmitted October 9, 2026**, with **In certification** verified at
**09:36 Europe/Oslo**. **1.23 is live**, verified November 7, 2026.
All 31 languages use `file download` instead of the
rejected keyword and `Torrent Client App` as the sort title. A fresh export
confirmed every other listing field and asset was preserved. Reviewer notes
explain the correction. The same validated packages, hashes and v1.23 tag are
retained; this listing-only correction required no rebuild or version increase.

Adds torrent file selection, search, saved choices, selected-file progress and a
responsive picker. Both packages validated. All 31 localized notes were verified
against a fresh export, with every other field and image unchanged. Certification
instructions describe the new file-selection workflow. Existing availability and
mandatory-update settings are preserved; Xbox remains unchecked.
See the [1.23 release record](release-notes-1.23.md).

## Previous release history

**1.19 / build 24 / MSIX 1.19.0.0** was submitted for x64 and ARM64 on
**October 2, 2026**, as submission **19** (`1152921505702031669`). Partner Center
shows **In certification**, with pre-processing underway, verified at **22:36
Europe/Oslo (20:36 UTC)**. Both packages validated; the Xbox toast-extension warning
does not affect this release because Xbox availability is unchecked. Desktop and
Windows Team availability, mandatory-update settings and automatic publication
after certification are preserved. Version 1.19 is **not live yet**.

All 31 localized release notes were verified against a fresh export. The initial
notes-only import cleared optional feature/search fields and the logo override;
these were restored before submission. The final export differs from the original
only in `ReleaseNotes`, including unchanged screenshots, captions and asset order.
Certification testing notes describe the 1.19 deletion fix. Submitted packages
remain under `artifacts/store-1.19/` / `C:\temp\torrentfree-1.19-msix`.
The deletion fix, package hashes and validation are in the
[1.19 release record](release-notes-1.19.md). **1.18 remains live.**

Version **1.18** (build **23**, MSIX **1.18.0.0**) was submitted with x64 and ARM64
packages as submission **18** (`1152921505702024112`) on **October 2, 2026 at
00:43 Europe/Oslo** (October 1 at 22:43 UTC). Certification has passed, verified on
**October 2 at 01:14 Europe/Oslo** (October 1 at 23:14 UTC). Version **1.18.0.0 is
now live**, published October 2 Europe/Oslo (October 1 UTC), and verified on
**October 2 at 01:33 Europe/Oslo** (October 1 at 23:33 UTC). Partner Center confirms
submission 18 is the current Store presence; its live package details list x64 and
ARM64 **1.18.0.0**. The exact publication timestamp is not shown. The update has
localized release notes for all 31 existing listing languages, mapped from the
24 app languages. See [release notes, validation and release record](release-notes-1.18.md).

The previous release, **1.17.0.0**, was verified live in Partner Center on October 1,
2026. Submission 17 (`1152921505702004251`) was submitted on September 29, 2026;
its exact publication date has not been verified. See the [1.17 release record](release-notes-1.17.md).

## Listing text and screenshots

Edit the translated source in `store/listing-text` and run `python store/build_listings.py`. The generator checks length limits and writes `listings.csv`, `release-notes-1.26.0.json`, `screenshot-captions.json`, `STORE_DESCRIPTION.md` and the Google Play files.

Use a fresh Partner Center export with `store/tools/ms_listing_import.py`. Keep all unrelated text and the `OverrideLogosForWin10` flag. Omit asset and caption rows unless the gallery is changing. For new screenshots, save the six English images first, then export again and use `--refresh-assets` with that export. Check the English order before distributing those captions. After saving, export once more and verify the asset IDs and their associated captions in every column. Partner Center can change the order of existing assets during import.

The [1.26.0 gallery](screenshots/1.26.0) contains Windows app views rendered at 2974 × 1799 with isolated sample transfers. The numbered files match the keys in the caption list.

| Image | View |
| --- | --- |
| 01 | Transfer queue, progress and controls |
| 02 | File picker and selected size |
| 03 | Dark theme with expanded speed graphs |
| 04 | Search results |
| 05 | Completed transfers and folder access |
| 06 | Wi-Fi, language, theme and location settings |

The US English export orders the images 03, 01, 04, 05, 02, 06. The other 30 use 01 through 06. The older light and dark sets are retained for historical comparison.

To capture new screenshots without touching the Store app's queue, run a Debug build
with `TORRENTFREE_DATA_DIR` pointing at an empty folder; Debug builds honour it and
keep all state and downloads there.

### Partner Center settings

- **Device families:** keep Windows 10/11 Desktop and Windows 10 Team (Surface Hub);
  clear Mobile and Holographic, which cannot run a full-trust desktop app.
- **Sort title:** `Torrent Client App`, matching the current product title.
- **Search terms:** use relevant terms such as `file download`. Microsoft rejected
  the legacy `torrent free` keyword under policy 10.1.3 on October 8, 2026; do not
  restore it in future imports. Keep at most seven distinct terms per language.
- **Listing languages:** one listing per app language, plus the regional listings older
  submissions created (`ar-ae`, `en`, `es-es`, `fr-fr`, `hi-in`, `ru-ru`, `tr-tr`); the
  import fills those with the matching language's text.
- The existing *Dark screenshots vs light (1.16)* draft uses older UI. Leave it inactive. For a future experiment, compare the light queue with the file picker in first position using the same current screenshots, keywords and descriptions. Use a 50/50 split within one locale and compare acquisitions per product page visit after the experiment reaches its sample target. Track search impressions separately from conversion.

## Build an update

Bump `AppDisplayVersion` and `AppBuildNumber` in the app project, align the Windows
manifest and version metadata test, then run the core tests. Build each supported
architecture separately:

```powershell
rtk proxy dotnet test --project tests/TorrentFree.UnitTests/TorrentFree.UnitTests.csproj -c Release

foreach ($architecture in @('x64', 'arm64')) {
    rtk proxy dotnet publish src/TorrentFree/TorrentFree.csproj `
        -f net10.0-windows10.0.19041.0 -c Release `
        -p:WindowsStoreBuild=true -p:RuntimeIdentifier=win-$architecture `
        -p:Platform=$architecture -p:SelfContained=true `
        -p:PublishSingleFile=false -p:PublishReadyToRun=false `
        -p:WindowsPackageType=MSIX -p:GenerateAppxPackageOnBuild=true `
        -p:AppxPackageSigningEnabled=false -p:AppxSymbolPackageEnabled=false `
        -p:UapAppxPackageBuildMode=SideloadOnly -p:AppxBundle=Never
    if ($LASTEXITCODE -ne 0) { throw "Packaging failed for $architecture" }
}
```

`WindowsStoreBuild` limits the MAUI app's restore to Windows without overriding
the Core project's `net10.0` target. The packaging mode above produces standalone
MSIX files accepted by Partner Center, avoiding the optional upload-container
and symbol-generation tools. Microsoft signs the packages after certification;
these unsigned files are for Store upload, not direct installation.

Before uploading, verify each MSIX manifest has the expected Store identity,
increased version, correct architecture, and all 24 languages. Upload both
architecture packages to the same update and wait for validation before submitting
for certification.

## Listing imports

1. Upload the six **light** screenshots to the en-us listing in the new submission (the
   first upload replaces an existing slot) and save.
2. Export listings, then build the import from that export:

   ```powershell
   python store/tools/ms_listing_import.py "<export.csv>" "<import.csv>"
   ```

   Every language gets the new text, 14 features, up to seven search terms, the sort title,
   the en-us screenshot URLs and its own captions. Missing languages are added as new
   columns and regional duplicates (`es-es`, `fr-fr`, `hi-in`, `ru-ru`, `tr-tr`, `ar-ae`,
   `en`) receive the matching language's text.
3. Choose **Import listings → Upload .csv**. Partner Center saves the languages one by
   one; keep the page open until it finishes.

The exported CSV still carries `SearchTerm1`–`SearchTerm7`. The MSIX package manifest
controls the languages shown under **Languages supported in packages**; the CSV controls
the customer-facing listing text for each language.

## Store update error 0x80073CFB on a development PC

A loose development registration can use the same package identity as the Store
app. Windows then refuses to replace it with a Store package. In the AppX
deployment log, this appears as "Another user has already installed an unpackaged
version of this app." The message can also occur for a development registration
belonging to the current user.

Confirm the cause before removing anything:

```powershell
Get-AppxPackage -Name '9971ArmenKirakosyan.TorrentClientApp' `
    -PackageTypeFilter Main,Bundle,Framework,Resource |
    Format-List PackageFullName,IsDevelopmentMode,InstallLocation,SignatureKind
```

For this conflict, `IsDevelopmentMode` is `True` and `InstallLocation` points to a
build directory, such as `bin\Debug\...\AppX`, rather than `WindowsApps`.

Close Torrent Client and back up `%LOCALAPPDATA%\TorrentFree` and
`%LOCALAPPDATA%\Packages\9971ArmenKirakosyan.TorrentClientApp_5yzvegktgaz4g`.
Remove only the confirmed development registration for the current user, retaining
its app data:

```powershell
$developmentPackages = Get-AppxPackage -Name '9971ArmenKirakosyan.TorrentClientApp' `
    -PackageTypeFilter Main,Bundle,Framework,Resource |
    Where-Object { $_.IsDevelopmentMode }
$developmentPackages | ForEach-Object {
    Remove-AppxPackage -Package $_.PackageFullName -PreserveApplicationData
}
```

Then install Torrent Client App again from Microsoft Store, or run:

```powershell
winget install --id 9NNX2ZTPXC26 --exact --source msstore
```

Verify `IsDevelopmentMode` is `False`, `SignatureKind` is `Store`, and the installed
version is current. If a different Windows account owns the conflicting
development registration, remove it from that account after preserving its data;
do not remove packages for all users indiscriminately.

Users with an ordinary Store installation do not need to uninstall or clear data.
They can use Microsoft Store's Library/Downloads update action. This registration
conflict is local to PCs that have installed a development build under the Store
identity; increasing the Store version cannot fix it. Windows Debug builds now run
unpackaged to avoid creating such registrations, while Release packaging retains
the Store identity required for in-place updates.
