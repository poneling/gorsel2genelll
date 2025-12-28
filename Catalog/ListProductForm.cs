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
    public partial class ListProductForm : Form
    {
        public ListProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        void LoadProducts(string aranan = null)
        {
            var db = new CatalogContext();
            var allProducts = db.Products.ToList();
            if (aranan != null) {
                aranan = aranan.Trim().ToLower();
                allProducts = allProducts.Where(x => x.Name.ToLower().Contains(aranan)
                                                || x.Price.ToString().Contains(aranan)
                                                || x.Description.ToLower().Contains(aranan)
                ).ToList();
                                                
            }
            dgvProducts.DataSource = allProducts;
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var searchText= txtSearch.Text.Trim().ToLower();
            LoadProducts(searchText);
        }
    }
}
