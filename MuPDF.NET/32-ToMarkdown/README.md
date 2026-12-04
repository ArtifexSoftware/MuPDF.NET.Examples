# 32-ToMarkdown

Documentation: [32-ToMarkdown](https://mupdfnet.readthedocs.io/en/latest/examples/markdown/index.html).

Convert a PDF to Markdown (classic extract with layout off). Uses `Document.ToMarkdown`.

To **extract plain text** with `Page.GetText`, see [`04-TextExtractSearch`](../04-TextExtractSearch/).

## Sample method

`ToMarkdown()` in `Program.cs`.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/bulletin.pdf` |
| Output | `Output/MuPDF.NET/32-ToMarkdown/to-markdown.md`, `page.png` |
| Expected | `to-markdown.md` + summary + PNG SHA-256 |

## Run

```powershell
dotnet run --project MuPDF.NET\32-ToMarkdown
```

Same PDF as [`33-ToJsonLayout`](../33-ToJsonLayout/).

## APIs used

- `MuPDF4LLM.SetLayout(false)`
- `Document.ToMarkdown`

## Related

- [`04-TextExtractSearch`](../04-TextExtractSearch/) — `Page.GetText` / `SearchFor`
- [`42-SearchForFuzzy`](../42-SearchForFuzzy/) — same PDF, approximate `Page.SearchForFuzzy`
- [`11-Tables`](../11-Tables/) — `Table.ToMarkdown`
- [`33-ToJsonLayout`](../33-ToJsonLayout/) — same PDF, layout JSON (`MuPDF4LLM.SetLayout(true)`)
- [`34-ToText`](../34-ToText/) — same PDF, layout plain text
- [`35-ToChunks`](../35-ToChunks/) — same PDF, retrieval chunks
- [`36-Ocr`](../36-Ocr/) — scanned page, `useOcr` on vs off
- [`38-LlamaMarkdownReader`](../38-LlamaMarkdownReader/) — one LlamaIndex document per page
- [`40-MarkdownToPdf`](../40-MarkdownToPdf/) — Markdown to PDF (the reverse)
