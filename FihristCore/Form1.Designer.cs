namespace FihristCore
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
            txtBilgi = new TextBox();
            btnAddPerson = new Button();
            btnListPerson = new Button();
            button1 = new Button();
            btnListInfoType = new Button();
            btnAddInfo = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // txtBilgi
            // 
            txtBilgi.Location = new Point(82, 36);
            txtBilgi.Name = "txtBilgi";
            txtBilgi.Size = new Size(100, 23);
            txtBilgi.TabIndex = 0;
            // 
            // btnAddPerson
            // 
            btnAddPerson.Location = new Point(252, 36);
            btnAddPerson.Name = "btnAddPerson";
            btnAddPerson.Size = new Size(75, 23);
            btnAddPerson.TabIndex = 1;
            btnAddPerson.Text = "Kişi Ekle";
            btnAddPerson.UseVisualStyleBackColor = true;
            btnAddPerson.Click += btnAddPerson_Click;
            // 
            // btnListPerson
            // 
            btnListPerson.Location = new Point(240, 76);
            btnListPerson.Name = "btnListPerson";
            btnListPerson.Size = new Size(87, 23);
            btnListPerson.TabIndex = 2;
            btnListPerson.Text = "Kişileri Listele";
            btnListPerson.UseVisualStyleBackColor = true;
            btnListPerson.Click += button1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(82, 76);
            button1.Name = "button1";
            button1.Size = new Size(100, 23);
            button1.TabIndex = 3;
            button1.Text = "Bilgi Tipi Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // btnListInfoType
            // 
            btnListInfoType.Location = new Point(144, 133);
            btnListInfoType.Name = "btnListInfoType";
            btnListInfoType.Size = new Size(133, 23);
            btnListInfoType.TabIndex = 4;
            btnListInfoType.Text = "Bilgi Tiplerini Listele";
            btnListInfoType.UseVisualStyleBackColor = true;
            btnListInfoType.Click += btnListInfoType_Click;
            // 
            // btnAddInfo
            // 
            btnAddInfo.Location = new Point(364, 133);
            btnAddInfo.Name = "btnAddInfo";
            btnAddInfo.Size = new Size(75, 23);
            btnAddInfo.TabIndex = 5;
            btnAddInfo.Text = "Bilgi Ekle";
            btnAddInfo.UseVisualStyleBackColor = true;
            btnAddInfo.Click += btnAddInfo_Click;
            // 
            // button2
            // 
            button2.Location = new Point(89, 195);
            button2.Name = "button2";
            button2.Size = new Size(165, 23);
            button2.TabIndex = 6;
            button2.Text = "bilgileri görüntüle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(btnAddInfo);
            Controls.Add(btnListInfoType);
            Controls.Add(button1);
            Controls.Add(btnListPerson);
            Controls.Add(btnAddPerson);
            Controls.Add(txtBilgi);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBilgi;
        private Button btnAddPerson;
        private Button btnListPerson;
        private Button button1;
        private Button btnListInfoType;
        private Button btnAddInfo;
        private Button button2;
    }
}
