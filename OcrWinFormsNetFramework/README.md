# Syncfusion OCR Windows Forms (.NET Framework 4.8)

This is a **classic Windows Forms App (.NET Framework)** project, with Form1.cs and a Form1.Designer.cs editable in the Visual Studio Windows Forms Designer.

## Open and run
1. On Windows, open `OcrWinFormsNetFramework.csproj` in Visual Studio 2022 with the **.NET desktop development** workload and **.NET Framework 4.8 targeting pack** installed.
2. Restore NuGet packages. This project references **Syncfusion.Pdf.OCR.WinForms 35.2.15** (not the .NET Core OCR package).
3. Ensure Syncfusion OCR runtime Tesseract binaries and English tessdata are deployed as required by your package/version. See https://help.syncfusion.com/document-processing/data-extraction/net/ocr-processor/getting-started-overview and https://help.syncfusion.com/document-processing/data-extraction/net/ocr-processor/how-to-perform-ocr-for-a-pdf-document-using-csharp-and-vb
4. Register a valid Syncfusion license if required by your environment.
5. Build and start the project.
6. Browse for a pay stub PNG (the image from your existing console sample is suitable), click **Perform OCR**, inspect recognized text, and click **Save Searchable PDF**.

## What it does
- Accepts PNG/JPEG/BMP/TIFF images and scanned PDFs.
- For images, embeds the image into a PDF, performs OCR, then saves the searchable PDF.
- For PDFs, OCRs the loaded PDF directly.
- Extracts text from the resulting PDF to display in the UI.
- Does **not** automatically parse employer, pay period, or gross pay into separate fields.

## Important
- This sample has not been built or run on Windows in this environment. Confirm NuGet restore, native Tesseract runtime files, and OCR behavior on your Windows machine.
- For production, handle image orientation, scaling, PDF page sizing, and source file validation according to your documents.
