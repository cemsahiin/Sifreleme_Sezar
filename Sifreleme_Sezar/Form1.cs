using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sifreleme_Sezar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string veri = "";
            veri = txtMetin.Text;
            //veriden gelen değerleri char dizisine ata
            char[] karakterler = veri.ToCharArray();
            foreach (char eleman in karakterler)
            {
                //char değerler ascıı kodları olarak tutulur o yüzden bu değere 3 ekleriz ve ona karşılık gelen ascıı koduna göre şifreler
                txtSifreliMetin.Text += Convert.ToChar(eleman +3).ToString();
                txtMetin.Text = "";
            }
        }

        private void btnSifreCoz_Click(object sender, EventArgs e)
        {
            string sifre = "";
            sifre = txtSifreliMetin.Text;
            char[] karakterler2 = sifre.ToCharArray();
            foreach (char eleman2 in karakterler2)
            {
                txtMetin.Text += Convert.ToChar(eleman2 - 3).ToString();
                txtSifreliMetin.Text = "";
            }
        }
    }
}
