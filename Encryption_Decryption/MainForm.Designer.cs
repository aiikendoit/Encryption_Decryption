namespace Encryption_Decryption
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnUpload = new Button();
            lblStatus = new Label();
            btnEncrypt = new Button();
            nudShift = new NumericUpDown();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            btnDecrypt = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudShift).BeginInit();
            SuspendLayout();
            // 
            // btnUpload
            // 
            btnUpload.Font = new Font("Segoe UI", 12F);
            btnUpload.Location = new Point(135, 32);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(100, 50);
            btnUpload.TabIndex = 0;
            btnUpload.Text = "Upload";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(12, 90);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 21);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Font = new Font("Segoe UI", 12F);
            btnEncrypt.Location = new Point(282, 32);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(100, 50);
            btnEncrypt.TabIndex = 2;
            btnEncrypt.Text = "Encypt";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // nudShift
            // 
            nudShift.Font = new Font("Segoe UI", 12F);
            nudShift.Location = new Point(12, 45);
            nudShift.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            nudShift.Name = "nudShift";
            nudShift.Size = new Size(93, 29);
            nudShift.TabIndex = 3;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            // 
            // btnDecrypt
            // 
            btnDecrypt.Font = new Font("Segoe UI", 12F);
            btnDecrypt.Location = new Point(388, 32);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(100, 50);
            btnDecrypt.TabIndex = 4;
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(93, 21);
            label1.TabIndex = 5;
            label1.Text = "Level: (0,25)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 120);
            label2.Name = "label2";
            label2.Size = new Size(132, 13);
            label2.TabIndex = 6;
            label2.Text = "Developed by aiikendoit";
            // 
            // MainForm
            // 
            ClientSize = new Size(498, 144);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDecrypt);
            Controls.Add(nudShift);
            Controls.Add(btnEncrypt);
            Controls.Add(lblStatus);
            Controls.Add(btnUpload);
            MaximizeBox = false;
            MaximumSize = new Size(514, 183);
            MinimizeBox = false;
            MinimumSize = new Size(514, 183);
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Encrypt Me";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudShift).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpload;
        private Label lblStatus;
        private Button btnEncrypt;
        private NumericUpDown nudShift;

        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private Button btnDecrypt;
        private Label label1;
        private Label label2;
    }
}
