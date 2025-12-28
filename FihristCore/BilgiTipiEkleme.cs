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
using System.Xml.Linq;

namespace FihristCore
{
    public partial class BilgiTipiEkleme : Form
    {
        public BilgiTipiEkleme()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Models.InfoType bilgitipi = new Models.InfoType();
            bilgitipi.Name=textBox1.Text;
            FihristContext db = new FihristContext();
            db.InfoTypes.Add(bilgitipi);
            db.SaveChanges();
        }
    }
}
