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
    public partial class AddInfo : Form
    {
        public AddInfo()
        {
            InitializeComponent();

        }
        public void VerileriYukle()
        {
            FihristContext db = new FihristContext();
            var kisiListesi = db.People.ToList();
            var kisiListesi2= kisiListesi.Select(x => new
            {
                Id=x.Id,
                FullName=$"{x.Name} {x.Lastname}"
                
            }).ToList();
            cbPerson.DataSource = kisiListesi;
            cbPerson.DisplayMember = "FullName";
            cbPerson.ValueMember = "Id";

            var bilgiTipiListesi = db.InfoTypes.ToList();
            cbInfoType.DataSource = bilgiTipiListesi;
            cbInfoType.DisplayMember = "Name";
            cbInfoType.ValueMember = "Id";




        }

        private void AddInfo_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            Info i = new Info();
            i.Value=txtValue.Text;
            i.PersonId=Convert.ToInt32(cbPerson.SelectedValue);
            i.InfoTypeId=Convert.ToInt32(cbInfoType.SelectedValue);
            FihristContext db=new FihristContext(); 
            db.Infos.Add(i);
            db.SaveChanges();

            
        }
    }
}
