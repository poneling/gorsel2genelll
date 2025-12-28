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
    public partial class ListPerson : Form
    {
        public ListPerson()
        {
            InitializeComponent();
        }

        private void ListPerson_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }
        void VerileriYukle()
        {
            FihristContext db = new FihristContext();
            var tumKisiler = db.People.ToList();
            dgvPerson.DataSource = tumKisiler;
        }

        private void dgvPerson_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUpdateScreen_Click(object sender, EventArgs e)
        {
            var selectedPersonRow = dgvPerson.SelectedRows[0];
            var selectedId = selectedPersonRow.Cells[1].Value;
           // MessageBox.Show(selectedId.ToString());
            FihristContext db = new FihristContext();
            Person p = db.People.FirstOrDefault(x => x.Id == Convert.ToInt32(selectedId));
            UpdatePerson up = new UpdatePerson(p);
            up.Show();
        }
    }
}
