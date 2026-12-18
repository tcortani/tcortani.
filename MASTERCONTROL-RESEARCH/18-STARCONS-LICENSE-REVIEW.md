# STARCONS License Review — 2026-12-18

Source: https://github.com/CitizenRen/STARCONS  
License file inspected: https://raw.githubusercontent.com/CitizenRen/STARCONS/main/LICENSE.txt

## Verified terms

STARCONS is **not an OSI open-source asset license**. Its custom license permits personal, educational, and research use, including modification, but prohibits redistribution, sharing, publishing, sublicensing, and commercial use without explicit author permission. It requires attribution.

## MasterControl consequence

- Do not commit STARCONS PNG/SVG files to the public MasterControl repository.
- Do not include STARCONS files in a public release, installer, or package.
- For the user's personal installation, provide an optional local import workflow that reads files the user has downloaded from the original author.
- Preserve original source files and attribution; modifications are allowed by the inspected license, but keep source originals intact and write derived copies only to the user's local asset cache.
- Do not make the local importer fetch or redistribute the pack automatically.
- Do not treat this pack as the sole or mandatory visual dependency. Build original fallback assets for actions not covered, using independently created artwork.

The repository README confirms 138 button designs in PNG/SVG formats, including Default, DRAKE, Anvil, and RSI themes. The file tree includes manufacturer-specific button directories and standalone icons.

## Status
License review complete. Asset archive not downloaded or imported. Personal-use local import is permitted by the inspected terms; redistribution is not.
