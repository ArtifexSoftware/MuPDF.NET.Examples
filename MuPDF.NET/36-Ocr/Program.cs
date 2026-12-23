using System.Collections.Generic;
using System.Text;
using MuPDF.NET;
using MuPDF.NET.Examples.Common;

namespace MuPDF.NET.Examples.Llm.Ocr;

internal static class Program
{
    static void Main(string[] args)
    {
        ExampleArgs.Parse(args);
        ConsoleEx.Title("MuPDF.NET / 36-Ocr");
        Ocr();
    }

    // help:skip — calls the feature segments below, then checks the harness baseline.
    static void Ocr()
    {
        string scan = ExamplePaths.MuPdfNetInput("ocr-scan.pdf");
        string hybrid = ExamplePaths.MuPdfNetInput("ocr-hybrid.pdf");
        string mixed = ExamplePaths.MuPdfNetInput("ocr-mixed.pdf");
        string multi = ExamplePaths.MuPdfNetInput("ocr-multilingual.pdf");
        string outputOff = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-off.md");
        string outputOn = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-on.md");
        string outputHeuristic = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-heuristic.md");
        string outputForce = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-force.md");
        string outputForceIgnores = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-force-ignores-use.md");
        string outputMixedOff = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-mixed-off.md");
        string outputMixedHeuristic = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-mixed-heuristic.md");
        string outputMixedForce = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-mixed-force.md");
        string outputMixedForceIgnores = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-mixed-force-ignores-use.md");
        string outputHybridTogether = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-hybrid-together.txt");
        string outputMulti = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-multilingual.md");
        string outputAdaptor = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-adaptor.md");
        string outputOcrPdf = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-images.pdf");
        string pngScan = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-scan.png");
        string pngHybrid = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-hybrid.png");
        string pngMixed = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-mixed.png");
        string pngMulti = ExamplePaths.Output("MuPDF.NET", "36-Ocr", "ocr-multilingual.png");
        var check = new ResultCheck("MuPDF.NET", "36-Ocr");
        var sb = new StringBuilder();

        ConsoleEx.Info($"Opened: {scan}");
        SavePagePng(scan, pngScan);
        SavePagePng(hybrid, pngHybrid);
        SavePagePng(mixed, pngMixed);
        SavePagePng(multi, pngMulti);

        var previous = Console.Out;
        using (var capture = new StringWriter(sb))
        {
            Console.SetOut(capture);
            try
            {
                ProbeEngines();
                OcrScanOffVsOn(scan, outputOff, outputOn);
                OcrUseVsForce(
                    scan,
                    mixed,
                    outputHeuristic,
                    outputForce,
                    outputForceIgnores,
                    outputMixedOff,
                    outputMixedHeuristic,
                    outputMixedForce,
                    outputMixedForceIgnores);
                OcrHybrid(hybrid);
                OcrHybridTogether(hybrid, outputHybridTogether);
                OcrMultilingual(multi, outputMulti);
                OcrAdaptor(scan, outputAdaptor);
                OcrDocumentPage(scan);
                OcrImageToPdf(scan, outputOcrPdf);
            }
            finally
            {
                Console.SetOut(previous);
            }
        }

        string captured = ResultCheck.NormalizeText(sb.ToString());
        var dump = new StringBuilder();
        foreach (string line in captured.Split('\n'))
        {
            if (line.Contains("pymupdf-layout", StringComparison.OrdinalIgnoreCase)
                || line.Contains("pymupdf_layout", StringComparison.OrdinalIgnoreCase)
                || line.Contains("greatly improved page layout", StringComparison.OrdinalIgnoreCase)
                || line.Contains("Using RapidOCR", StringComparison.OrdinalIgnoreCase)
                || line.Contains("Using Tesseract", StringComparison.OrdinalIgnoreCase)
                || line.Contains("Using PaddleOCR", StringComparison.OrdinalIgnoreCase)
                || line.Contains("no OCR function is available", StringComparison.OrdinalIgnoreCase)
                || line.Contains("OCR on page.", StringComparison.OrdinalIgnoreCase)
                || line.Contains("invalid font", StringComparison.OrdinalIgnoreCase)
                || line.Contains("FontDescriptor missing", StringComparison.OrdinalIgnoreCase))
                continue;
            dump.Append(line).Append('\n');
        }

        Console.Write(dump.ToString());

        // RapidOCR ToMarkdown is the portable golden. GetTextPageOcr / PdfOCR2Bytes
        // OCR text of noisy scans is not bit-identical across OS / Tesseract versions.
        CheckOcrTxt(check, dump.ToString());
        if (File.Exists(outputOff))
            check.Text(File.ReadAllText(outputOff), "ocr-off.md");
        if (File.Exists(outputOn))
            check.Text(File.ReadAllText(outputOn), "ocr-on.md");
        if (File.Exists(outputHeuristic))
            check.Text(File.ReadAllText(outputHeuristic), "ocr-heuristic.md");
        if (File.Exists(outputForce))
            check.Text(File.ReadAllText(outputForce), "ocr-force.md");
        if (File.Exists(outputForceIgnores))
            check.Text(File.ReadAllText(outputForceIgnores), "ocr-force-ignores-use.md");
        if (File.Exists(outputMixedOff))
            check.Text(File.ReadAllText(outputMixedOff), "ocr-mixed-off.md");
        if (File.Exists(outputMixedHeuristic))
            check.Text(File.ReadAllText(outputMixedHeuristic), "ocr-mixed-heuristic.md");
        if (File.Exists(outputMixedForce))
            check.Text(File.ReadAllText(outputMixedForce), "ocr-mixed-force.md");
        if (File.Exists(outputMixedForceIgnores))
            check.Text(File.ReadAllText(outputMixedForceIgnores), "ocr-mixed-force-ignores-use.md");
        CheckHybridTogether(check, hybrid, outputHybridTogether);
        if (File.Exists(outputMulti))
            check.Text(File.ReadAllText(outputMulti), "ocr-multilingual.md");
        if (File.Exists(outputAdaptor))
            check.Text(File.ReadAllText(outputAdaptor), "ocr-adaptor.md");
        if (File.Exists(outputOcrPdf))
        {
            var fp = PdfFingerprint.FromFile(outputOcrPdf);
            check.Properties(
                new Dictionary<string, string> { ["pageCount"] = fp["pageCount"] },
                "ocr-images.summary.txt");
        }
        check.FileSha256(pngScan, "ocr-scan.png.sha256");
        check.FileSha256(pngHybrid, "ocr-hybrid.png.sha256");
        check.FileSha256(pngMixed, "ocr-mixed.png.sha256");
        check.FileSha256(pngMulti, "ocr-multilingual.png.sha256");
        check.Finish();
    }

