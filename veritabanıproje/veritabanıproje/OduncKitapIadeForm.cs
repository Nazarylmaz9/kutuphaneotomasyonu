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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace veritabanıproje
{
    public partial class OduncKitapIadeForm : Form
    {
        public OduncKitapIadeForm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True");
        DataSet daset = new DataSet();
        private void OduncKitapListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar", baglanti);
            adtr.Fill(daset, "OduncKitaplar");
            dataGridView1.DataSource = daset.Tables["OduncKitaplar"];
            baglanti.Close();
        }

        private void OduncKitapIadeForm_Load(object sender, EventArgs e)
        {
            OduncKitapListele();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTCileAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["OduncKitaplar"].Clear();

            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar where tc like '%" + txtTCileAra.Text + "%'", baglanti);
            adtr.Fill(daset, "OduncKitaplar");
            baglanti.Close();
            if (txtTCileAra.Text == "")
            {
                daset.Tables["OduncKitaplar"].Clear();
                OduncKitapListele();
            }
        }

        private void txtBarkodnoAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["OduncKitaplar"].Clear();
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from OduncKitaplar where barkodno like '%" + txtBarkodnoAra.Text + "%'", baglanti);
            adtr.Fill(daset, "OduncKitaplar");
            baglanti.Close();
            if (txtBarkodnoAra.Text == "")
            {
                daset.Tables["OduncKitaplar"].Clear();
                OduncKitapListele();
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from OduncKitaplar where tc = @tc and barkodno= @barkodno", baglanti);
            komut.Parameters.AddWithValue("@tc", dataGridView1.CurrentRow.Cells["tc"].Value.ToString());
            komut.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut.ExecuteNonQuery();
            SqlCommand komut1 = new SqlCommand("update Kitap set stoksayisi= stoksayisi+'" + dataGridView1.CurrentRow.Cells["KitapSayisi"].Value.ToString() + "'where barkodno= @barkodno", baglanti);
            komut1.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut1.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("İade İşlemi Başarıyla Gerçekleşti");

            daset.Tables["OduncKitaplar"].Clear();
            OduncKitapListele();
        }
    }
}
