using FihristCore.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FihristCore
{
    public partial class ListInfoType : Form
    {
        public ListInfoType()
        {
            InitializeComponent();
        }

        private void ListInfoType_Load(object sender, EventArgs e)
        {
            FihristContext db = new FihristContext();
            var list = db.InfoTypes.ToList();
            dgvListInfoType.DataSource = list;
        }
    }
}
