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
    public partial class UpdatePerson : Form
    {
        private Person _p { get; set; }
        public UpdatePerson()
        {
            InitializeComponent();
        }
        public UpdatePerson(Person p)
        {
            InitializeComponent();
            _p = p;
            txtName.Text = p.Name;
            txtLastname.Text = p.Lastname;
            txtGender.Text = p.Gender;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            FihristContext db = new FihristContext();
            Person newPerson = db.People.FirstOrDefault (x=>x.Id==_p.Id);
            newPerson.Name = txtName.Text;
            newPerson.Lastname = txtLastname.Text;
            newPerson.Gender = txtGender.Text;

            db.SaveChanges();
        }
    }
}
