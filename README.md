[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Nfo?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Nfo?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Nfo/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Nfo/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Nfo/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Nfo/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Nfo/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# NFO Sidecar Metadata

Collections of films, games and other media often travel with a small `.nfo` file that already
describes them: release notes written by the group that packed them, or the sidecar a home video
library keeps beside every film and episode. This plugin reads those files for you, so you never
retype a synopsis. Its text becomes the description of the catalog entry, and the IMDb, AniDB and
Anime News Network numbers stored in the file become properties of that entry. Both the XML style used
by video libraries and the box-drawn plain text of old DOS releases are understood. Everything happens
on your own computer: no network access, no accounts, and no settings to adjust.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "NFO Sidecar Metadata" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Nfo.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Nfo/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy `lib/net10.0/SkyCD.Plugin.Metadata.Nfo.dll`
   into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
   The plugin is a single managed assembly with no extra files and no native runtimes.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Tagged releases also publish the same package to the SkyCD GitHub Packages NuGet feed.

## Usage

1. Add the media to a catalog: drag the folder onto the catalog window, or press **F2** (**Add**) and
   add the folder through **Add To List**. Leave each `.nfo` beside its media file, or catalog the
   `.nfo` files themselves.
2. While SkyCD imports the entries it reports *Reading media metadata…* and this plugin runs on every
   item. For a media file it looks for a sidecar named `movie.nfo`, `movie.mkv.nfo`, `movie.NFO` or
   `movie.mkv.NFO`, so the uppercase extension used by DOS archives is found on case-sensitive file
   systems too.
3. Select an entry and press **Alt+Enter** (**Properties**). The description panel now holds the
   synopsis, and the property list carries the identifiers from the sidecar. For example, a Kodi XML
   sidecar containing

   ```xml
   <movie>
     <plot>Two imprisoned men find solace and redemption over the years.</plot>
     <uniqueid type="imdb">tt0111161</uniqueid>
     <uniqueid type="anidb">42</uniqueid>
     <uniqueid type="ann">73</uniqueid>
   </movie>
   ```

   gives the description *Two imprisoned men find solace and redemption over the years.* plus
   `ImdbId` `111161`, `AniDbId` `42` and `AnimeNewsNetworkId` `73`. The `tt` prefix of an IMDb number
   is dropped, and an XML `<outline>` is used when `<plot>` is empty.
4. Plain-text release notes work the same way. A scene file with a `Game Notes-` section and box-drawing
   borders yields the notes with the borders, rules and continuation underlines stripped, and files in
   UTF-8, UTF-16 or the DOS code page 437 are decoded automatically. Only synopsis-style sections
   (`Description`, `Synopsis`, `Story`, `Game Notes`, `Program Notes`, `About the Game`,
   `About the Program`, `Release Notes`) supply text; headings such as `Installation notes`,
   `Credits` or `Greetings` only end the current section, so installer boilerplate never becomes the
   description.

The plugin only ever reads: it never rewrites your `.nfo` files or media, and when a file has no
usable sidecar it reports nothing and leaves the entry as it was.

## Limits

- Sidecars above 512 KB and XML documents above 131,072 characters are refused rather than parsed,
  and XML carrying a DOCTYPE is rejected outright.
- Damaged XML and text that is really binary are ignored, so a bad sidecar never blocks an import and
  never surfaces as an error.
- The plugin has no options page and makes no requests; it only reads files you point SkyCD at.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Nfo/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- Build and test: `dotnet build SkyCD.slnx -c Release` and `dotnet test SkyCD.slnx -c Release --no-build`.

Licensed under the BSD 2-Clause license; see [LICENSE](LICENSE).