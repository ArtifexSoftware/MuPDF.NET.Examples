# 41-LoadAi

Documentation: [41-LoadAi](https://mupdfnet.readthedocs.io/en/latest/examples/loadai/index.html).

Index PDFs with `Utils.LoadAiAsync`, then **Ask**, **Summarize**, **Search**, **AddDocuments**, and **RemoveDocument**.

Uses two dedicated North Pier PDFs (`pier-orders.pdf`, `pier-schedule.pdf`). `MuPDF4LLM.SetLayout(false)` selects the classic extract path. `CreateDevelopmentAiOptions` uses hash embeddings and an in-memory index. `ExampleRagChatClient` is a local `IChatClient` so `dotnet run` needs **no API keys**. Swap that client for OpenAI, Azure, or Ollama — the MuPDF.NET extract/RAG API stays the same.

## Sample methods

In `Program.cs`:

- `LoadAiAskSearch` — `AskAsync` / `SummarizeAsync` / `SearchAsync`
- `LoadAiAddDocuments` — `AddDocumentsAsync` (orders, then add schedule)
- `LoadAiRemoveDocument` — `RemoveDocumentAsync("pier-orders.pdf")`
- `LoadAiFilterSource` — `sourceFileName` and `pageNumber`

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)
- [Microsoft.Extensions.AI](https://www.nuget.org/packages/Microsoft.Extensions.AI)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/pier-orders.pdf`, `pier-schedule.pdf` |
| Output | `Output/MuPDF.NET/41-LoadAi/load-ai.txt`, `orders.png`, `schedule.png` |
| Expected | `load-ai.txt` + dump + PNG SHA-256 |

## Run

```powershell
dotnet run --project MuPDF.NET\41-LoadAi
```

## APIs used

- `MuPDF4LLM.SetLayout(false)`
- `Utils.CreateDevelopmentAiOptions`
- `Utils.LoadAiAsync`
- `AiDocumentCollection.AskAsync` / `SummarizeAsync` / `SearchAsync`
- `AiDocumentCollection.AddDocumentsAsync` / `RemoveDocumentAsync`

## Related

- [`32-ToMarkdown`](../32-ToMarkdown/) — PDF to Markdown (the text this pipeline indexes)
- [`35-ToChunks`](../35-ToChunks/) — layout retrieval chunks, no embed/ask
- [`38-LlamaMarkdownReader`](../38-LlamaMarkdownReader/) — one LlamaIndex document per page, no embed/ask
