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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

    

        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Form2 lc= new Form2(); 
        }
    }
}
