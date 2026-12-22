# 11-Tables

Documentation: [11-Tables](https://mupdfnet.readthedocs.io/en/latest/examples/tables/index.html).

Detect tables on page 1 of `tables.pdf` and walk the [Table](https://mupdfnet.readthedocs.io/en/latest/classes/Table.html) API: Markdown, cell text, HTML, bounding boxes, header, rows, and `FindTables(refine: true)` span placements.

Each feature is its own method in `Program.cs` (`FindTables`, `ExtractTable`, `TableHtml`, `TableBounds`, `TableHeaderInfo`, `TableRowsInfo`, `TableRefine`). `Tables()` opens `tables.pdf` and runs those methods.

`tables.pdf` is a one-page ruled grid (header plus four data rows). `GetTables` uses the `lines_strict` strategy so stroked vector lines become the table grid. On the default path `ToHtml` is a flat `<td>` table; `FindTables` with `refine: true` tags the header row as `<th>` and fills `HeaderRows` / `Placements`.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/tables.pdf` |
| Output | `Output/MuPDF.NET/11-Tables/tables.md`, `tables.html`, `tables.png` |
| Expected | `tables.md`, `tables.html`, `tables.png.sha256` |

## Run

```powershell
dotnet run --project MuPDF.NET\11-Tables
```

## APIs used

- `Page.GetTables` (`lines_strict` strategy)
- `Page.FindTables` (`refine: true`)
- `Table.ToMarkdown` / `Extract` / `ToHtml`
- `Table.Bbox` / `Cells` / `RowCount` / `ColCount`
- `Table.Header` (`TableHeader.Names`, `External`, `Bbox`, `Cells`)
- `Table.Rows` (`TableRow.Bbox`, `Cells`)
- `Table.HeaderRows` / `SectionRows` / `Placements`

## Related

- [`37-TablesCsv`](../37-TablesCsv/) — same finder, CSV instead of Markdown
- [`32-ToMarkdown`](../32-ToMarkdown/) — whole PDF to Markdown
