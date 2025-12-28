using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OlayTutucu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            button1.Click += RasgeleSayi;
            button2.Click += RasgeleSayi;
        }


        public void RasgeleSayi(object control, EventArgs e)
        {
            Button btn = control as Button;

            //if (control == button1) {

            Random r = new Random();
            int sayi = r.Next(1, 100);
            btn.Text = sayi.ToString();
        }


    }
}
