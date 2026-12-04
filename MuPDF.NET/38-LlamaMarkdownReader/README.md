# 38-LlamaMarkdownReader

Documentation: [38-LlamaMarkdownReader](https://mupdfnet.readthedocs.io/en/latest/examples/llamareader/index.html).

Load LlamaIndex-compatible documents (one per page) via `Utils.LlamaMarkdownReader`.

Uses a dedicated two-page `llama-pages.pdf` (North Pier standing orders + berth schedule). `MuPDF4LLM.SetLayout(false)` selects the classic extract path.

## Sample methods

In `Program.cs`:

- `LlamaMarkdownReaderDefault` — `Utils.LlamaMarkdownReader()` then `LoadData(inputPath)`
- `LlamaMarkdownReaderMetaFilter` — `LlamaMarkdownReader(metaFilter)` rewrites ExtraInfo
- `LlamaMarkdownReaderExtraInfo` — `LoadData(inputPath, extraInfo)` merges your keys
- `LlamaMarkdownReaderLoadKwargs` — `LoadData(inputPath, loadKwargs: …)` e.g. `table_output=html`

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/llama-pages.pdf` |
| Output | `Output/MuPDF.NET/38-LlamaMarkdownReader/llama-docs.txt`, `page-1.png`, `page-2.png` |
| Expected | `llama-docs.txt` + `llama-reader.txt` + PNG SHA-256 |

## Run

```powershell
dotnet run --project MuPDF.NET\38-LlamaMarkdownReader
```

## APIs used

- `MuPDF4LLM.SetLayout(false)` — classic RAG markdown (stable Expected/)
- `Utils.LlamaMarkdownReader()` / `Utils.LlamaMarkdownReader(metaFilter)`
- `LoadData` — `filePath`, `extraInfo`, `loadKwargs` (`Text` / `ExtraInfo`)

## Related

- [`32-ToMarkdown`](../32-ToMarkdown/) — whole PDF as one Markdown string
- [`35-ToChunks`](../35-ToChunks/) — layout retrieval chunks (not one-per-page)
- [`41-LoadAi`](../41-LoadAi/) — embed those chunks and Ask / Search
