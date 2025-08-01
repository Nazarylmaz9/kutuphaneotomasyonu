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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            UyeEklemeForm uyeekle = new UyeEklemeForm();
            uyeekle.ShowDialog();
        }

        private void btnUyeListeleme_Click(object sender, EventArgs e)
        {
            UyeListelemeForm uyeliste = new UyeListelemeForm();
            uyeliste.ShowDialog();
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            KitapEkleForm kitapEkle = new KitapEkleForm();
            kitapEkle.ShowDialog();
        }

        private void btnKitapListeleme_Click(object sender, EventArgs e)
        {
            KitapListelemeForm kitaplistele = new KitapListelemeForm();
            kitaplistele.ShowDialog();
        }

        private void btnOduncVerme_Click(object sender, EventArgs e)
        {
            OduncKitapVermeForm oduncKitapVer = new OduncKitapVermeForm();
            oduncKitapVer.ShowDialog();
        }

        private void btnOduncListeleme_Click(object sender, EventArgs e)
        {
            OduncKitapListeleme listele = new OduncKitapListeleme();
            listele.ShowDialog();
        }

        private void btnOduncIade_Click(object sender, EventArgs e)
        {
            OduncKitapIadeForm iade = new OduncKitapIadeForm();
            iade.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
    
}
