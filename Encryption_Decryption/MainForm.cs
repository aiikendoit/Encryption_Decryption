using System;
using System.IO;
using System.Text;
using System.Windows.Forms;



namespace Encryption_Decryption
{
    public partial class MainForm : Form
    {
        //private string loadedContent = string.Empty;
        //private string currentFilePath = string.Empty;

        private byte[] loadedBytes = null;
        private string currentFilePath = string.Empty;
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //UPLOAD
        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "All files (*.*)|*.*";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                currentFilePath = dlg.FileName;
                loadedBytes = File.ReadAllBytes(currentFilePath);
                lblStatus.Text = $"Loaded: {Path.GetFileName(currentFilePath)}";
            }
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (loadedBytes == null)
            {
                MessageBox.Show("Please upload a file first!");
                return;
            }

            int shift = (int)nudShift.Value;
            byte[] encrypted = ByteShiftCipher(loadedBytes, shift);
            SaveBytesToFile(encrypted, "_encrypted");
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (loadedBytes == null)
            {
                MessageBox.Show("Please upload a file first!");
                return;
            }

            int shift = (int)nudShift.Value;
            byte[] decrypted = ByteShiftCipher(loadedBytes, -shift);
            SaveBytesToFile(decrypted, "_decrypted");
        }

        private byte[] ByteShiftCipher(byte[] data, int shift)
        {
            shift = (shift % 256 + 256) % 256;
            byte[] output = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
                output[i] = (byte)((data[i] + shift) % 256);
            return output;
        }


        //private void SaveProcessedFile(string content, string suffix)
        //{
        //    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
        //    {
        //        string defaultFileName = Path.GetFileNameWithoutExtension(currentFilePath) +
        //            suffix +
        //            Path.GetExtension(currentFilePath);
        //        saveFileDialog.FileName = defaultFileName;
        //        saveFileDialog.Filter = "All files (*.*)|*.*"; // Allow saving any file type

        //        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        //        {
        //            File.WriteAllBytes(saveFileDialog.FileName, content);
        //            lblStatus.Text = $"File saved: {Path.GetFileName(saveFileDialog.FileName)}";
        //        }
        //    }
        //}

        private void SaveBytesToFile(byte[] data, string suffix)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                string name = Path.GetFileNameWithoutExtension(currentFilePath)
                            + suffix
                            + Path.GetExtension(currentFilePath);
                dlg.FileName = name;
                dlg.Filter = "All files (*.*)|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(dlg.FileName, data);
                    lblStatus.Text = $"File saved: {Path.GetFileName(dlg.FileName)}";
                }
            }
        }
    }
}
