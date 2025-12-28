namespace FihristCore
{
    partial class ListInfo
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
            dgvInfoList = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvInfoList).BeginInit();
            SuspendLayout();
            // 
            // dgvInfoList
            // 
            dgvInfoList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInfoList.Location = new Point(60, 73);
            dgvInfoList.Name = "dgvInfoList";
            dgvInfoList.Size = new Size(524, 250);
            dgvInfoList.TabIndex = 0;
            // 
            // ListInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvInfoList);
            Name = "ListInfo";
            Text = "ListInfo";
            Load += FormYuklendi;
            ((System.ComponentModel.ISupportInitialize)dgvInfoList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvInfoList;
    }
}