    static void SavePagePng(string pdfPath, string pngPath)
    {
        using var doc = Document.Open(pdfPath);
        using Page page = doc[0];
        using Pixmap pix = page.GetPixmap(matrix: new Matrix(2, 2));
        pix.Save(pngPath);
    }

    // help:skip — Tesseract OCR of noisy scans differs by OS; RapidOCR ToMarkdown does not.
    static void CheckOcrTxt(ResultCheck check, string dump)
    {
        if (ExampleArgs.UpdateExpected)
        {
            check.Text(dump, "ocr.txt");
            return;
        }

        string path = ExamplePaths.ExpectedFile("MuPDF.NET", "36-Ocr", "ocr.txt");
        if (!File.Exists(path))
        {
            check.Equal(true, false, $"ocr.txt missing: {path}");
            return;
        }

        string actual = OcrDumpShared(dump);
        string expected = OcrDumpShared(File.ReadAllText(path));
        check.Equal(
            string.Equals(actual, expected, StringComparison.Ordinal)
                ? "match"
                : $"mismatch actual {actual.Length} expected {expected.Length}",
            "match",
            "ocr.txt");
    }

    static string OcrDumpShared(string text)
    {
        var dst = new List<string>();
        bool skipTesseract = false;
        foreach (string line in ResultCheck.NormalizeText(text).Split('\n'))
        {
            if (line.StartsWith("tessdataSet=", StringComparison.Ordinal)
                || line == "TESSERACT_UNAVAILABLE")
                continue;

            if (IsTesseractDumpLine(line))
                skipTesseract = true;

            if (skipTesseract)
            {
                if (IsSharedDumpResume(line))
                    skipTesseract = false;
                else
                    continue;
            }

            dst.Add(line);
        }

        return string.Join("\n", dst);
    }

    static bool IsTesseractDumpLine(string line) =>
        line.StartsWith("togetherCharCount=", StringComparison.Ordinal)
        || line.StartsWith("pageOcrCharCount=", StringComparison.Ordinal)
        || line.StartsWith("ocrPdfPageCount=", StringComparison.Ordinal)
        || line.StartsWith("=== GetTextPageOcr", StringComparison.Ordinal)
        || line.StartsWith("=== PdfOCR2Bytes", StringComparison.Ordinal);

    static bool IsSharedDumpResume(string line) =>
        line.StartsWith("ocrLanguage=", StringComparison.Ordinal)
        || line.StartsWith("pseudoOcr ", StringComparison.Ordinal)
        || line.StartsWith("adaptorCharCount=", StringComparison.Ordinal)
        || line.StartsWith("=== ocrFunction", StringComparison.Ordinal)
        || line.StartsWith("multiCharCount=", StringComparison.Ordinal)
        || line.StartsWith("=== multilingual", StringComparison.Ordinal);

