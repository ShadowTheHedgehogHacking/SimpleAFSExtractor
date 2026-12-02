# SimpleAFSExtractor

Extract audio from AFS archive.

Drag and drop an AFS onto the exe, or use the command line:

`SimpleAFSExtractor [--wav] [--no-index] <filenames of AFS>`

Files are extracted to a folder next to the AFS, e.g. `PJS.afs` -> `PJS_extracted`

* `--wav` converts .adx to .wav
* `--no-index` leaves the index out of filenames (raw filenames in the AFS)