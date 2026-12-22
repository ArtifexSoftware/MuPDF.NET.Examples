using System.Linq;
using System.Text;
using MuPDF.NET;
using MuPDF.NET.Examples.Common;

namespace MuPDF.NET.Examples.MuPDFNet.AcroFormFields;

internal static class Program
{
    static void Main(string[] args)
    {
        ExampleArgs.Parse(args);
        ConsoleEx.Title("MuPDF.NET / 43-FormFields");
        FormFields();
    }

    // help:skip — calls the feature segments below, then checks the harness baseline.
    static void FormFields()
    {
        string input = ExamplePaths.MuPdfNetInput("widgets.pdf");
        string recalcInput = ExamplePaths.MuPdfNetInput("recalculate-form.pdf");
        string csvPath = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "fields.csv");
        string jsonPath = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "fields.json");
        string png = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "formfields.png");
        string recalcPdf = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "recalculate.pdf");
        string recalcBeforePng = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "recalculate-before.png");
        string recalcPng = ExamplePaths.Output("MuPDF.NET", "43-FormFields", "recalculate.png");
        var check = new ResultCheck("MuPDF.NET", "43-FormFields");
        var sb = new StringBuilder();

        ConsoleEx.Info($"Opened: {input}");
        ConsoleEx.Info($"Opened: {recalcInput}");
        var previous = Console.Out;
        using (var capture = new StringWriter(sb))
        {
            Console.SetOut(capture);
            try
            {
                using (var doc = Document.Open(input))
                {
                    using (Page page = doc[0])
                    using (Pixmap pix = page.GetPixmap(matrix: new Matrix(2, 2)))
                        pix.Save(png);

                    var fields = doc.GetFormFields();
                    FieldCounts(fields);
                    ListFields(fields);
                    ListTerminalFields(fields);
                    RepairFields(fields);
                    SetFieldValue(fields);
                    ImportFromDicts(fields);
                    ImportFromJson(fields);
                    ImportFromCsv(fields, csvPath);
                    ExportJson(fields, jsonPath);
                    ExportCsv(fields, csvPath);
                }

                RecalculateForm(recalcInput, recalcPdf);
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
            // FromCsv/FromDicts/FromJson print extra status lines; keep one line per sample method.
            if (line.StartsWith("from_csv(", StringComparison.Ordinal)
                || line.StartsWith("Fields successfully updated:", StringComparison.Ordinal)
                || line.StartsWith("invalid font", StringComparison.Ordinal))
                continue;
            dump.Append(line).Append('\n');
        }

        Console.Write(dump.ToString());

        using (var beforeDoc = Document.Open(recalcInput))
        using (Page beforePage = beforeDoc[0])
        using (Pixmap pix = beforePage.GetPixmap(matrix: new Matrix(2, 2), annots: true))
            pix.Save(recalcBeforePng);

        using (var recalcDoc = Document.Open(recalcPdf))
        using (Page recalcPage = recalcDoc[0])
        using (Pixmap pix = recalcPage.GetPixmap(matrix: new Matrix(2, 2), annots: true))
            pix.Save(recalcPng);

        check.Text(dump.ToString(), "formfields.txt");
        check.Text(File.ReadAllText(csvPath), "fields.csv");
        check.Text(File.ReadAllText(jsonPath), "fields.json");
        check.FileSha256(png, "formfields.png.sha256");
        check.Properties(PdfFingerprint.FromFile(recalcPdf), "recalculate.summary.txt");
        check.FileSha256(recalcBeforePng, "recalculate-before.png.sha256");
        check.FileSha256(recalcPng, "recalculate.png.sha256");
        check.Finish();
    }

    // doc-start:FieldCounts
    /// <summary>Read FormFields counts and the owning document</summary>
    static void FieldCounts(FormFields fields)
    {
        Console.WriteLine($"fields.Doc.PageCount = {fields.Doc.PageCount}");
        Console.WriteLine($"fields.Fields.Count = {fields.Fields.Count}");
        Console.WriteLine($"fields.CountFlatRbgs = {fields.CountFlatRbgs}");
        Console.WriteLine($"fields.CountFlatFields = {fields.CountFlatFields}");
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }
    // doc-end:FieldCounts

    // doc-start:ListFields
    /// <summary>List every AcroForm field name, type, and value</summary>
    static void ListFields(FormFields fields)
    {
        foreach (string name in fields.FieldNames())
        {
            var info = fields.FieldInfo(name);
            Console.WriteLine($"{name} {info["type"]} {info["value"]}");
        }
    }
    // doc-end:ListFields

    // doc-start:ListTerminalFields
    /// <summary>List terminal fields whose values can be changed</summary>
    static void ListTerminalFields(FormFields fields)
    {
        var terminal = fields.ListValidTerminalFields();
        Console.WriteLine($"terminalCount={terminal.Count}");
        foreach (var item in terminal.OrderBy(t => Convert.ToString(t["name"]), StringComparer.Ordinal))
            Console.WriteLine($"{item["name"]} {item["type"]} {item["value"]}");
    }
    // doc-end:ListTerminalFields

    // doc-start:RepairFields
    /// <summary>Repair flat field structure, then rebuild the synopsis</summary>
    static void RepairFields(FormFields fields)
    {
        // widgets.pdf is already a parent-child form; these return false.
        Console.WriteLine($"repairFieldWidget={fields.RepairFieldWidget("fullName")}");
        Console.WriteLine($"repairFlatRbg={fields.RepairFlatRbg("plan")}");
        Console.WriteLine($"repairFlatField={fields.RepairFlatField("country")}");
        fields.Refresh();
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }
    // doc-end:RepairFields

    // doc-start:SetFieldValue
    /// <summary>Set one terminal field value</summary>
    static void SetFieldValue(FormFields fields)
    {
        fields.SetValue("fullName", "Ada Byron");
        Console.WriteLine($"fullName={fields.FieldInfo("fullName")["value"]}");
    }
    // doc-end:SetFieldValue

    // doc-start:ImportFromDicts
    /// <summary>Export fields to dictionaries, then import a new value</summary>
    static void ImportFromDicts(FormFields fields)
    {
        Console.WriteLine($"dictCount={fields.ToDicts().Count}");
        fields.FromDicts(new List<Dictionary<string, object>>
        {
            new() { ["field"] = "language", ["new_value"] = "Python" },
        });
        Console.WriteLine($"language={fields.FieldInfo("language")["value"]}");
    }
    // doc-end:ImportFromDicts

    // doc-start:ImportFromJson
    /// <summary>Import a field value from JSON</summary>
    static void ImportFromJson(FormFields fields)
    {
        fields.FromJson("[{\"field\":\"country\",\"new_value\":\"Japan\"}]");
        Console.WriteLine($"country={fields.FieldInfo("country")["value"]}");
    }
    // doc-end:ImportFromJson

    // doc-start:ImportFromCsv
    /// <summary>Import a field value from a CSV file produced by ToCsv</summary>
    static void ImportFromCsv(FormFields fields, string csvPath)
    {
        string importCsvPath = Path.Combine(Path.GetDirectoryName(csvPath)!, "fields-import.csv");
        File.WriteAllText(
            importCsvPath,
            "field,type,format,editable,choices,current_value,new_value\nemail,text,string,yes,,ada@example.com,ada@artifex.com\n",
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        fields.FromCsv(importCsvPath);
        Console.WriteLine($"email={fields.FieldInfo("email")["value"]}");
    }
    // doc-end:ImportFromCsv

    // doc-start:ExportJson
    /// <summary>Export editable fields as JSON</summary>
    static void ExportJson(FormFields fields, string jsonPath)
    {
        string json = fields.ToJson();
        fields.ToJson(file: jsonPath);
        Console.WriteLine($"jsonChars={json.Length}");
    }
    // doc-end:ExportJson

    // doc-start:ExportCsv
    /// <summary>Export editable fields as CSV</summary>
    static void ExportCsv(FormFields fields, string csvPath)
    {
        string csv = fields.ToCsv();
        File.WriteAllText(csvPath, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"csvChars={csv.Length}");
    }
    // doc-end:ExportCsv

    // doc-start:RecalculateForm
    /// <summary>Rebuild widget appearances after JavaScript cross-field calculations</summary>
    static void RecalculateForm(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            Console.WriteLine("---before---");
            DumpWidgets(page);

            var fields = doc.GetFormFields();
            // RecalculateForm runs /AA/C JavaScript and rebuilds widget appearances.
            // Document.RecalculateForm is the same method on the owning document.
            fields.RecalculateForm();

            Console.WriteLine("---after---");
            DumpWidgets(page);

            doc.Save(outputPath);
        }
    }
    // doc-end:RecalculateForm

    // doc-start:DumpWidgets
    /// <summary>Print each widget name and value</summary>
    static void DumpWidgets(Page page)
    {
        foreach (Widget w in page.Widgets().OrderBy(w => w.FieldName ?? "", StringComparer.Ordinal))
            Console.WriteLine($"{w.FieldName}={w.FieldValue ?? ""}");
    }
    // doc-end:DumpWidgets
}
