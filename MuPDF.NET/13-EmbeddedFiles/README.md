# 13-EmbeddedFiles

Documentation: [13-EmbeddedFiles](https://mupdfnet.readthedocs.io/en/latest/examples/embedded/index.html).

Attach `note.txt` to `Blank.pdf` and list embedded attachments.

## Sample method

`EmbeddedFiles()` in `Program.cs`.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/Blank.pdf`, `note.txt` |
| Output | `Output/MuPDF.NET/13-EmbeddedFiles/with-attachment.pdf` |
| Expected | `embedded.txt`, `with-attachment.summary.txt`, `with-attachment.png.sha256` |

## Run

```powershell
dotnet run --project MuPDF.NET\13-EmbeddedFiles
```

## APIs used

- `Document.AddEmbeddedFile` / `DeleteEmbeddedFile`
- `Document.GetEmbeddedFileNames` / `GetEmbeddedFile` / `GetEmbeddedFileInfo`

## Related

- [`30-FileAnnot`](../30-FileAnnot/) — page-level file attachment annotation
