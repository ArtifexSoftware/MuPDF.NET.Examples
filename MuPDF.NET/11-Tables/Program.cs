using System.Linq;
using System.Text;
using MuPDF.NET;
using MuPDF.NET.Examples.Common;

namespace MuPDF.NET.Examples.MuPDFNet.Tables;

internal static class Program
{
    static void Main(string[] args)
    {
        ExampleArgs.Parse(args);
        ConsoleEx.Title("MuPDF.NET / 11-Tables");
        Tables();
    }

    // help:skip — opens tables.pdf, calls the documented methods, then checks the harness baseline.
    static void Tables()
    {
        string input = ExamplePaths.MuPdfNetInput("tables.pdf");
        string output = ExamplePaths.Output("MuPDF.NET", "11-Tables", "tables.md");
        string htmlPath = ExamplePaths.Output("MuPDF.NET", "11-Tables", "tables.html");
        string png = ExamplePaths.Output("MuPDF.NET", "11-Tables", "tables.png");
        var check = new ResultCheck("MuPDF.NET", "11-Tables");
        var sb = new StringBuilder();

        ConsoleEx.Info($"Opened: {input}");
        using (var doc = Document.Open(input))
        using (Page page = doc[0])
        {
            using (Pixmap pix = page.GetPixmap(matrix: new Matrix(2, 2)))
                pix.Save(png);

            var previous = Console.Out;
            using (var capture = new StringWriter(sb))
            {
                Console.SetOut(capture);
                try
                {
                    FindTables(page);
                    List<Table> tables = page.GetTables(
                        clip: page.Rect,
                        vertical_strategy: "lines_strict",
                        horizontal_strategy: "lines_strict");
                    Table table = tables[0];
                    ExtractTable(table);
                    TableHtml(table, htmlPath);
                    TableBounds(table);
                    TableHeaderInfo(table);
                    TableRowsInfo(table);
                    TableRefine(page);
                }
                finally
                {
                    Console.SetOut(previous);
                }
            }
        }

        string captured = ResultCheck.NormalizeText(sb.ToString());
        captured = string.Join(
            "\n",
            captured.Split('\n').Where(line =>
                !line.StartsWith("Consider using the pymupdf_layout", StringComparison.Ordinal)));
        Console.Write(captured);
        File.WriteAllText(output, captured);

        check.Text(captured, "tables.md");
        if (File.Exists(htmlPath))
            check.Text(File.ReadAllText(htmlPath), "tables.html");
        check.FileSha256(png, "tables.png.sha256");
        check.Finish();
    }

    // doc-start:FindTables
    /// <summary>Detect tables on a page and export Markdown</summary>
    static void FindTables(Page page)
    {
        // lines_strict uses stroked vector lines as the table grid.
        List<Table> tables = page.GetTables(
            clip: page.Rect,
            vertical_strategy: "lines_strict",
            horizontal_strategy: "lines_strict");

        Console.WriteLine($"tableCount={tables.Count}");
        for (int i = 0; i < tables.Count; i++)
        {
            Table t = tables[i];
            Console.WriteLine($"table[{i}] rows={t.RowCount} cols={t.ColCount}");
            // ToMarkdown builds a GitHub-style markdown table from cell text.
            // clean escapes Markdown-sensitive characters; fillEmpty copies
            // left/top into null cells to approximate spans.
            Console.WriteLine(t.ToMarkdown());
        }
    }
    // doc-end:FindTables

    // doc-start:ExtractTable
    /// <summary>Extract cell text row by row</summary>
    static void ExtractTable(Table table)
    {
        List<List<string?>> rows = table.Extract();
        Console.WriteLine($"extractRows={rows.Count}");
        for (int r = 0; r < rows.Count; r++)
            Console.WriteLine($"extract[{r}]={string.Join("|", rows[r].Select(c => c ?? "null"))}");
    }
    // doc-end:ExtractTable

    // doc-start:TableHtml
    /// <summary>Write the table as HTML (flat td cells on the default path)</summary>
    static void TableHtml(Table table, string outputPath)
    {
        string html = table.ToHtml();
        File.WriteAllText(outputPath, html, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine(html);
    }
    // doc-end:TableHtml

    // doc-start:TableBounds
    /// <summary>Read the table bounding box and cell count</summary>
    static void TableBounds(Table table)
    {
        var b = table.Bbox;
        Console.WriteLine($"bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##})");
        Console.WriteLine($"rowCount={table.RowCount} colCount={table.ColCount} cells={table.Cells.Count}");
    }
    // doc-end:TableBounds

    // doc-start:TableHeaderInfo
    /// <summary>Read the detected header names and whether it sits outside the grid</summary>
    static void TableHeaderInfo(Table table)
    {
        TableHeader header = table.Header;
        var b = header.Bbox;
        Console.WriteLine($"header.names={string.Join("|", header.Names.Select(n => n ?? ""))}");
        Console.WriteLine($"header.external={header.External}");
        Console.WriteLine($"header.bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##})");
        Console.WriteLine($"header.cells={header.Cells.Count} spanned={header.Cells.Count(c => c is null)}");
    }
    // doc-end:TableHeaderInfo

    // doc-start:TableRowsInfo
    /// <summary>Walk each row's bounding box; a null cell is spanned by a neighbour</summary>
    static void TableRowsInfo(Table table)
    {
        for (int r = 0; r < table.Rows.Count; r++)
        {
            TableRow row = table.Rows[r];
            var b = row.Bbox;
            int spanned = row.Cells.Count(c => c is null);
            Console.WriteLine($"row[{r}] bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##}) cells={row.Cells.Count} spanned={spanned}");
        }
        TableRow first = table.Rows[0];
        for (int c = 0; c < first.Cells.Count; c++)
        {
            var cell = first.Cells[c];
            Console.WriteLine(cell is null
                ? $"row[0].cell[{c}]=null"
                : $"row[0].cell[{c}]=({cell.Value.x0:0.##},{cell.Value.y0:0.##},{cell.Value.x1:0.##},{cell.Value.y1:0.##})");
        }
    }
    // doc-end:TableRowsInfo

    // doc-start:TableRefine
    /// <summary>FindTables with refine attaches header rows, section rows, and span placements</summary>
    static void TableRefine(Page page)
    {
        TableFinder finder = page.FindTables(
            new TableSettings
            {
                VerticalStrategy = "lines_strict",
                HorizontalStrategy = "lines_strict",
            },
            useLayout: false,
            refine: true);

        Table table = finder.Tables[0];
        Console.WriteLine($"headerRows={table.HeaderRows}");
        Console.WriteLine($"sectionRows={string.Join(",", table.SectionRows)}");
        Console.WriteLine($"placements={(table.Placements == null ? "null" : $"{table.Placements.Count}x{table.Placements[0].Count}")}");
        if (table.Placements != null)
        {
            for (int r = 0; r < table.Placements.Count; r++)
            {
                string tags = string.Join(",", table.Placements[r].Select(c =>
                    $"{c.Tag}:{c.Colspan}x{c.Rowspan}:{c.Text}"));
                Console.WriteLine($"placement[{r}]={tags}");
            }
        }
        Console.WriteLine(table.ToHtml());
    }
    // doc-end:TableRefine
}
