namespace convert_md_to_
{
    partial class frm_main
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
            btn_go = new Button();
            dropPanel = new Panel();
            lbl_ionfoDrop = new Label();
            lbl_email = new Label();
            dropPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btn_go
            // 
            btn_go.Location = new Point(77, 328);
            btn_go.Name = "btn_go";
            btn_go.Size = new Size(224, 46);
            btn_go.TabIndex = 0;
            btn_go.Text = "convert";
            btn_go.UseVisualStyleBackColor = true;
            btn_go.Click += btn_go_Click;
            // 
            // dropPanel
            // 
            dropPanel.AllowDrop = true;
            dropPanel.BackColor = SystemColors.MenuHighlight;
            dropPanel.BorderStyle = BorderStyle.FixedSingle;
            dropPanel.Controls.Add(lbl_ionfoDrop);
            dropPanel.ForeColor = SystemColors.ActiveCaption;
            dropPanel.Location = new Point(12, 12);
            dropPanel.Name = "dropPanel";
            dropPanel.Size = new Size(354, 260);
            dropPanel.TabIndex = 1;
            // 
            // lbl_ionfoDrop
            // 
            lbl_ionfoDrop.AutoSize = true;
            lbl_ionfoDrop.ForeColor = SystemColors.ButtonFace;
            lbl_ionfoDrop.Location = new Point(128, 104);
            lbl_ionfoDrop.Name = "lbl_ionfoDrop";
            lbl_ionfoDrop.Size = new Size(122, 32);
            lbl_ionfoDrop.TabIndex = 3;
            lbl_ionfoDrop.Text = "Drop here";
            lbl_ionfoDrop.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.Location = new Point(169, 417);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(197, 32);
            lbl_email.TabIndex = 2;
            lbl_email.Text = "marcoqf@mail.ru";
            // 
            // frm_main
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 458);
            Controls.Add(btn_go);
            Controls.Add(lbl_email);
            Controls.Add(dropPanel);
            Name = "frm_main";
            Text = "md to docx";
            Load += Form1_Load;
            dropPanel.ResumeLayout(false);
            dropPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_go;
        private Panel dropPanel;
        private Label lbl_ionfoDrop;
        private Label lbl_email;
    }
}