    static void CheckHybridTogether(ResultCheck check, string hybridPath, string togetherPath)
    {
        if (!File.Exists(togetherPath))
            return;

        string together = File.ReadAllText(togetherPath);
        if (ExampleArgs.UpdateExpected)
        {
            check.Text(together, "ocr-hybrid-together.txt");
            return;
        }

        using var doc = Document.Open(hybridPath);
        using Page page = doc[0];
        string native = ResultCheck.NormalizeText(page.GetText() ?? "").TrimEnd('\n');
        together = ResultCheck.NormalizeText(together);
        check.Equal(
            together.StartsWith(native, StringComparison.Ordinal),
            true,
            "ocr-hybrid-together.txt starts with native GetText");
        check.Equal(
            together.Length > native.Length,
            true,
            "ocr-hybrid-together.txt includes slip OCR");
    }

    // doc-start:ProbeEngines
    /// <summary>Print whether RapidOCR, Tesseract tessdata, and the layout worker are available</summary>
    static void ProbeEngines()
    {
        Console.WriteLine($"rapidOcrAvailable={Utils.RapidOcrAvailable}");
        Console.WriteLine($"tessdataSet={!string.IsNullOrEmpty(Utils.TESSDATA_PREFIX)}");
        Console.WriteLine($"layoutAvailable={MuPDF4LLM.LayoutAvailable}");
    }
    // doc-end:ProbeEngines

    // doc-start:OcrScanOffVsOn
    /// <summary>Compare Markdown with OCR off vs on for an image-only scan</summary>
    static void OcrScanOffVsOn(string inputPath, string outputOffPath, string outputOnPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);

