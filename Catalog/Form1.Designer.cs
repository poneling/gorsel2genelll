namespace Catalog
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
            btnAddCategory = new Button();
            btnAddCatagory = new Button();
            btnAddProduct = new Button();
            btnListProduct = new Button();
            SuspendLayout();
            // 
            // btnAddCategory
            // 
            btnAddCategory.Location = new Point(63, 12);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(138, 74);
            btnAddCategory.TabIndex = 0;
            btnAddCategory.Text = "Katagori Ekle";
            btnAddCategory.UseVisualStyleBackColor = true;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnAddCatagory
            // 
            btnAddCatagory.Location = new Point(63, 114);
            btnAddCatagory.Name = "btnAddCatagory";
            btnAddCatagory.Size = new Size(138, 65);
            btnAddCatagory.TabIndex = 0;
            btnAddCatagory.Text = "Katagori Listele";
            btnAddCatagory.UseVisualStyleBackColor = true;
            btnAddCatagory.Click += btnAddCatagory_Click;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(353, 12);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(118, 74);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "Ürün Ekle";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnListProduct
            // 
            btnListProduct.Location = new Point(353, 105);
            btnListProduct.Name = "btnListProduct";
            btnListProduct.Size = new Size(118, 74);
            btnListProduct.TabIndex = 1;
            btnListProduct.Text = "Ürün Listele";
            btnListProduct.UseVisualStyleBackColor = true;
            btnListProduct.Click += btnListProduct_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnListProduct);
            Controls.Add(btnAddProduct);
            Controls.Add(btnAddCatagory);
            Controls.Add(btnAddCategory);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddCategory;
        private Button btnAddCatagory;
        private Button btnAddProduct;
        private Button btnListProduct;
    }
}
