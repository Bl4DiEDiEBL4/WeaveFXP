# Version history

The version numbers and dates below come from this repository's Git tags and commits.

| Version | Date | Commit | Changes |
| --- | --- | --- | --- |
| v1.0.5 | 2026-12-29 | [v1.0.5](https://github.com/Bl4DiEDiEBL4/WeaveFXP/tree/v1.0.5) | ZIP inventory, SFV completion checks, two-line race progress and compact Race Actions. |
| v1.0.4 | 2026-11-17 | 5501606 | Responsive retries, completion fixes, SFV file list and UI improvements. |
| v1.0.3 | 2026-10-20 | bfbf6e6 | FTP/FTPS uploads, manual queues, race repair and history retention. |
| v1.0.2 | 2026-09-10 | cc544ff | Shared race scheduling, Site Search, transfer queues and settings. |
| v1.0.1 | 2026-08-24 | 1477904 | Shared FTP pools, SFV coverage, local transfers and archived history. |
| v1.0.0 | 2026-08-20 | 2897606 | Initial .NET 8 web client and single-executable releases. |

## Numbering

`Directory.Build.props` supplies the version to the engine, web app and package
scripts. The app displays the semantic version, including any preview suffix.
Assembly and file versions use its numeric part, for example `1.0.5.0`.
Assembly informational versions also include the Git revision when available.
That revision identifies the base commit; it does not identify uncommitted edits.

Use the next patch number for fixes to an existing release. Use the next minor
number for a feature release and the next major number for incompatible changes.
Unpublished builds use `-preview.1`, `-preview.2`, etc. Increment the preview number
when distributing another preview; remove the suffix for the final release.

Published versions and tags stay as they are. Older local binaries that reported
the same version cannot be given distinct historical version numbers reliably
without their exact source snapshots. Keep their original hashes as evidence.
