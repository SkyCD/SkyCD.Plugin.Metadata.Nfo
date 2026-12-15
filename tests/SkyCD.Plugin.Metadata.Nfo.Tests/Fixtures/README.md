# Scene NFO fixtures

These files use original test prose in layouts adapted from the sample collection.

- `BOXED-RELEASE.NFO` uses the decorated release notes layout from `905/ANTHEM.NFO`, with DOS code page 437, CRLF line endings and a DOS end-of-file marker.
- `decorated-description.nfo` uses a bracketed section heading like `905/DREAD.NFO`, with a UTF-8 byte order mark.
- `install-only.nfo` uses the release information and install notes layout from `905/TITAN.NFO`.

## Original scene files

`OriginalSceneNfoTests` reads the original bytes from the [Defacto2 archive](https://defacto2.net/f/a11dc).
Extract the archive locally and point the test at the directory containing the `905` and `RAZOR` folders.

```sh
SKYCD_SCENE_NFO_CORPUS=/path/to/extracted/corpus dotnet test SkyCD.slnx --filter FullyQualifiedName~OriginalSceneNfoTests
```
