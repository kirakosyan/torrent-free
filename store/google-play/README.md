# Google Play listing

## Version 1.26.0

Production **1.26.0 / code 34** entered **Changes in review on December 12, 2026** and completed the automated quick checks. Google confirmed review is underway. Full rollout in all 178 targeted countries and regions is configured with managed publishing off. Play accepted 26 translations, five new phone screenshots, the R8 map and matching native symbols. [Localized notes](release-notes-1.26.0.txt) · [Release evidence](../microsoft-store/release-notes-1.26.0.md)

Package `com.torrentfree.app`, listed as **Torrent Client - Downloader**.

## Version 1.25.3

Production submission **26** entered review November 18, 2026 at **20:22 Europe/Oslo**. Version **1.25.3** (code **33**) is set to roll out to 100% in all targeted countries after approval. Managed publishing is off. Play accepted release notes in 26 languages, the embedded R8 map and the matching native debug symbols. The app-level trader-status declaration remains outstanding. [Localized release notes](release-notes-1.25.3.txt) · [Package qualification](../microsoft-store/release-notes-1.25.3.md)

## Version 1.25.2

Production release **15**, version **1.25.2** (code **32**), was submitted on November 18, 2026 at 19:13 Europe/Oslo as **submission 25**. The production change was removed from review after the immediate-stop failure reproduced on Windows. The held release was discarded before submitting 1.25.3. The bundle includes the R8 map and has matching native debug symbols attached. Play accepted release notes in 26 languages.

This update removes Android donations to address the Payments policy notice. The app-level trader-status declaration remains outstanding. Play allowed the release to proceed through its deferral option. [Localized release notes](release-notes-1.25.2.txt) · [Package verification](../microsoft-store/release-notes-1.25.2.md)

## Version 1.25.1 (submitted November 15, 2026)

**1.25.1 / code 31** reached production, verified November 18. Submission **24**, production release **14**, was
submitted at **20:55 Europe/Oslo**. Full rollout retains all 178 targeted
countries/regions; managed publishing is off. Play accepted all 26 localized
notes, embedded R8 mapping and matching native debug symbols. Preview reported
zero newly unsupported devices. Notes are in `release-notes-1.25.1.txt`; see the
[release record](../microsoft-store/release-notes-1.25.1.md) for hashes and qualification.

## Version 1.24 (verified November 15, 2026)

**1.24 / code 29** was submitted to production on **November 7, 2026 at 20:28
Europe/Oslo** as submission **23**. It is **Published**, with the console reporting
publication on **November 10, 2026**. Full rollout covers all existing targeted
countries. Managed publishing is off. Play accepted all 26 release notes,
embedded R8 mapping, and native debug symbols. The bundle retains API 23 minimum
and targets API 36. See the [1.24 release record](../microsoft-store/release-notes-1.24.md).

## Version 1.23

**1.23 / code 28** was submitted on **October 8, 2026 at 22:47 Europe/Oslo
(20:47 UTC)**, submission **22**, production release **12**. Status: **In review**;
initial automated checks were still running. Full rollout is requested across the
existing 178 countries/regions. Managed publishing is off, so approval triggers
publication. **1.23 went live on October 9, 2026**, verified November 7.

Adds torrent file selection, search, saved choices, selected-file progress and a
responsive mobile picker. All 26 release notes, embedded ReTrace mapping and
matching native debug symbols were accepted. The preview confirms zero newly
unsupported devices. **Android 6.0 / API 23 is retained**; the owner approved
disabling the optional installer check, while Play app signing remains enabled.
Superseded 1.21/1.22 tags and artifacts remain unchanged and were never submitted.
See the [1.23 release record](../microsoft-store/release-notes-1.23.md).

## Previous release history

**1.19 / code 24** fixes the shared-folder deletion regression affecting Android
and Windows. Its signed AAB, R8 mapping and matching native symbols are validated
and retained under `artifacts/store-1.19/`, with upload copies in `C:\temp`.
**Submitted and in review**, submission **21**, production release **11**, on
**October 2, 2026 at 22:30 Europe/Oslo (20:30 UTC)**. The code-24 AAB, all 26
localized release notes, embedded ReTrace mapping and matching native debug symbols
were accepted. Full rollout (100%) was requested across the existing targeted
countries. Managed publishing is off, so publication follows approval automatically.
The initial automated checks were still running when submission was confirmed.
Version 1.19 is **not live yet**.
See the [1.19 release record](../microsoft-store/release-notes-1.19.md).

**1.18 / code 23 is now live**, verified in Play Console during preparation of
1.19 on October 2. Production shows 100% rollout to 178 countries/regions and
Publishing overview reports the last publication on October 2.

Version **1.18** (code **23**) was submitted for production review on **October 1,
2026**, at **23:23 Europe/Oslo** (21:23 UTC), as submission **20**, production release
**10**. Submission activity now shows **Published**, verified October 2.
All 26 localized release notes, ReTrace mapping and
matching native debug symbols for both supported ABIs were accepted. The rollout
is 100% across the existing 178 countries/regions. Managed publishing remains off.
See the [1.18 release record](../microsoft-store/release-notes-1.18.md).

The earlier version **1.17** (code **22**) was published on September 30,
2026 and verified at 100% rollout in Play Console on October 1, 2026. It was
submitted to production on September 29, 2026.

## Listing text

`listings/<play-locale>/` holds `title.txt` (30 characters), `short_description.txt`
(80) and `full_description.txt` (4,000) for every Play Console language. They are
generated from `store/listing-text/*.json` by `python store/build_listings.py`, which
also checks the length limits. The Play default language is en-GB (filled from the
English text). One Spanish translation covers `es-419` and `es-ES`. Ukrainian is available for the Android store listings only.

`release-notes-1.26.0.txt` uses Play Console's multi-language format. Verify 26 accepted languages and check that no unrelated changes are queued for production.

## Graphics

- Feature graphic: `feature_graphic_1024x500.png` in the repository root
  (`store/tools/feature-graphic.ps1` rebuilds it from a phone screenshot).
- The five [phone screenshots](screenshots/phone) for 1.26.0 are 1080 × 1920 captures of the Android interface with sample data. They show the queue, file picker, search, completed transfers and settings. The captioned 1.16 assets and the framing script use the earlier layout.
- Tablet screenshots: none. Earlier listings used Windows screenshots here; Play expects
  Android tablet UI, so leave this section empty until real tablet captures exist.

Use redistributable examples such as Linux images, public maps and creative tools. Avoid personal filenames or download links in public screenshots.

## Release

Build the signed AAB as described in `.codex/AGENTS.md`, upload it to the production track
with `release-notes-1.26.0.txt`, and upload the matching native debug symbols ZIP.
