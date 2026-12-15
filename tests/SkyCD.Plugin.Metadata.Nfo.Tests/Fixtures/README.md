# Scene NFO fixtures

These files use original test prose in layouts adapted from the sample collection.

- `BOXED-RELEASE.NFO` uses the decorated release notes layout from `905/ANTHEM.NFO`, with DOS code page 437, CRLF line endings and a DOS end-of-file marker.
- `decorated-description.nfo` uses a bracketed section heading like `905/DREAD.NFO`, with a UTF-8 byte order mark.
- `install-only.nfo` uses the release information and install notes layout from `905/TITAN.NFO`.
- `moon-harbor.nfo` follows the title block, `Game Notes-` heading, hardware fields and wrapped notes in [FATALW.NFO](https://github.com/Defacto2/websites/blob/442233ba13170251490ee54b8e951386675539be/defacto2-2010/groups/pe/FATALW.NFO).
- `glass-citadel.nfo` follows the layout in [KHALAAN.NFO](https://github.com/Defacto2/websites/blob/442233ba13170251490ee54b8e951386675539be/defacto2-2010/groups/pe/KHALAAN.NFO), including the indented inline installation heading following the game notes.

The latter two fixtures have original 7-bit ASCII-art group banners and use LF line endings. All files are shipped with the test project so the suite runs offline.

Three additional DOS CP437 fixtures keep CRLF line endings and use original block art and prose.

- `ember-forge.NFO` uses a description column and blank-label continuation rows, inspired by `REFLUX/DARKLITE.NFO`.
- `signal-spire.NFO` uses a split release table, an inline notes heading and a tilde-underlined continuation, inspired by `RAZOR/RAZOR5.NFO`.
- `static-cartel.NFO` uses mixed box borders, tabular release facts and greetings without a description section, inspired by `SCANDAL/SCL-RR2.NFO`.
