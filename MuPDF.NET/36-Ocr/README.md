# 36-Ocr

Documentation: [36-Ocr](https://mupdfnet.readthedocs.io/en/latest/examples/ocr/index.html).

OCR four fixtures with the APIs from the MuPDF.NET OCR page: layout `ToMarkdown`, native `GetText` vs hybrid `GetTextPageOcr(full: false)` (native text and image OCR together), multilingual `ocrLanguage`, a custom `ocrFunction` (pseudo engine), full-page Tesseract, and `Pixmap.PdfOCR2Bytes`.

| Fixture | What it is |
|--|--|
| `ocr-scan.pdf` | Image-only copier scan. `GetText` is empty. The layout heuristic skips it; `forceOcr: true` still OCRs it. |
| `ocr-hybrid.pdf` | Native North Pier text plus a scanned slip image. `GetText` is the native lines; `GetTextPageOcr(full: false)` keeps those lines and OCRs the slip in one string. |
| `ocr-mixed.pdf` | Native lines plus a clean image. `useOcr: false` omits the image lines. `useOcr: false` with `forceOcr: true` still reads them, same as `forceOcr: true`. |
| `ocr-multilingual.pdf` | Image-only English / German / French scan. `ocrLanguage: "eng+deu"`. |

## Sample methods

`ProbeEngines()`, `OcrScanOffVsOn()`, `OcrUseVsForce()`, `OcrHybrid()`, `OcrHybridTogether()`, `OcrMultilingual()`, `OcrAdaptor()`, `OcrDocumentPage()`, `OcrImageToPdf()` in `Program.cs`.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Prerequisites

- Same layout setup as `33-ToJsonLayout` for `ToMarkdown` OCR. Without layout, those methods print `LAYOUT_UNAVAILABLE` and skip.
- OCR engine: RapidOCR on .NET 8, or Tesseract. Without either, layout methods print `OCR_UNAVAILABLE`. `OcrAdaptor()` does not need those engines: it passes a pseudo `ocrFunction`.
- Tesseract + tessdata for `GetTextPageOcr` and `PdfOCR2Bytes`. Without Tesseract those methods print `TESSERACT_UNAVAILABLE`. With Tesseract they still run; the harness does not bit-compare their OCR text (noisy scans differ by OS / Tesseract version). RapidOCR `ToMarkdown` is the portable golden. Ubuntu 22.04: `sudo apt install tesseract-ocr tesseract-ocr-eng` then `export TESSDATA_PREFIX=/usr/share/tesseract-ocr/4.00/tessdata` if you want those two APIs as well.

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/ocr-scan.pdf`, `ocr-hybrid.pdf`, `ocr-mixed.pdf`, `ocr-multilingual.pdf` |
| Output | `Output/MuPDF.NET/36-Ocr/` (`ocr-off.md`, `ocr-on.md`, `ocr-heuristic.md`, `ocr-force.md`, `ocr-force-ignores-use.md`, `ocr-mixed-off.md`, `ocr-mixed-heuristic.md`, `ocr-mixed-force.md`, `ocr-mixed-force-ignores-use.md`, `ocr-hybrid-together.txt`, `ocr-multilingual.md`, `ocr-adaptor.md`, `ocr-images.pdf`, page PNGs) |
| Expected | `ocr.txt` + Markdown + `ocr-images.summary.txt` + PNG SHA-256 |

## Run

```powershell
dotnet run --project MuPDF.NET\36-Ocr
```

## APIs used

- `Utils.RapidOcrAvailable`
- `Utils.TESSDATA_PREFIX`
- `MuPDF4LLM.LayoutAvailable` / `MuPDF4LLM.SetLayout(true)`
- `Document.ToMarkdown(..., useOcr, forceOcr, ocrLanguage, ocrFunction)` — `OcrUseVsForce` runs all four `useOcr` / `forceOcr` pairs on `ocr-scan.pdf` and `ocr-mixed.pdf`
- `Page.GetText` / `Page.GetTextPageOcr`
- `Pixmap.PdfOCR2Bytes`

## Related

- [`32-ToMarkdown`](../32-ToMarkdown/) — text PDF, OCR off
- [`04-TextExtractSearch`](../04-TextExtractSearch/) — `Page.GetText` (no OCR)
