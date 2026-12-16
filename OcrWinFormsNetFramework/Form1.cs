using Newtonsoft.Json;
using Syncfusion.OCRProcessor;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OcrWinFormsNetFramework
{
    public partial class Form1 : Form
    {
        private string selectedPath;
        private string temporaryPdf;
        private string currentJson;
        public Form1()
        {
            InitializeComponent();
            LoadDefaultDocument();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose document for OCR";

                dialog.Filter =
                    "Scanned documents|" +
                    "*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff;*.pdf|" +
                    "All files|*.*";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                // Remove the previous OCR-generated temporary PDF.
                DeleteTemporaryPdf();

                // Set the newly selected document.
                selectedPath = dialog.FileName;

                txtFile.Text = selectedPath;

                // Clear previous OCR results.
                txtRecognized.Clear();

                currentJson = null;

                btnOcr.Enabled = true;

                btnSave.Enabled = false;

                lblStatus.Text =
                    "Document selected. Click Perform OCR.";
            }
        }

        private async void btnOcr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPath) ||
                !File.Exists(selectedPath))
            {
                return;
            }

            btnBrowse.Enabled = false;
            btnOcr.Enabled = false;
            btnSave.Enabled = false;

            txtRecognized.Clear();

            DeleteTemporaryPdf();

            currentJson = null;

            lblStatus.Text = "Performing OCR...";

            try
            {
                OcrResult result = await Task.Run(
                    () => RunOcr(selectedPath));

                temporaryPdf = result.PdfPath;

                currentJson = result.JsonResult;

                // Display OCR text and validation summary.
                StringBuilder display = new StringBuilder();

                display.AppendLine("RECOGNIZED TEXT");
                display.AppendLine("==============================");

                display.AppendLine(result.Text);

                display.AppendLine();
                display.AppendLine("JSON VALIDATION RESULT");
                display.AppendLine("==============================");

                display.AppendLine(result.JsonResult);

                txtRecognized.Text = display.ToString();

                btnSave.Enabled = true;

                if (result.IsAlreadySearchable)
                {
                    lblStatus.Text =
                        "Already searchable PDF. OCR skipped.";
                }
                else
                {
                    lblStatus.Text = string.Format(
                        "OCR completed: {0} page(s), {1} ms.",
                        result.Pages,
                        result.ElapsedMilliseconds);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "OCR failed.";

                MessageBox.Show(
                    this,
                    ex.ToString(),
                    "OCR Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnBrowse.Enabled = true;
                btnOcr.Enabled = true;
            }
        }

        private static OcrResult RunOcr(string path)
        {
            Stopwatch timer = Stopwatch.StartNew();

            string tempPath = Path.Combine(
                Path.GetTempPath(),
                "ocr-" + Guid.NewGuid().ToString("N") + ".pdf");

            Evidence evidence = new Evidence
            {
                Input = Path.GetFileName(path),
                DotnetVersion = Environment.Version.ToString()
            };

            try
            {
                bool isPdf = string.Equals(
                    Path.GetExtension(path),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase);

                bool isAlreadySearchable = false;

                // STEP 1: Check whether the PDF contains searchable text.
                if (isPdf)
                {
                    using (PdfLoadedDocument document =
                        new PdfLoadedDocument(path))
                    {
                        for (int i = 0; i < document.Pages.Count; i++)
                        {
                            string pageText =
                                document.Pages[i].ExtractText();

                            if (!string.IsNullOrWhiteSpace(pageText))
                            {
                                isAlreadySearchable = true;
                                break;
                            }
                        }
                    }
                }

                // STEP 2: Perform OCR only when required.
                if (isAlreadySearchable)
                {
                    // Work with a temporary copy.
                    // Never modify or delete the original PDF.
                    File.Copy(path, tempPath);
                }
                else
                {
                    using (OCRProcessor processor = new OCRProcessor())
                    {
                        processor.Settings.Language = Languages.English;

                        if (isPdf)
                        {
                            using (PdfLoadedDocument document =
                                new PdfLoadedDocument(path))
                            {
                                processor.PerformOCR(document);

                                document.Save(tempPath);
                            }
                        }
                        else
                        {
                            // Convert the input image into a PDF.
                            using (PdfDocument document = new PdfDocument())
                            using (PdfBitmap bitmap = new PdfBitmap(path))
                            {
                                PdfPage page = document.Pages.Add();

                                SizeF pageSize = page.GetClientSize();

                                page.Graphics.DrawImage(
                                    bitmap,
                                    0,
                                    0,
                                    pageSize.Width,
                                    pageSize.Height);

                                using (MemoryStream stream =
                                    new MemoryStream())
                                {
                                    document.Save(stream);

                                    stream.Position = 0;

                                    using (PdfLoadedDocument loaded =
                                        new PdfLoadedDocument(stream))
                                    {
                                        processor.PerformOCR(loaded);

                                        loaded.Save(tempPath);
                                    }
                                }
                            }
                        }
                    }
                }

                // STEP 3: Extract text from the final PDF.
                StringBuilder recognized = new StringBuilder();

                int pages;

                using (PdfLoadedDocument pdf =
                    new PdfLoadedDocument(tempPath))
                {
                    pages = pdf.Pages.Count;

                    for (int i = 0; i < pages; i++)
                    {
                        if (i > 0)
                        {
                            recognized.AppendLine();
                        }

                        recognized.AppendLine(
                            "--- Page " + (i + 1) + " ---");

                        recognized.AppendLine(
                            pdf.Pages[i].ExtractText());
                    }
                }

                timer.Stop();

                // STEP 4: Populate evidence.
                evidence.PdfPageCount = pages;

                evidence.IsAlreadySearchable = isAlreadySearchable;

                evidence.ElapsedMs = timer.ElapsedMilliseconds;

                evidence.PeakMemoryMb =
                    Process.GetCurrentProcess().PeakWorkingSet64
                    / (1024 * 1024);

                evidence.SyncfusionVersion = SyncfusionVersion();

                // STEP 5: Validate the expected pay stub fields.
                ValidatePayStub(
                    recognized.ToString(),
                    evidence);

                // STEP 6: Generate JSON.
                string json = JsonConvert.SerializeObject(
                    evidence,
                    Formatting.Indented);

                return new OcrResult
                {
                    PdfPath = tempPath,

                    Text = recognized.ToString(),

                    Pages = pages,

                    ElapsedMilliseconds = timer.ElapsedMilliseconds,

                    IsAlreadySearchable = isAlreadySearchable,

                    JsonResult = json
                };
            }
            catch
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch (IOException)
                {
                }

                throw;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(temporaryPdf) ||
                !File.Exists(temporaryPdf))
            {
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF file|*.pdf";

                dialog.DefaultExt = "pdf";

                dialog.FileName =
                    Path.GetFileNameWithoutExtension(selectedPath)
                    + "-searchable.pdf";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    // Save searchable PDF.
                    if (!string.Equals(
                        Path.GetFullPath(temporaryPdf),
                        Path.GetFullPath(dialog.FileName),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(
                            temporaryPdf,
                            dialog.FileName,
                            true);
                    }

                    // Save JSON evidence.
                    string jsonPath = Path.Combine(
                        Path.GetDirectoryName(dialog.FileName),
                        Path.GetFileNameWithoutExtension(dialog.FileName)
                        + "-summary.json");

                    File.WriteAllText(
                        jsonPath,
                        currentJson ?? "{}");

                    lblStatus.Text =
                        "PDF and JSON evidence saved successfully.";

                    MessageBox.Show(
                        this,
                        "Files saved successfully:\n\n" +
                        dialog.FileName + "\n" +
                        jsonPath,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        ex.Message,
                        "Save Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void LoadDefaultDocument()
        {
            try
            {
                // Get the application's executable directory.
                string applicationPath = AppDomain.CurrentDomain.BaseDirectory;

                // Default fictional pay stub.
                string defaultFilePath = Path.Combine(
                    applicationPath,
                    "SampleFiles",
                    "paystub.png");

                if (File.Exists(defaultFilePath))
                {
                    // Set the default input document.
                    selectedPath = defaultFilePath;

                    // Display the selected document path.
                    txtFile.Text = selectedPath;

                    // Clear previous results.
                    txtRecognized.Clear();

                    currentJson = null;

                    // Enable OCR.
                    btnOcr.Enabled = true;

                    // Disable saving until OCR completes.
                    btnSave.Enabled = false;

                    lblStatus.Text =
                        "Default pay stub loaded. Click Perform OCR to continue.";
                }
                else
                {
                    selectedPath = null;

                    txtFile.Clear();

                    btnOcr.Enabled = false;

                    btnSave.Enabled = false;

                    lblStatus.Text =
                        "Default sample not found. Please browse a document.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Unable to load the default document.\n\n" +
                    ex.Message,
                    "Default Document Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        //    private static void ValidatePayStub(
        //string extractedText,
        //Evidence evidence)
        //    {
        //        // Normalize whitespace for reliable comparison.
        //        string normalizedText = Regex.Replace(
        //            extractedText,
        //            @"\s+",
        //            " ").Trim();

        //        evidence.Notes["OcrTextLength"] =
        //            extractedText.Length.ToString();

        //        evidence.Notes["OcrText"] = normalizedText;

        //        string[] expected =
        //        {
        //    "Northwind Example Co",
        //    "Jane Q. Sample",
        //    "01 Nov 2026 - 15 Nov 2026",
        //    "2,500.00"
        //};

        //        string[] labels =
        //        {
        //    "Employer",
        //    "Employee",
        //    "PayPeriod",
        //    "GrossEarnings"
        //};

        //        for (int i = 0; i < expected.Length; i++)
        //        {
        //            bool found = normalizedText.IndexOf(
        //                expected[i],
        //                StringComparison.OrdinalIgnoreCase) >= 0;

        //            evidence.Notes[labels[i] + "Found"] =
        //                expected[i] + " -> " + found;
        //        }
        //    }

        // Label-based patterns: they read whatever follows the label, so they work on any pay stub
        // and are no longer tied to one fixed set of values.
        private const string NextLabel =
            @"(?=\s+(?:Employer|Employee|Pay\s*Period|Pay\s*Date|Gross|Net|Earnings|Deductions|Hours|Rate|YTD)\b|$)";

        private static readonly Regex EmployerRegex = new Regex(
            @"\bEmployer(?:\s*Name)?\s*[:\-]?\s*(?<v>.+?)" + NextLabel,
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Fallback: a company name ending in a common suffix.
        private static readonly Regex CompanyFallbackRegex = new Regex(
            @"(?<v>(?:[A-Z][\w&.'-]*\s+){1,4}(?:Co|Corp|Inc|LLC|Ltd|Company)\b\.?)",
            RegexOptions.Compiled);

        private static readonly Regex EmployeeRegex = new Regex(
            @"\bEmployee(?:\s*Name)?\s*[:\-]?\s*(?<v>.+?)" + NextLabel,
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // "01 Nov 2026 - 15 Nov 2026", "11/01/2026 to 11/15/2026", "2026-11-01 - 2026-11-15"
        private const string DatePart =
            @"(?:\d{1,2}\s+[A-Za-z]{3,9}\.?,?\s+\d{4}|[A-Za-z]{3,9}\.?\s+\d{1,2},?\s+\d{4}|\d{1,2}[/.\-]\d{1,2}[/.\-]\d{2,4}|\d{4}-\d{2}-\d{2})";

        private static readonly Regex PayPeriodRegex = new Regex(
            @"(?<start>" + DatePart + @")\s*(?:-|–|—|to|through)\s*(?<end>" + DatePart + @")",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex GrossRegex = new Regex(
            @"\bGross(?:\s*(?:Earnings|Pay|Wages))?\s*[:\-]?\s*\$?\s*(?<v>\d{1,3}(?:,\d{3})*(?:\.\d{2})|\d+(?:\.\d{2}))",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static void ValidatePayStub(string extractedText, Evidence evidence)
        {
            // Normalize whitespace so values split across lines still match.
            string text = Regex.Replace(extractedText, @"\s+", " ").Trim();

            evidence.Notes["OcrTextLength"] = extractedText.Length.ToString();
            evidence.Notes["OcrText"] = text;

            string employer = FirstGroup(EmployerRegex, text, "v")
                              ?? FirstGroup(CompanyFallbackRegex, text, "v");
            string employee = FirstGroup(EmployeeRegex, text, "v");

            string payPeriod = null;
            Match period = PayPeriodRegex.Match(text);
            if (period.Success)
            {
                payPeriod = period.Groups["start"].Value.Trim() + " - " +
                            period.Groups["end"].Value.Trim();
            }

            string gross = FirstGroup(GrossRegex, text, "v");

            SetField(evidence, "Employer", employer);
            SetField(evidence, "Employee", employee);
            SetField(evidence, "PayPeriod", payPeriod);
            SetField(evidence, "GrossEarnings", gross == null ? null : "" + gross);
        }

        private static string FirstGroup(Regex regex, string text, string group)
        {
            Match m = regex.Match(text);
            if (!m.Success) return null;
            string v = m.Groups[group].Value.Trim().TrimEnd(':', '-', ',');
            return v.Length == 0 ? null : v;
        }

        // Records the extracted value, or flags it for worker review when it was not found.
        private static void SetField(Evidence evidence, string name, string value)
        {
            evidence.Notes[name] = value ?? "";
            evidence.Notes[name + "Status"] = value == null
                ? "NOT FOUND - needs review against source"
                : "Extracted";
        }
        private static string SyncfusionVersion()
        {
            var assembly = AppDomain.CurrentDomain
                .GetAssemblies()
                .FirstOrDefault(a =>
                    a.GetName().Name.StartsWith("Syncfusion.") &&
                    a.GetName().Name != "Syncfusion.Licensing");

            return assembly != null
                ? assembly.GetName().Version.ToString()
                : "unknown";
        }

        private void DeleteTemporaryPdf()
        {
            if (string.IsNullOrEmpty(temporaryPdf))
                return;

            try
            {
                // Never delete the original input document.
                if (!string.Equals(
                    Path.GetFullPath(temporaryPdf),
                    Path.GetFullPath(selectedPath ?? ""),
                    StringComparison.OrdinalIgnoreCase))
                {
                    if (File.Exists(temporaryPdf))
                    {
                        File.Delete(temporaryPdf);
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }

            temporaryPdf = null;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DeleteTemporaryPdf();
            base.OnFormClosed(e);
        }

        private sealed class OcrResult
        {
            public string PdfPath { get; set; }

            public string Text { get; set; }

            public int Pages { get; set; }

            public long ElapsedMilliseconds { get; set; }

            public bool IsAlreadySearchable { get; set; }

            public string JsonResult { get; set; }
        }
        private sealed class Evidence
        {
            public string SyncfusionVersion { get; set; } = "";

            public string DotnetVersion { get; set; } = "";

            public string Input { get; set; } = "";

            public int PdfPageCount { get; set; }

            public bool IsAlreadySearchable { get; set; }

            public long ElapsedMs { get; set; }

            public long PeakMemoryMb { get; set; }

            public string Exception { get; set; }

            public Dictionary<string, string> Notes { get; set; }
                = new Dictionary<string, string>();
        }
    }
}
