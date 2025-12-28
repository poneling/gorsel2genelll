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
    public partial class InfoType : Form
    {
        public InfoType()
        {
            InitializeComponent();
        }

        private void InfoType_Load(object sender, EventArgs e)
        {
            FihristCore.Models.InfoType ift = new FihristCore.Models.InfoType();
            FihristContext db = new FihristContext();
            db.InfoTypes.Add(ift);
        }
    }
}
