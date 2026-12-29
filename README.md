# WeaveFXP

WeaveFXP is a self-hosted FXP client with a dark web UI, a headless transfer
engine and a JSON API. It is built for site-to-site racing, manual browsing and
automation from tools on your LAN.

The app runs as one executable. Start `WeaveFXP.exe`, open the web UI, and the
engine runs in the same process.

<img width="2552" height="1274" alt="image" src="https://github.com/user-attachments/assets/e33d9bc4-8c23-4e71-a291-942f81c1a47a" />

<img width="2552" height="1274" alt="image" src="https://github.com/user-attachments/assets/40e7a846-3320-4c74-bc23-4db16cb6ebd9" />

<img width="2552" height="1274" alt="image" src="https://github.com/user-attachments/assets/23256831-e918-4b93-9131-5abb248e8bed" />

## Download And Start

The source is at **v1.0.5**. Download prebuilt packages from [GitHub Releases](https://github.com/Bl4DiEDiEBL4/WeaveFXP/releases/latest).

Choose the release for your machine:

- Windows: `WeaveFXP-v<version>-win-x64.zip`
- Linux PC/server: `WeaveFXP-v<version>-linux-x64.zip`
- Linux ARM64: `WeaveFXP-v<version>-linux-arm64.zip`

1. Download the release for your platform.
2. Extract the executable into its own folder, for example `D:\WeaveFXP`.
3. Start `WeaveFXP.exe` on Windows or `WeaveFXP` on Linux.
4. Open the web UI:

```text
http://127.0.0.1:8788
```

On first start WeaveFXP creates a `data` folder next to the executable. That
folder contains settings, sites, queue history, release checks and logs.

On Linux, make the binary executable:

```bash
chmod +x WeaveFXP
./WeaveFXP --no-browser --urls http://0.0.0.0:8788
```

## LAN And API Access

The web UI and API use the same listener. For LAN access, bind to all interfaces:

```bat
WeaveFXP.exe --urls http://0.0.0.0:8788
```

Then connect from another computer with:

```text
http://<this-pc-ip>:8788
```

Set the API password in Settings. API calls use:

```text
X-WeaveFXP-API-Key: <password>
```

The API documentation page inside the app contains ready-to-use examples for
health, sites, browsing, FXP, spread/race jobs, downloads, logs, history and
maintenance.

## Features

- Dashboard with engine status, queue pressure, throughput and recent activity.
- Multi-tab FTP browser with remote and local browsing.
- Right-click action shell for browser rows, queue rows and logs.
- Site manager with sections, groups/affils, completion markers, skiplist and
  order list settings.
- Site-to-site FXP with PASV/EPSV, PRET, SSCN/CPSV, TLS data handling and XDUPE.
- Race jobs with target-aware duplicate skipping before transfer start.
- Bounded automatic retries for incomplete directional and mesh races. Under
  **Settings → Transfers → Racing**, choose **Retry incomplete race (extra attempts)**
  (default 3; 0 disables) and **Wait between retries (seconds)** (default 30).
  A retry rechecks the destination, refreshes file-attempt limits and keeps the same
  job/history. Successful races and cancelled jobs are not automatically retried.
  JSON settings: `incomplete_race_retries` (0–20) and
  `incomplete_race_retry_delay_seconds` (1–3600).
- Race completion uses SFV entries, ZIP counts from file_id.diz or stable listings. Status folders are ignored.
- Read-only late-completion verification after destination occupancy, plus a
  separate **Recheck** action for failed races. The completion recheck window
  defaults to 300 seconds; `race_completion_recheck_seconds` accepts 0-3600,
  with 0 disabling additional waiting. Verification does not retry uploads.
- Queue actions: start, pause, stop, cancel, retry, restart and remove.
- History pages for transfer jobs and release checks.
- System/API/FTP/transfer logs.
- Windows tray icon with status, notifications and stop/quit actions.
- Plain JSON API for integrating external race managers and scripts.

## Build From Source

Requirements:

- .NET 8 SDK

Run from the repository root:

```powershell
dotnet run --project WeaveFxp.Web
```

The development server listens on `http://127.0.0.1:8788` unless overridden with
`--urls` or `WEAVEFXP_URL`.

## Publish Releases

Windows:

```bat
publish.bat
publish.bat win-x64
publish.bat win-x64 linux-x64 linux-arm64
```

The Windows script builds and packages all requested runtimes in temporary staging
first. Only an instance running from the exact destination executable blocks
publishing; a separate preview may stay open. Existing runtime data is left in
place, and a failed restore or compilation leaves the existing releases intact.

Linux/macOS shell:

Requires the .NET SDK and Python 3. Builds and packages are staged before current
artifacts are replaced; runtime data stays in its existing directory.

```bash
./publish.sh
./publish.sh linux-x64 linux-arm64 win-x64
```

The publish scripts create:

```text
Release\win-x64\WeaveFXP.exe
Release\linux-x64\WeaveFXP
Release\linux-arm64\WeaveFXP
Release\zips\WeaveFXP-v1.0.5-win-x64.zip
Release\zips\WeaveFXP-v1.0.5-linux-x64.zip
Release\zips\WeaveFXP-v1.0.5-linux-arm64.zip
```

Ship the zip for the target platform. Runtime `data` is not included in release
zips and is created on first start.

The version is set in `Directory.Build.props` for both the engine and web app.
See [version history](docs/versioning.md) for the existing releases and numbering.

## Data Folder

Default:

```text
data\
```

Override by setting:

```bat
set WEAVEFXP_STATE=D:\WeaveFXP\data\state.json
```

## Changelog

### v1.0.5 - 2026-12-29

- Use ZIP counts from file_id.diz to wait for all expected parts, even when the DIZ itself is skipped.
- Keep missing ZIP parts in the race inventory so disappearing files cannot cause premature completion.
- Recheck completed SFV releases without requiring a server completion folder; status folders no longer decide race completion.
- Show race file counts on the first line and transferred data and speed on the second line.
- Made the Race Actions dialog more compact, with aligned site controls and no horizontal scrolling.

### v1.0.4 - 2026-11-17

- Fixed freezing when retrying many failed races; retries now follow the race limit and new races get priority.
- Stopped repeated retries on disk-full errors and fixed stuck directory listings.
- Fixed race completion checks, duplicate retry loops and incorrect file counters.
- Show the complete SFV file list with transfer status and whether each file was uploaded by this client.
- Improved FTP/FTPS transfers, filename handling and skiplist rules.
- Added prepared races and per-race site controls.
- Improved the settings layout and readability on 1080p screens.
- Fixed Windows console startup and preserved existing data when publishing fails.

### v1.0.3 - 2026-10-20

- Fixed FTP/FTPS uploads failing with receive idle timeouts.
- Fixed browser refresh flashing and losing selections during transfers.
- Queued manual transfers now wait for Start instead of starting immediately.
- Races and mesh transfers retry missing or size-changed files, including with destination precheck disabled.
- Fixed false race completion and duplicate retries caused by stale or failed directory listings.
- Virtual completion/status folders are no longer scanned as release directories.
- Added a configurable history limit, defaulting to 1,000 finished jobs. Older entries are removed; running and queued jobs are preserved.

### v1.0.2 - 2026-09-10

- Added native `SITE SEARCH` in the UI and API; recursive scanning is explicitly opt-in with `recursive: true`, with no automatic fallback on unsupported servers.
- Added manual queue Move up/Move down and Remove all, shared site/login limits, per-site local queues and cancellation when disconnecting a site pane.
- Added live local SFV folder banners and CRC32 calculation during downloads to accelerate final verification.
- Added a shared mesh scoreboard with cross-race priority, equal-score rotation, route-speed-aware scheduling and shared destination-file claims.
- Corrected in-progress 553/X-DUPE handling, fresh-listing completion checks and source failover without treating permission refusals as successful duplicates.
- Share released site capacity with newly announced races while allowing a single race to use all configured transfer slots.
- Removed blocking destination setup from the announce path and let the first transfer create its required directory safely.
- Kept site sessions warm, paced connection warm-up and corrected poll timing to reduce announce-to-first-STOR latency.
- Prioritized hot root listings, refreshed nested directories separately and retried growing or upload-busy source files sooner.
- Improved completion detection so releases completed by another racer stop promptly instead of idling for a minute or becoming false failures.
- Added global SOCKS5/SOCKS5H/HTTP proxy settings for FTP control and data connections, including authentication and data-route overrides.
- Added full cbftp/RaceTrade-compatible site creation and update handling for copying sites between servers.
- Added removable default global skip patterns for `.tvmaze`, `.imdb`, `file_id.diz` and `.txt`.
- Added Favorites with preserved pane positions, local ALL slot settings, panel Save buttons and a browser-at-startup toggle enabled by default.
- Added cbftp JSON import, slftp encrypted UDP compatibility and persistent UI palettes.

See the [full v1.0.2 release notes](docs/releases/v1.0.2.md) for new features and fixes.

### v1.0.1 - 2026-08-24

- Reworked racing around warm shared FTP pools, parallel discovery and lower-overhead live updates.
- Added SFV coverage, actual raced-file counts and complete per-file race diagnostics.
- Skipped zero-byte incomplete markers and configured skiplist entries before queueing transfers.
- Archived completed history beyond the hot JSON limit in SQLite with full details retained.
- Persisted the recent runtime log to SQLite so log lines survive restarts.
- Added richer Last hour/traffic stats, active-transfer race stats and direct race navigation.
- Added local uploads and downloads from the dual-pane browser, with parallel slots and live per-file progress.
- Preserved retry progress and isolated retry generations from cancelled older workers.
- Hardened state migration, active-job history cleanup and remote preview memory limits.

### v1.0.0 - 2026-08-20

- Initial C#/.NET 8 Blazor Server release.
- Added single-exe publishing for Windows, Linux x64 and Linux ARM64.
- Added dashboard, browser, sites, races, history, logs, settings, API docs and
  changelog pages.
- Added site sections, groups/affils, skiplist, order list and completion marker
  configuration.
- Added FTP/FXP support for PASV/EPSV, PRET, SSCN/CPSV, TLS data channels,
  CP437 control text and XDUPE.
- Added race queue actions, throughput tracking, progress rows and pre-transfer
  duplicate skipping.
- Added Windows tray icon, notifications and app stop/quit actions.
