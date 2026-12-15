# Scene NFO fixtures

These files use original test prose in layouts adapted from the sample collection.

- `BOXED-RELEASE.NFO` uses the decorated release notes layout from `905/ANTHEM.NFO`, with DOS code page 437, CRLF line endings and a DOS end-of-file marker.
- `decorated-description.nfo` uses a bracketed section heading like `905/DREAD.NFO`, with a UTF-8 byte order mark.
- `install-only.nfo` uses the release information and install notes layout from `905/TITAN.NFO`.

## Original scene files

CI also tests the original `FATALW.NFO` and `KHALAAN.NFO` from the
[Defacto2 archive mirror](https://github.com/Defacto2/websites/tree/442233ba13170251490ee54b8e951386675539be/defacto2-2010/groups/pe).
The tests fetch the files from the pinned revision and verify their SHA-256 digests.

To run these network-backed tests from any checkout:

```sh
SKYCD_VERIFY_ORIGINAL_NFOS=1 dotnet test SkyCD.slnx --filter FullyQualifiedName~OriginalSceneNfoTests
```
