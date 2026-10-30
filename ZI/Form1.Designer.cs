namespace ZI
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            btnEncrypt = new Button();
            cbChoiceMethod = new ComboBox();
            rtbResult = new RichTextBox();
            tbKey = new TextBox();
            rtbOpenText = new RichTextBox();
            lblOpenText = new Label();
            lblKey = new Label();
            lblResult = new Label();
            btnDecrypt = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btnEncrypt, 0, 7);
            tableLayoutPanel1.Controls.Add(cbChoiceMethod, 0, 0);
            tableLayoutPanel1.Controls.Add(rtbResult, 0, 6);
            tableLayoutPanel1.Controls.Add(tbKey, 0, 4);
            tableLayoutPanel1.Controls.Add(rtbOpenText, 0, 2);
            tableLayoutPanel1.Controls.Add(lblOpenText, 0, 1);
            tableLayoutPanel1.Controls.Add(lblKey, 0, 3);
            tableLayoutPanel1.Controls.Add(lblResult, 0, 5);
            tableLayoutPanel1.Controls.Add(btnDecrypt, 1, 7);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tableLayoutPanel1.Size = new Size(1069, 747);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Anchor = AnchorStyles.Right;
            btnEncrypt.ForeColor = SystemColors.ActiveCaptionText;
            btnEncrypt.Location = new Point(260, 676);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(271, 43);
            btnEncrypt.TabIndex = 7;
            btnEncrypt.Text = "Зашифровать";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // cbChoiceMethod
            // 
            cbChoiceMethod.BackColor = SystemColors.MenuBar;
            tableLayoutPanel1.SetColumnSpan(cbChoiceMethod, 2);
            cbChoiceMethod.Dock = DockStyle.Fill;
            cbChoiceMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChoiceMethod.FormattingEnabled = true;
            cbChoiceMethod.Location = new Point(3, 3);
            cbChoiceMethod.Name = "cbChoiceMethod";
            cbChoiceMethod.Size = new Size(1063, 33);
            cbChoiceMethod.TabIndex = 0;
            cbChoiceMethod.SelectedIndexChanged += cbChoiceMethod_SelectedIndexChanged;
            // 
            // rtbResult
            // 
            tableLayoutPanel1.SetColumnSpan(rtbResult, 2);
            rtbResult.Dock = DockStyle.Fill;
            rtbResult.Location = new Point(3, 466);
            rtbResult.Name = "rtbResult";
            rtbResult.ReadOnly = true;
            rtbResult.Size = new Size(1063, 180);
            rtbResult.TabIndex = 3;
            rtbResult.Text = "";
            // 
            // tbKey
            // 
            tableLayoutPanel1.SetColumnSpan(tbKey, 2);
            tbKey.Dock = DockStyle.Fill;
            tbKey.Location = new Point(3, 327);
            tbKey.Name = "tbKey";
            tbKey.Size = new Size(1063, 31);
            tbKey.TabIndex = 2;
            // 
            // rtbOpenText
            // 
            tableLayoutPanel1.SetColumnSpan(rtbOpenText, 2);
            rtbOpenText.Dock = DockStyle.Fill;
            rtbOpenText.Location = new Point(3, 95);
            rtbOpenText.Name = "rtbOpenText";
            rtbOpenText.Size = new Size(1063, 180);
            rtbOpenText.TabIndex = 1;
            rtbOpenText.Text = "";
            // 
            // lblOpenText
            // 
            lblOpenText.Anchor = AnchorStyles.Bottom;
            lblOpenText.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblOpenText, 2);
            lblOpenText.ForeColor = SystemColors.Window;
            lblOpenText.Location = new Point(467, 67);
            lblOpenText.Name = "lblOpenText";
            lblOpenText.Size = new Size(135, 25);
            lblOpenText.TabIndex = 4;
            lblOpenText.Text = "Исходный тест:";
            // 
            // lblKey
            // 
            lblKey.Anchor = AnchorStyles.Bottom;
            lblKey.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblKey, 2);
            lblKey.ForeColor = SystemColors.Window;
            lblKey.Location = new Point(504, 299);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(60, 25);
            lblKey.TabIndex = 5;
            lblKey.Text = "Ключ:";
            // 
            // lblResult
            // 
            lblResult.Anchor = AnchorStyles.Bottom;
            lblResult.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblResult, 2);
            lblResult.ForeColor = SystemColors.Window;
            lblResult.Location = new Point(488, 438);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(93, 25);
            lblResult.TabIndex = 6;
            lblResult.Text = "Результат:";
            // 
            // btnDecrypt
            // 
            btnDecrypt.Anchor = AnchorStyles.Left;
            btnDecrypt.Location = new Point(537, 676);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(271, 43);
            btnDecrypt.TabIndex = 8;
            btnDecrypt.Text = "Расшифровать";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(1069, 747);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "ZI";
            Load += Method_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox cbChoiceMethod;
        private RichTextBox rtbOpenText;
        private TextBox tbKey;
        private RichTextBox rtbResult;
        private Label lblOpenText;
        private Label lblKey;
        private Label lblResult;
        private Button btnDecrypt;
        private Button btnEncrypt;
    }
}
