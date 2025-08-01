using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace veritabanıproje
{
    public partial class anaekran : Form
    {
        public anaekran()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Ana formu aç
            GirisYap giris = new GirisYap(); // Ana formunuzun adı neyse onunla değiştirin.
            giris.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UyeGiris giriss = new UyeGiris(); // Ana formunuzun adı neyse onunla değiştirin.
            giriss.Show();
            this.Hide();
        }
    }
}
