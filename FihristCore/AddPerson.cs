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
    public partial class AddPerson : Form
    {
        public AddPerson()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Person p = new Person();
            p.Name = txtName.Text;
            p.Gender = txtGender.Text;
            p.Lastname = txtLastName.Text;
            FihristContext db = new FihristContext();
            db.People.Add(p);
            db.SaveChanges();
            VerileriTemizle();
        }
        public void VerileriTemizle()
        {
            txtName.Text = "";
            txtGender.Text = "";
            txtLastName.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            VerileriTemizle();
        }
    }
}
