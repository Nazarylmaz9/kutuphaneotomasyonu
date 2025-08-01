using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace veritabanıproje
{
    public partial class OduncKitapListeleme : Form
    {
        public OduncKitapListeleme()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True");
        DataSet daset = new DataSet();
        private void OduncKitapListelemecs_Load(object sender, EventArgs e)
        {
            OduncKitapListele();
            comboBox1.SelectedIndex = 0;
        }
        private void OduncKitapListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar", baglanti);
            adtr.Fill(daset, "OduncKitaplar");
            dataGridView1.DataSource = daset.Tables["OduncKitaplar"];
            baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            daset.Tables["OduncKitaplar"].Clear();
            if (comboBox1.SelectedIndex == 0)
            {
                OduncKitapListele();
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                baglanti.Open();
                SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar where '" + DateTime.Now.ToShortDateString() + "'> iadetarihi", baglanti);
                adtr.Fill(daset, "OduncKitaplar");
                dataGridView1.DataSource = daset.Tables["OduncKitaplar"];
                baglanti.Close();
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                baglanti.Open();
                SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar where '" + DateTime.Now.ToShortDateString() + "'<=iadetarihi", baglanti);
                adtr.Fill(daset, "OduncKitaplar");
                dataGridView1.DataSource = daset.Tables["OduncKitaplar"];
                baglanti.Close();
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
