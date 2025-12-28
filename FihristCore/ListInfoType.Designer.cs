namespace FihristCore
{
    partial class ListInfoType
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvListInfoType = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvListInfoType).BeginInit();
            SuspendLayout();
            // 
            // dgvListInfoType
            // 
            dgvListInfoType.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListInfoType.Location = new Point(31, 29);
            dgvListInfoType.Name = "dgvListInfoType";
            dgvListInfoType.Size = new Size(423, 263);
            dgvListInfoType.TabIndex = 0;
            // 
            // ListInfoType
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 372);
            Controls.Add(dgvListInfoType);
            Name = "ListInfoType";
            Text = "ListInfoType";
            Load += ListInfoType_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListInfoType).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvListInfoType;
    }
}