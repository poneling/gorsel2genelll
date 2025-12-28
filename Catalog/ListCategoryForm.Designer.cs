namespace Catalog
{
    partial class ListCategoryForm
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
            dgvCategoryList = new DataGridView();
            txtName = new TextBox();
            txtOrder = new TextBox();
            chkActive = new CheckBox();
            btnUpdate = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategoryList).BeginInit();
            SuspendLayout();
            // 
            // dgvCategoryList
            // 
            dgvCategoryList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategoryList.Location = new Point(35, 58);
            dgvCategoryList.Name = "dgvCategoryList";
            dgvCategoryList.Size = new Size(719, 294);
            dgvCategoryList.TabIndex = 0;
            dgvCategoryList.RowHeaderMouseClick += dgvCategoryList_RowHeaderMouseClick;
            // 
            // txtName
            // 
            txtName.Location = new Point(62, 374);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 1;
            // 
            // txtOrder
            // 
            txtOrder.Location = new Point(168, 374);
            txtOrder.Name = "txtOrder";
            txtOrder.Size = new Size(100, 23);
            txtOrder.TabIndex = 1;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Location = new Point(274, 374);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(73, 19);
            chkActive.TabIndex = 2;
            chkActive.Text = "Aktif mi?";
            chkActive.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(363, 374);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 356);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(168, 356);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 4;
            label2.Text = "Order";
            // 
            // ListCategoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUpdate);
            Controls.Add(chkActive);
            Controls.Add(txtOrder);
            Controls.Add(txtName);
            Controls.Add(dgvCategoryList);
            Name = "ListCategoryForm";
            Text = "ListCategoryForm";
            Load += ListCategoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategoryList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategoryList;
        private TextBox txtName;
        private TextBox txtOrder;
        private CheckBox chkActive;
        private Button btnUpdate;
        private Label label1;
        private Label label2;
    }
}