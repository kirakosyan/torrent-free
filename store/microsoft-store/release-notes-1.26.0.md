# Torrent Client App 1.26.0

Windows package 1.26.0.0 for x64 and ARM64. Android build 34 for Google Play and Huawei AppGallery.

## Changes

- Removing a transfer keeps files unless the user opts in. The client verifies downloaded file identities and preserves unverified and older files. Removal commits the queue before deleting user files.
- Canceling a new import discards the preview. The selected files must be saved before downloads can start. A failed queue save leaves an import or removal retryable.
- The responsive transfer list shows compact progress, speed and status with expandable details. Sort by name, size or status. Bulk controls apply to the filtered list.
- The confirmation dialog scrolls on short screens. Error feedback, Android sharing, accessibility and language fallback have been updated.
- Queue restoration publishes one batch. Local support summaries exclude exception text, file paths and links.
- Android stops its timed-out foreground service immediately and tracks the network handle across callbacks.

## Release evidence

[PR #64](https://github.com/kirakosyan/torrent-free/pull/64) merged as [`57301681d705630d5e73f102dcdde141dbbc27e5`](https://github.com/kirakosyan/torrent-free/commit/57301681d705630d5e73f102dcdde141dbbc27e5). The annotated [`v1.26.0`](https://github.com/kirakosyan/torrent-free/tree/v1.26.0) tag points to the clean checkout used to build all four packages. All 578 local .NET Release tests and 13 Store tests passed. Both CI runs on the final PR revision passed, followed by [all six jobs on main](https://github.com/kirakosyan/torrent-free/actions/runs/48955965120).

| Package | SHA-256 |
| --- | --- |
| TorrentFree_1.26.0.0_x64.msix | `3a142e6a3bd77cfa54fa20e30bd076f412811b471473cb688c089b9d05f31aee` |
| TorrentFree_1.26.0.0_arm64.msix | `e0987d3d7727e4ac2e1108666ca0ec4ffd73fbd9f7d78605cc5557fe828bd22a` |
| com.torrentfree.app-v1.26.0-code34.aab | `25c8510a6b8dafffc0e517c40b6b5337ac24da27590b264f6781b70f7419e789` |
| com.torrentfree.app.huawei-v1.26.0-code34.apk | `55377bd2b018dc0c03f3830b5e4a937c6695c38bf8631155f8eb3215989ee7d1` |

Both Windows packages passed MakeAppx extraction, payload, identity, architecture and manifest checks with 24 UI languages. Partner Center validated both packages. Its notification activation warnings apply to Xbox, which is excluded. The Windows x64 development build was checked with an isolated queue and a removal dialog that retained files by default. The final MSIX packages were inspected offline.

Android version 1.26.0, code 34 targets API 36 with a minimum of 23. The Play AAB includes ARM64 and x86-64. The AppGallery APK includes ARM64 only. The package identities, signatures, previous signing certificates, architectures, R8 mapping and symbol build IDs were checked. The Play bundle passed bundletool validation. Both mappings, matched native symbol archives, Windows managed symbols and package checksums are retained in the private release directory.

On the API 36 emulator, a development install hit a startup ANR. Three timed cold starts of the optimized build took 2.26–2.51 seconds without another ANR. Both valid and invalid shared magnet links reached the appropriate prompts. An isolated fixture encountered an Android label layout exception when changing languages after programmatic view capture. Switching between English, German, Norwegian and Arabic through Settings worked in the regular optimized build. Device-specific splits from the final AAB, signed locally for testing, launched in 3.19 seconds and restored the sample queue. The installed splits rejected an invalid magnet and held a valid link for confirmation. Physical ARM64 devices and a Store-delivered upgrade remain untested. The earlier Java interop crash requires follow-up in Play vitals.

## Store submissions on December 12, 2026

- Microsoft Store submission **24** (`1152921505702686238`) entered **certification** with automatic publication enabled. After a processing timeout, the identical ARM64 file validated on retry. A new export verified the descriptions, search terms, feature text, release notes, six new screenshots and translated captions across all 31 locale columns. US English starts with dark transfer details. The other 30 start with the light queue. All six captions match their image IDs, with logo settings and unrelated fields unchanged.
- Google Play production release **1.26.0**, code **34** (production track release record **17**) entered **Changes in review**. Google confirmed review was underway after automated quick checks. Managed publishing is off. The full rollout targets all 178 previously selected countries and regions. The console accepted the embedded R8 map, matching native symbols, [26 release notes](../google-play/release-notes-1.26.0.txt), 26 short descriptions, 26 full descriptions and the new five-image phone gallery.
- [Huawei AppGallery](../huawei-store/release-notes-1.26.0.md) version record **2103825685951850752** entered **Reviewing** with immediate publication on approval for the previously selected 198 countries and regions.

These are submission states. None of the three consoles had confirmed public availability of 1.26.0 at the last check.