            using (var docOff = Document.Open(inputPath))
            {
                string mdOff = docOff.ToMarkdown(showProgress: false, useOcr: false) ?? "";
                File.WriteAllText(outputOffPath, mdOff, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                Console.WriteLine($"pageCount={docOff.PageCount}");
                Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
                Console.WriteLine($"ocrOffCharCount={mdOff.Length}");
                Console.WriteLine("=== useOcr false ===");
                Console.WriteLine(mdOff);
            }

            using (var docOn = Document.Open(inputPath))
            {
                string mdOn = docOn.ToMarkdown(showProgress: false, useOcr: true, forceOcr: true) ?? "";
                File.WriteAllText(outputOnPath, mdOn, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                Console.WriteLine($"ocrOnCharCount={mdOn.Length}");
                Console.WriteLine("=== useOcr true ===");
                Console.WriteLine(mdOn);
            }
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }
    // doc-end:OcrScanOffVsOn

    // doc-start:OcrUseVsForce
    /// <summary>Show useOcr and forceOcr on a scan and on native text plus an image</summary>
    static void OcrUseVsForce(
        string scanPath,
        string mixedPath,
        string outputHeuristicPath,
        string outputForcePath,
        string outputForceIgnoresPath,
        string outputMixedOffPath,
        string outputMixedHeuristicPath,
        string outputMixedForcePath,
        string outputMixedForceIgnoresPath)
    {
        // ocr-scan.pdf is image-only. ocr-mixed.pdf has native lines plus a clean image.
        // useOcr false, forceOcr false: never OCR.
        // useOcr true, forceOcr false: OCR only when page analysis expects a gain.
        // useOcr true, forceOcr true: run that partial pass even when analysis would skip.
        // useOcr false, forceOcr true: forceOcr discards useOcr, so this matches forceOcr true.
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
            Console.WriteLine("=== ocr-scan.pdf ===");
            WriteMarkdownCase(scanPath, useOcr: false, forceOcr: false, "scanUseFalseForceFalse", "");
            WriteMarkdownCase(scanPath, useOcr: true, forceOcr: false, "scanUseTrueForceFalse", outputHeuristicPath);
            WriteMarkdownCase(scanPath, useOcr: true, forceOcr: true, "scanUseTrueForceTrue", outputForcePath);
            WriteMarkdownCase(scanPath, useOcr: false, forceOcr: true, "scanUseFalseForceTrue", outputForceIgnoresPath);

            Console.WriteLine("=== ocr-mixed.pdf ===");
            WriteMarkdownCase(mixedPath, useOcr: false, forceOcr: false, "mixedUseFalseForceFalse", outputMixedOffPath);
            WriteMarkdownCase(mixedPath, useOcr: true, forceOcr: false, "mixedUseTrueForceFalse", outputMixedHeuristicPath);
            WriteMarkdownCase(mixedPath, useOcr: true, forceOcr: true, "mixedUseTrueForceTrue", outputMixedForcePath);
            WriteMarkdownCase(mixedPath, useOcr: false, forceOcr: true, "mixedUseFalseForceTrue", outputMixedForceIgnoresPath);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

    static void WriteMarkdownCase(string inputPath, bool useOcr, bool forceOcr, string label, string outputPath)
    {
        using var doc = Document.Open(inputPath);
        string md = doc.ToMarkdown(showProgress: false, useOcr: useOcr, forceOcr: forceOcr) ?? "";
        if (!string.IsNullOrEmpty(outputPath))
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"{label}CharCount={md.Length}");
        Console.WriteLine($"=== {label} useOcr {useOcr} forceOcr {forceOcr} ===");
        Console.WriteLine(md);
    }
    // doc-end:OcrUseVsForce

    // doc-start:OcrHybrid
    /// <summary>Keep native PDF text; the scanned image is missing</summary>
    static void OcrHybrid(string inputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        string native = page.GetText() ?? "";
        Console.WriteLine($"nativeCharCount={native.Length}");
        Console.WriteLine("=== GetText ===");
        Console.WriteLine(native);
    }
    // doc-end:OcrHybrid

    // doc-start:OcrHybridTogether
    /// <summary>OCR native text and scanned-image text together</summary>
    static void OcrHybridTogether(string inputPath, string outputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        TextPage tp;
        try
        {
            tp = page.GetTextPageOcr(language: "eng", dpi: 150, full: false);
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        string together = page.GetText(textpage: tp) ?? "";
        File.WriteAllText(outputPath, together, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"togetherCharCount={together.Length}");
        Console.WriteLine("=== GetTextPageOcr full false ===");
        Console.WriteLine(together);
    }
    // doc-end:OcrHybridTogether

    // doc-start:OcrMultilingual
    /// <summary>OCR an English / German / French scan with ocrLanguage eng+deu</summary>
    static void OcrMultilingual(string inputPath, string outputPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
            using var doc = Document.Open(inputPath);
            string md = doc.ToMarkdown(
                showProgress: false,
                useOcr: true,
                forceOcr: true,
                ocrLanguage: "eng+deu") ?? "";
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"ocrLanguage=eng+deu");
            Console.WriteLine($"multiCharCount={md.Length}");
            Console.WriteLine("=== multilingual ===");
            Console.WriteLine(md);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }
    // doc-end:OcrMultilingual

    // doc-start:OcrAdaptor
    /// <summary>Pass a custom ocrFunction (pseudo engine) to ToMarkdown</summary>
    static void OcrAdaptor(string inputPath, string outputPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
            using var doc = Document.Open(inputPath);
            string md = doc.ToMarkdown(
                showProgress: false,
                useOcr: true,
                forceOcr: true,
                ocrFunction: PseudoOcr) ?? "";
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"adaptorCharCount={md.Length}");
            Console.WriteLine("=== ocrFunction PseudoOcr ===");
            Console.WriteLine(md);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

    /// <summary>Stand-in OCR engine: write known text onto the page</summary>
    static void PseudoOcr(Page page, int dpi, string language, bool keepOcrText)
    {
        Console.WriteLine($"pseudoOcr dpi={dpi} language={language} keepOcrText={keepOcrText}");
        page.InsertFont("helv");
        page.InsertText(new Point(18, 56), "PSEUDO OCR NORTH PIER", fontSize: 14, fontName: "helv");
        page.InsertText(new Point(18, 76), "Berth 4 is open. Tide 07:40.", fontSize: 12, fontName: "helv");
    }
    // doc-end:OcrAdaptor

    // doc-start:OcrDocumentPage
    /// <summary>OCR a full scanned page with Tesseract and reuse the TextPage</summary>
    static void OcrDocumentPage(string inputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        TextPage tp;
        try
        {
            tp = page.GetTextPageOcr(language: "eng", dpi: 150, full: true);
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        string text = page.GetText(textpage: tp) ?? "";
        Console.WriteLine($"pageOcrCharCount={text.Length}");
        Console.WriteLine("=== GetTextPageOcr full true ===");
        Console.WriteLine(text);
    }
    // doc-end:OcrDocumentPage

    // doc-start:OcrImageToPdf
    /// <summary>OCR a pixmap to a 1-page PDF with a Tesseract text layer</summary>
    static void OcrImageToPdf(string inputPath, string outputPath)
    {
        using var src = Document.Open(inputPath);
        using Page page = src[0];
        using Pixmap pix = page.GetPixmap(alpha: false);
        byte[] pdfBytes;
        try
        {
            pdfBytes = pix.PdfOCR2Bytes();
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        using var imgPdf = new Document("pdf", pdfBytes);
        using var doc = new Document();
        doc.InsertPdf(imgPdf);
        doc.Save(outputPath);
        Console.WriteLine($"ocrPdfPageCount={doc.PageCount}");
        using Page ocrPage = imgPdf[0];
        Console.WriteLine("=== PdfOCR2Bytes ===");
        Console.WriteLine(ocrPage.GetText() ?? "");
    }
    // doc-end:OcrImageToPdf
}
