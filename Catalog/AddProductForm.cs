using Catalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Catalog
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            var db = new CatalogContext();
            var categories = db.Categories.ToList();

            cbCategory.DataSource = categories;
            cbCategory.DisplayMember = "Name";
            cbCategory.ValueMember = "Id";

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var db = new CatalogContext();
            var newProduct = new Product();
            newProduct.Name = txtName.Text;
            newProduct.Description = txtDesc.Text;
            newProduct.Price = Convert.ToDecimal(txtPrice.Text);
            newProduct.Count = txtCount.Text.Trim().Length>0?Convert.ToInt32(txtCount.Text):0;
            newProduct.Tax= Convert.ToDecimal(txtTax.Text);
            newProduct.CategoryId=Convert.ToInt32(cbCategory.SelectedValue);

            db.Products.Add(newProduct);
            db.SaveChanges();
            MessageBox.Show("Ürün eklendi");


        }
    }
}
