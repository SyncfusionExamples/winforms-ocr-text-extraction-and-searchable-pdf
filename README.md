# Extract Text and Create Searchable PDFs in Windows Forms Using Syncfusion® .NET OCR Library

A lightweight **Windows Forms (.NET Framework 4.8)** sample that demonstrates how to recognize text from scanned documents and images using the [Syncfusion .NET OCR Library](https://www.syncfusion.com/document-sdk/net-pdf-library/ocr-process). The application lets users browse a document, perform OCR when needed, display recognized text, validate expected pay stub details, and save a searchable PDF with a JSON validation summary.

## Application controls

| Control | Description |
| --- | --- |
| **Browse Document** | Select a scanned PDF or an image (PNG, JPEG, BMP, or TIFF). |
| **Perform OCR** | Check for extractable text in PDFs; skip OCR for PDFs detected as searchable, or run OCR on scanned documents and images. |
| **Recognized Text** | Display extracted text and JSON validation results. |
| **Save Searchable PDF** | Save the resulting PDF and its JSON summary to the selected folder. |

## Features

* OCR text recognition from scanned PDFs and images
* Generate searchable PDFs from scanned documents
* Detect already searchable PDFs to avoid adding duplicate OCR text layers
* Display recognized text in the Windows Forms application
* Validate fictional pay stub fields: employer, employee, pay period, and gross earnings
* Generate JSON evidence containing extracted text, field-validation results, page count, execution time, and environment details
* Save the searchable PDF and JSON summary together
* Display OCR processing status and errors

## Project structure

```text
OcrWinFormsNetFramework
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
├── App.config
├── OcrWinFormsNetFramework.csproj
└── README.md
```

## Prerequisites

* Windows with **.NET Framework 4.8**
* Visual Studio 2022 with the **.NET desktop development** workload and .NET Framework 4.8 targeting pack
* **Syncfusion.Pdf.OCR.WinForms** NuGet package (version `35.2.15` in this sample)
* **Newtonsoft.Json** NuGet package for JSON serialization
* Required Syncfusion OCR/Tesseract runtime binaries and English language data, as applicable to the installed package
* A valid Syncfusion license key

## Run

1. Open `OcrWinFormsNetFramework.csproj` in Visual Studio.
2. Restore the NuGet packages and configure the required OCR runtime dependencies.
3. Register your Syncfusion license key before initializing Syncfusion components.
4. Build the solution and press **F5**.
5. Click **Browse Document** and select a scanned PDF or image.
6. Click **Perform OCR** to display the recognized text and validation results.
7. Click **Save Searchable PDF** to save the PDF and JSON summary.

## Syncfusion license

Register a valid license key in `Program.cs` before starting the form:

```csharp
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(
    "YOUR_SYNCFUSION_LICENSE_KEY");
```

A free community license may be available at [Syncfusion Community License](https://www.syncfusion.com/products/communitylicense).

## Sample pay stub validation

The sample checks for the following **fictional** values in the extracted text:

| Field | Expected value |
| --- | --- |
| Employer | `Northwind Example Co` |
| Employee | `Jane Q. Sample` |
| Pay period | `01 Nov 2026 - 15 Nov 2026` |
| Gross earnings | `2,500.00` |

Each check is reported as `True` or `False` in the JSON summary. A `False` result can also mean that the selected document uses different values; it does not necessarily indicate an OCR error.

## Generated output

After saving, the selected folder contains:

```text
paystub-searchable.pdf
paystub-searchable-summary.json
```

The JSON summary includes the input filename, PDF page count, whether OCR was skipped, elapsed processing time, recognized text, and expected-field checks. Actual values depend on the input and execution environment.

## References

* [Syncfusion OCR Processor documentation](https://help.syncfusion.com/document-processing/data-extraction/net/ocr-processor/features)
* [Syncfusion PDF text extraction](https://help.syncfusion.com/document-processing/pdf/pdf-library/net/working-with-text-extraction)
