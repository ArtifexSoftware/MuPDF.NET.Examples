# 42-SearchForFuzzy

Documentation: [42-SearchForFuzzy](https://mupdfnet.readthedocs.io/en/latest/examples/searchfuzzy/index.html).

Fall back from exact `Page.SearchFor` to approximate `Page.SearchForFuzzy` (Levenshtein edit distance).

Uses the same one-page `bulletin.pdf` as [32-ToMarkdown](../32-ToMarkdown/) (North Pier bulletin: checklist, berth table, spare list). The sample searches for the misspelled `standing ordres`. Exact search finds nothing; fuzzy search with `maxEdits: 2` returns `standing orders`. `Distance` is 2 because transposing `r`/`e` in `ordres` vs `orders` costs two edits. `maxEdits` must be 0 through 14 for this 15-character query (`maxEdits: 1` would miss it).

## Sample method

`SearchForFuzzy()` in `Program.cs`.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/bulletin.pdf` |
| Output | `Output/MuPDF.NET/42-SearchForFuzzy/search-fuzzy.pdf`, `search-fuzzy.png` |
| Expected | `search-fuzzy.txt`, `search-fuzzy.summary.txt`, `search-fuzzy.png.sha256` |

## Run

```powershell
dotnet run --project MuPDF.NET\42-SearchForFuzzy
```

## APIs used

- `Document.Open`
- `Page.SearchFor`
- `Page.SearchForFuzzy`
- `FuzzySearchHit.Text` / `Distance` / `Quads`
- `Page.AddHighlightAnnot`

## Related

- [`04-TextExtractSearch`](../04-TextExtractSearch/) — exact `Page.SearchFor`
- [`32-ToMarkdown`](../32-ToMarkdown/) — same PDF, `Document.ToMarkdown`
