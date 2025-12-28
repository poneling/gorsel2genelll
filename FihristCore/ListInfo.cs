using FihristCore.ekstraModels;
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
    public partial class ListInfo : Form
    {

        public ListInfo()
        {
            InitializeComponent();

        }
        public void VerileriYukle()
        {
            FihristContext db = new FihristContext();
            var listBilgi=db.Infos.ToList();
            var kisiler=db.People.ToList();
            var bilgiTipleri=db.InfoTypes.ToList();
            var yeniBilgiListesi = listBilgi.Select(
                                x => new BilgiViewModel(x,kisiler,bilgiTipleri)
                                                    ).ToList();
            dgvInfoList.DataSource = yeniBilgiListesi;

            
        }
        public void FormYuklendi(object sender,EventArgs e )
        {
            VerileriYukle();
        }
    }
}
