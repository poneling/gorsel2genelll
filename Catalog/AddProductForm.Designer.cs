namespace Catalog
{
    partial class AddProductForm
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
            btnAdd = new Button();
            label1 = new Label();
            txtName = new TextBox();
            txtDesc = new TextBox();
            txtCount = new TextBox();
            txtPrice = new TextBox();
            txtTax = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cbCategory = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(135, 271);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 202);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 2;
            label1.Text = "Category";
            // 
            // txtName
            // 
            txtName.Location = new Point(121, 54);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 23);
            txtName.TabIndex = 0;
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(121, 83);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(121, 23);
            txtDesc.TabIndex = 0;
            // 
            // txtCount
            // 
            txtCount.Location = new Point(121, 112);
            txtCount.Name = "txtCount";
            txtCount.Size = new Size(121, 23);
            txtCount.TabIndex = 0;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(121, 141);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(121, 23);
            txtPrice.TabIndex = 0;
            // 
            // txtTax
            // 
            txtTax.Location = new Point(121, 170);
            txtTax.Name = "txtTax";
            txtTax.Size = new Size(121, 23);
            txtTax.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 57);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 2;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 91);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "Description";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 117);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 2;
            label4.Text = "Count";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 141);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 2;
            label5.Text = "Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 173);
            label6.Name = "label6";
            label6.Size = new Size(24, 15);
            label6.TabIndex = 2;
            label6.Text = "Tax";
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(121, 199);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(121, 23);
            cbCategory.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(273, 62);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 2;
            label7.Text = "txtName";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(273, 91);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 2;
            label8.Text = "txtDesc";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(273, 120);
            label9.Name = "label9";
            label9.Size = new Size(54, 15);
            label9.TabIndex = 2;
            label9.Text = "txtCount";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(273, 149);
            label10.Name = "label10";
            label10.Size = new Size(47, 15);
            label10.TabIndex = 2;
            label10.Text = "txtPrice";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(273, 173);
            label11.Name = "label11";
            label11.Size = new Size(38, 15);
            label11.TabIndex = 2;
            label11.Text = "txtTax";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(273, 202);
            label12.Name = "label12";
            label12.Size = new Size(68, 15);
            label12.TabIndex = 2;
            label12.Text = "cbCategory";
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(437, 307);
            Controls.Add(cbCategory);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(txtTax);
            Controls.Add(txtPrice);
            Controls.Add(txtCount);
            Controls.Add(txtDesc);
            Controls.Add(txtName);
            Name = "AddProductForm";
            Text = "AddProductForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAdd;
        private Label label1;
        private TextBox txtName;
        private TextBox txtDesc;
        private TextBox txtCount;
        private TextBox txtPrice;
        private TextBox txtTax;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cbCategory;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
    }
}