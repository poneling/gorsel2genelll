namespace FihristCore
{
    partial class ListPerson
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
            dgvPerson = new DataGridView();
            btnUpdateScreen = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPerson).BeginInit();
            SuspendLayout();
            // 
            // dgvPerson
            // 
            dgvPerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerson.Location = new Point(12, 12);
            dgvPerson.Name = "dgvPerson";
            dgvPerson.Size = new Size(1063, 361);
            dgvPerson.TabIndex = 0;
            dgvPerson.CellContentClick += dgvPerson_CellContentClick;
            // 
            // btnUpdateScreen
            // 
            btnUpdateScreen.Location = new Point(12, 379);
            btnUpdateScreen.Name = "btnUpdateScreen";
            btnUpdateScreen.Size = new Size(97, 42);
            btnUpdateScreen.TabIndex = 1;
            btnUpdateScreen.Text = "Güncelle";
            btnUpdateScreen.UseVisualStyleBackColor = true;
            btnUpdateScreen.Click += btnUpdateScreen_Click;
            // 
            // ListPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1087, 630);
            Controls.Add(btnUpdateScreen);
            Controls.Add(dgvPerson);
            Name = "ListPerson";
            Text = "ListPerson";
            Load += ListPerson_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPerson).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPerson;
        private Button btnUpdateScreen;
    }
}