namespace Catalog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            var frm = new AddCategoryForm();
            frm.Show();

        }

        private void btnAddCatagory_Click(object sender, EventArgs e)
        {
            var frm = new ListCategoryForm();
            frm.Show();

        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var frm = new AddProductForm();
            frm.Show();
        }

        private void btnListProduct_Click(object sender, EventArgs e)
        {
            var frm= new ListProductForm();
            frm.Show();
        }
    }
}
