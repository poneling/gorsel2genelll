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
    public partial class AddCategoryForm : Form
    {
        public AddCategoryForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var newCategory = new Category();
            newCategory.Name = txtName.Text;
            newCategory.Order=Convert.ToInt32(txtOrder.Text);
            newCategory.IsActive = chkActive.Checked ? 1 : 0;
            CatalogContext db = new CatalogContext();
            db.Categories.Add(newCategory);
            db.SaveChanges();

        }
    }
}
