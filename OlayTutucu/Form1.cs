using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OlayTutucu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += DugmeBasildi;
            button2.Click += DugmeBasildi;
            button2.Click += Basildi2;
            button2.Click +=DugmeBasildi;
            label1.Click += Basildi2;
            checkBox1.Click += Basildi2;
            //button1.Click += DugmeBasildi;
            button2.Click -= DugmeBasildi;

        }
        public void DugmeBasildi(object control, EventArgs e)
        {
            MessageBox.Show("Düğmeye basıldı olay tutucusu çalıştı");
            //if (control==button2) {
            //    MessageBox.Show("Merhaba");
            //}
        }
        public void Basildi2(object control, EventArgs e)
        {
            MessageBox.Show("Merhaba");
        }

    }
}
