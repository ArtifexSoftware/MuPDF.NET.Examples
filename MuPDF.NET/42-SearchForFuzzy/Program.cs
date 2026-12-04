using System.Text;
using MuPDF.NET;
using MuPDF.NET.Examples.Common;

namespace MuPDF.NET.Examples.MuPDFNet.SearchForFuzzy;

internal static class Program
{
    static void Main(string[] args)
    {
        ExampleArgs.Parse(args);
        ConsoleEx.Title("MuPDF.NET / 42-SearchForFuzzy");
        SearchForFuzzy();
    }

    // help:skip — resolves fixtures, calls the documented overload, then checks the harness baseline.
    static void SearchForFuzzy()
    {
        string input = ExamplePaths.MuPdfNetInput("bulletin.pdf");
        string output = ExamplePaths.Output("MuPDF.NET", "42-SearchForFuzzy", "search-fuzzy.pdf");
        string png = ExamplePaths.Output("MuPDF.NET", "42-SearchForFuzzy", "search-fuzzy.png");
        var check = new ResultCheck("MuPDF.NET", "42-SearchForFuzzy");
        var sb = new StringBuilder();

        ConsoleEx.Info($"Opened: {input}");
        var previous = Console.Out;
        using (var capture = new StringWriter(sb))
        {
            Console.SetOut(capture);
            try
            {
                SearchForFuzzy(input, output);
            }
            finally
            {
                Console.SetOut(previous);
            }
        }

        string captured = ResultCheck.NormalizeText(sb.ToString());
        Console.Write(captured);

        using (var doc = Document.Open(output))
        using (Page page = doc[0])
        using (Pixmap pix = page.GetPixmap(matrix: new Matrix(2, 2), annots: true))
            pix.Save(png);

        ConsoleEx.Info($"Wrote: {output}");
        check.Text(captured, "search-fuzzy.txt");
        check.Properties(PdfFingerprint.FromFile(output), "search-fuzzy.summary.txt");
        check.FileSha256(png, "search-fuzzy.png.sha256");
        check.Finish();
    }

    // doc-start:SearchForFuzzy
    /// <summary>Fall back from exact SearchFor to approximate SearchForFuzzy</summary>
    static void SearchForFuzzy(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            // Typo: "ordres" vs "orders". Adjacent r/e transposition is 2 substitutions,
            // so match.Distance is 2. maxEdits: 1 would miss this hit.
            // maxEdits must be >= 0 and strictly less than the normalized needle length
            // (this query is 15 characters after trim, so 0 through 14). 0 is exact
            // after case folding and whitespace collapse. Negative or >= 15 throws.
            const string quote = "standing ordres";

            // SearchFor is exact. SearchForFuzzy allows insertions, deletions, and substitutions.
            var hits = page.SearchFor(quote);
            Console.WriteLine($"exactCount={hits.Count}");
            if (hits.Count > 0)
                page.AddHighlightAnnot(hits);
            else
            {
                foreach (var match in page.SearchForFuzzy(quote, maxEdits: 2))
                {
                    Console.WriteLine($"{match.Text} {match.Distance}");
                    page.AddHighlightAnnot(match.Quads);
                }
            }

            doc.Save(outputPath);
        }
    }
    // doc-end:SearchForFuzzy
}
