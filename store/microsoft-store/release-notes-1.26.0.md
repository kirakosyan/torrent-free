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

Preparing for distribution. Record the final source, package hashes, validation and store decisions here after qualification.
