# 43-FormFields

Documentation: [43-FormFields](https://mupdfnet.readthedocs.io/en/latest/examples/formfields/index.html).

List the PDF AcroForm with `Document.GetFormFields`, then change values and export CSV / JSON.

Each feature is its own method in `Program.cs` (`FieldCounts`, `ListFields`, `SetFieldValue`, `ExportCsv`, and the others). `FormFields()` opens `widgets.pdf` and runs those methods.

Uses the same one-page `widgets.pdf` as [08-FormWidgets](../08-FormWidgets/). `GetFormFields` is document-wide: radio buttons collapse to one `plan` field, unlike `Page.Widgets` which lists each widget instance. `widgets.pdf` is already a parent-child form, so the repair methods return `false`. `SetValue` / `FromDicts` / `FromJson` / `FromCsv` change values in memory only; the input PDF is not overwritten.

## Package

- [MuPDF.NET](https://www.nuget.org/packages/MuPDF.NET)

## Input / output

| | Path |
|--|------|
| Input | `Input/MuPDF.NET/widgets.pdf` |
| Output | `Output/MuPDF.NET/43-FormFields/fields.csv`, `fields.json`, `formfields.png` |
| Expected | `formfields.txt`, `fields.csv`, `fields.json`, `formfields.png.sha256` |

## Run

```powershell
dotnet run --project MuPDF.NET\43-FormFields
```

## APIs used

- `Document.GetFormFields`
- `FormFields.Doc` / `Fields` / `CountFlatRbgs` / `CountFlatFields` / `CountFieldWidgets`
- `FormFields.FieldNames` / `FieldInfo` / `ListValidTerminalFields`
- `FormFields.RepairFieldWidget` / `RepairFlatRbg` / `RepairFlatField` / `Refresh`
- `FormFields.SetValue`
- `FormFields.ToDicts` / `FromDicts` / `ToJson` / `FromJson` / `ToCsv` / `FromCsv`

## Related

- [`08-FormWidgets`](../08-FormWidgets/) — same PDF, `Page.Widgets` lists each widget on the page
- [`39-GetKeyValues`](../39-GetKeyValues/) — same PDF, `Utils.GetKeyValues` name → value bags
