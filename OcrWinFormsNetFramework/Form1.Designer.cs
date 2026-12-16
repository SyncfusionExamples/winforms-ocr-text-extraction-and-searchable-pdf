namespace OcrWinFormsNetFramework
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnOcr;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.TextBox txtRecognized;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.FlowLayoutPanel actions;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnOcr = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.txtRecognized = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblInput = new System.Windows.Forms.Label();
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            this.Text = "Syncfusion OCR - .NET Framework 4.8";
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(12);
            this.layout.ColumnCount = 2;
            this.layout.RowCount = 4;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.lblInput.Text = "Input document:";
            this.lblInput.AutoSize = true;
            this.lblInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFile.ReadOnly = true;
            this.actions.AutoSize = true;
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBrowse.Text = "Browse Document";
            this.btnBrowse.AutoSize = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            this.btnOcr.Text = "Perform OCR";
            this.btnOcr.AutoSize = true;
            this.btnOcr.Enabled = false;
            this.btnOcr.Click += new System.EventHandler(this.btnOcr_Click);
            this.btnSave.Text = "Save Searchable PDF";
            this.btnSave.AutoSize = true;
            this.btnSave.Enabled = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.actions.Controls.Add(this.btnBrowse);
            this.actions.Controls.Add(this.btnOcr);
            this.actions.Controls.Add(this.btnSave);
            this.txtRecognized.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRecognized.Multiline = true;
            this.txtRecognized.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtRecognized.WordWrap = false;
            this.txtRecognized.ReadOnly = true;
            this.txtRecognized.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblStatus.Text = "Select a scanned image (PNG/JPEG/BMP/TIFF) or scanned PDF.";
            this.lblStatus.AutoSize = true;
            this.layout.Controls.Add(this.lblInput, 0, 0);
            this.layout.Controls.Add(this.txtFile, 1, 0);
            this.layout.Controls.Add(this.actions, 0, 1);
            this.layout.SetColumnSpan(this.actions, 2);
            this.layout.Controls.Add(this.txtRecognized, 0, 2);
            this.layout.SetColumnSpan(this.txtRecognized, 2);
            this.layout.Controls.Add(this.lblStatus, 0, 3);
            this.layout.SetColumnSpan(this.lblStatus, 2);
            this.Controls.Add(this.layout);
            this.ResumeLayout(false);
        }
    }
}
