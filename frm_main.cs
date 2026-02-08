
using Pandoc;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Text;
using System.Threading.Tasks;

namespace convert_md_to_

{


    public partial class frm_main : Form
    {            // Define paths
        static string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string pandocExe = Path.Combine(appDirectory, "tools", "pandoc.exe");
        static string? _inputFilePath; // = Path.Combine(appDirectory, "simple.md");  
        
        public frm_main()
        {
            InitializeComponent();
            SetupDropTarget();

            // Remove maximize button only
            this.MaximizeBox = false;

            // Remove minimize button too
            this.MinimizeBox = false; 

            // Optional: Also disable maximize via system menu
            //this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;

            lbl_ionfoDrop.TextAlign = ContentAlignment.MiddleCenter; // ← This works on Label!
            btn_go.Enabled = false;
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            // Validate files exist
            if (!File.Exists(pandocExe))
            {
                MessageBox.Show("❌ pandoc.exe not found at: {pandocExe}");
               // Console.WriteLine($"❌ pandoc.exe not found at: {pandocExe}");
                return;
            }

        }
   
        private void SetupDropTarget()
        {
            // Now using a Label named 'dropLabel'
            dropPanel.AllowDrop = true;
            dropPanel.DragEnter += DropPanel_DragEnter;
            dropPanel.DragDrop += DropPanel_DragDrop;
        }
      
        private void DropPanel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files.Length == 1)
                {
                    string ext = Path.GetExtension(files[0]).ToLowerInvariant();
                    if (ext == ".md" || ext == ".txt")
                    {
                        e.Effect = DragDropEffects.Copy;
                        return;
                    }
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void DropPanel_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            string filePath = files[0];

            // ✅ Update label text
            _inputFilePath = filePath;
            dropPanel.Text = $"📄 {filePath}";

            lbl_ionfoDrop.Text = $"📄 {Path.GetFileName(filePath)}";

            // Optional: Process the file
            ProcessDroppedFile(filePath);

            // Enable button only when a valid file is dropped
            btn_go.Enabled = true;
        }

        private void ProcessDroppedFile(string filePath)
        {
            // Example: show path or convert with Pandoc
            MessageBox.Show($"File ready:\n{filePath}");
        }

        private void btn_go_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(_inputFilePath) || !File.Exists(_inputFilePath))
            {
                MessageBox.Show("Please drop a .md or .txt file first.", "No Input File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 💾 Show Save As dialog
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Word Document (*.docx)|*.docx|All files (*.*)|*.*";
                saveDialog.Title = "Save Converted Document";
                saveDialog.FileName = Path.GetFileNameWithoutExtension(_inputFilePath) + ".docx";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return; // User canceled

                string outputDocx = saveDialog.FileName;

                // 🛠️ Run conversion
                ConvertToDocxAsync(_inputFilePath, outputDocx);
            }
        }

        private async Task ConvertToDocxAsync(string inputMd, string outputDocx)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string pandocExe = Path.Combine(appDir, "tools", "pandoc.exe");

            if (!File.Exists(pandocExe))
            {
                MessageBox.Show($"pandoc.exe not found in:\n{Path.GetDirectoryName(pandocExe)}", "Missing Pandoc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = pandocExe,
                    Arguments = $"\"{inputMd}\" -f markdown -t docx -o \"{outputDocx}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                }
            };

            try
            {
                process.Start();
                string error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    MessageBox.Show($"✅ Conversion successful!\nSaved to:\n{outputDocx}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"❌ Pandoc failed:\n{error}", "Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"💥 Unexpected error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

