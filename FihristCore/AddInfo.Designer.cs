namespace FihristCore
{
    partial class AddInfo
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtValue = new TextBox();
            cbPerson = new ComboBox();
            cbInfoType = new ComboBox();
            btnClear = new Button();
            btnAddPerson = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 63);
            label1.Name = "label1";
            label1.Size = new Size(25, 15);
            label1.TabIndex = 0;
            label1.Text = "Kişi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 105);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 0;
            label2.Text = "Bilgi Tipi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 157);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 0;
            label3.Text = "Değer";
            // 
            // txtValue
            // 
            txtValue.Location = new Point(164, 154);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(233, 23);
            txtValue.TabIndex = 1;
            // 
            // cbPerson
            // 
            cbPerson.FormattingEnabled = true;
            cbPerson.Location = new Point(164, 60);
            cbPerson.Name = "cbPerson";
            cbPerson.Size = new Size(233, 23);
            cbPerson.TabIndex = 2;
            // 
            // cbInfoType
            // 
            cbInfoType.FormattingEnabled = true;
            cbInfoType.Location = new Point(164, 105);
            cbInfoType.Name = "cbInfoType";
            cbInfoType.Size = new Size(233, 23);
            cbInfoType.TabIndex = 3;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(307, 217);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 4;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnAddPerson
            // 
            btnAddPerson.Location = new Point(173, 217);
            btnAddPerson.Name = "btnAddPerson";
            btnAddPerson.Size = new Size(75, 23);
            btnAddPerson.TabIndex = 4;
            btnAddPerson.Text = "Ekle";
            btnAddPerson.UseVisualStyleBackColor = true;
            btnAddPerson.Click += btnAddPerson_Click;
            // 
            // AddInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 316);
            Controls.Add(btnAddPerson);
            Controls.Add(btnClear);
            Controls.Add(cbInfoType);
            Controls.Add(cbPerson);
            Controls.Add(txtValue);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddInfo";
            Text = "AddInfo";
            Load += AddInfo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtValue;
        private ComboBox cbPerson;
        private ComboBox cbInfoType;
        private Button btnClear;
        private Button btnAddPerson;
    }
}