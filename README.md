# NFO Sidecar Metadata

A SkyCD metadata plugin for Kodi XML and scene release NFO files. It reads cataloged `.nfo` files directly and looks for same-name sidecars during metadata-enabled scans. It also recognizes the uppercase `.NFO` extension used by older archives.

- Kodi XML uses the plot or outline for the description and can supply IMDb, AniDB, and Anime News Network IDs.
- Scene NFOs can supply descriptions from labeled sections such as Description, Game Notes, or Release Notes. The parser supports Unicode text and DOS code page 437 and strips decorative box borders from recognized sections.

Install the plugin from the SkyCD Marketplace before scanning local files.
