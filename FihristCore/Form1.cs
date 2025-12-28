using FihristCore.Models;

namespace FihristCore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FihristContext db = new FihristContext();
            var kisiler = db.People.ToList();
            txtBilgi.Text = kisiler[0].Name;


        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddPerson ap = new AddPerson();
            ap.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListPerson lp = new ListPerson();
            lp.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            BilgiTipiEkleme bte = new BilgiTipiEkleme();
            bte.Show();
        }

        private void btnListInfoType_Click(object sender, EventArgs e)
        {
            ListInfoType lit = new ListInfoType();
            lit.Show();
        }

        private void btnAddInfo_Click(object sender, EventArgs e)
        {
            AddInfo ai = new AddInfo();
            ai.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ListInfo li = new ListInfo();
            li.Show();
        }
    }
}
