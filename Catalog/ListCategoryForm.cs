using Catalog.Models;
using Catalog.Services;
using Catalog.ViewModels;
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
    public partial class ListCategoryForm : Form
    {
        public BaseService bs { get; set; }
        private int selectedRowIndex = -1;
        public ListCategoryForm()
        {
            bs = BaseService.Instance;
            InitializeComponent();
        }
        private void LoadCategory() {

            
            var listCatagory = bs.GetAllEntities<Category>("Products");
            var newList = listCatagory.Select(x => new CategoryMinimalModel
            {
                Id = x.Id,
                Name = x.Name,
                ProductCount = x.Products.Count
            }).ToList();
            //dgvCategoryList.DataSource = listCatagory;
            dgvCategoryList.DataSource = newList;
        }
        private void ListCategoryForm_Load(object sender, EventArgs e)
        {
            LoadCategory();
        }

        private void dgvCategoryList_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var selectedRow = dgvCategoryList.Rows[e.RowIndex];
            var selectedId = selectedRow.Cells[0].Value;
            var selectedIntId = Convert.ToInt32(selectedId);
            var category = bs.GetEntity<Category>(selectedIntId);
            selectedRowIndex = category.Id;
            txtName.Text = category.Name;
            txtOrder.Text = category.Order.ToString();
            if (category.IsActive.HasValue && category.IsActive == 1)
            {
                chkActive.Checked = true;
            }
            else
            {
                chkActive.Checked = false;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var category = bs.GetEntity<Category>(selectedRowIndex);
            category.Name = txtName.Text;
            category.Order = Convert.ToInt32(txtOrder.Text);
            category.IsActive = chkActive.Checked ? 1 : 0;
            bs.UpdateEntity(category);
            LoadCategory();
        }
    }
}
