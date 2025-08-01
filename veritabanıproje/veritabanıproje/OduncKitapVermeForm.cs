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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace veritabanıproje
{
    public partial class OduncKitapVermeForm : Form
    {
        public OduncKitapVermeForm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True");
        string connectionString = "Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True";
        DataSet daset = new DataSet();
        

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void sepetListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from sepet", baglanti);
            adtr.Fill(daset, "sepet");
            dataGridView1.DataSource = daset.Tables["sepet"];
            baglanti.Close();
        }
        private void KitapSayisi()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select sum(kitapsayisi) from sepet", baglanti);
            lblKitapSayisi.Text = komut.ExecuteScalar().ToString();
            baglanti.Close();
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            // SQL INSERT işlemi
            SqlCommand komut = new SqlCommand("insert into sepet(barkodno,kitapadi,yazari,yayinevi,sayfasayisi,kitapsayisi, teslimtarihi,iadetarihi) values (@barkodno, @kitapadi,@yazari,@yayinevi,@sayfasayisi,@kitapsayisi, @teslimtarihi,@iadetarihi)", baglanti);
            komut.Parameters.AddWithValue("@barkodno", txtBarkodno.Text);
            komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
            komut.Parameters.AddWithValue("@yazari", txtYazari.Text);
            komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@kitapsayisi", txtKitapSayisi.Text);
            komut.Parameters.AddWithValue("@teslimtarihi", dateTimePicker1.Text);
            komut.Parameters.AddWithValue("@iadetarihi", dateTimePicker2.Text);
            komut.ExecuteNonQuery();

            baglanti.Close();
            MessageBox.Show("Sepete ekleme işlemi başarıyla gerçekleşti", "Ekleme İşlemi");

            // DataSet içindeki tabloyu kontrol et
            if (daset.Tables.Contains("Sepet"))
            {
                daset.Tables["Sepet"].Clear();
            }

            // DataSet'i doldur (sepetListele() fonksiyonu bunu içeriyor olabilir)
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM sepet", baglanti);
            adapter.Fill(daset, "Sepet");

            sepetListele(); // sepetListele() içinde `daset` doğru şekilde doldurulmalı

            // Diğer işlemler
            lblKitapSayisi.Text = "";
            KitapSayisi();

            // Grup kutusundaki TextBox'ları temizle
            foreach (Control item in grpKitapBilgi.Controls)
            {
                if (item is TextBox)
                {
                    if (item != txtKitapSayisi)
                    {
                        item.Text = "";
                    }
                }
            }

        }
        private void OduncKitapVermeForm_Load(object sender, EventArgs e)
        {
            sepetListele();
            KitapSayisi();
        }

        private void txtTC_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT * FROM uye WHERE tc LIKE @tc", baglanti);
                komut.Parameters.AddWithValue("@c", txtTC.Text);

                SqlDataReader read = komut.ExecuteReader();
                while (read.Read())
                {
                    txtAdSoyad.Text = read["adsoyad"].ToString();
                    txtYas .Text = read["yas"].ToString();
                    txtTelefon.Text = read["telefon"].ToString();
                }

                baglanti.Close();

                if (txtTC.Text == "")
                {
                    foreach (Control item in grpUyeBilgi.Controls)
                    {
                        if (item is TextBox)
                        {
                            item.Text = "";

                        }
                    }
                    lblKayitliKitapSayisi.Text = "";
                }
            }
        }

        private void txtBarkodno_TextChanged(object sender, EventArgs e)
        {
            if(baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }

            SqlCommand komut = new SqlCommand("select * from kitap where barkodno like '" + txtBarkodno.Text + "'", baglanti);
            SqlDataReader read = komut.ExecuteReader();

            while (read.Read())
            {
                txtKitapAdi.Text = read["kitapadi"].ToString();
                txtYazari.Text = read["yazari"].ToString();
                txtYayinevi.Text = read["yayinevi"].ToString();
                txtSayfaSayisi.Text = read["sayfasayisi"].ToString();
            }

            baglanti.Close();

            if (txtBarkodno.Text == "")
            {
                foreach (Control item in grpKitapBilgi.Controls)
                {
                    if (item is TextBox)
                    {
                        if (item != txtKitapSayisi)
                        {
                            item.Text = "";
                        }
                    }
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {

            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    using (SqlConnection baglanti = new SqlConnection(connectionString))
                    {
                        baglanti.Open();

                        using (SqlCommand komut = new SqlCommand("DELETE FROM sepet WHERE barkodno=@barkodno", baglanti))
                        {
                            komut.Parameters.AddWithValue("@barkodno", dataGridView1 .CurrentRow.Cells["barkodno"].Value.ToString());
                            komut.ExecuteNonQuery();
                        }

                        MessageBox.Show("Silme İşlemi Başarıyla Gerçekleştirildi", "Silme İşlemi");

                        daset.Tables["sepet"].Clear();
                        sepetListele();
                        lblKitapSayisi.Text = "";
                        KitapSayisi();
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen bir satır seçiniz", "Uyarı");
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }

        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            if (lblKitapSayisi.Text != "")
            {
                if (lblKayitliKitapSayisi.Text == "" && int.Parse(lblKitapSayisi.Text) <= 3 ||
                 (lblKayitliKitapSayisi.Text != "" &&
                 int.TryParse(lblKayitliKitapSayisi.Text, out int kayitliKitapSayisi) &&
                 kayitliKitapSayisi + int.Parse(lblKitapSayisi.Text) <= 3))

                {
                    if (txtTC.Text != "" && txtAdSoyad.Text != "" && txtYas.Text != "" && txtTelefon.Text != "")
                    {
                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {
                            baglanti.Open();
                            SqlCommand komut = new SqlCommand("insert into OduncKitaplar(tc,adsoyad,yas,telefon,barkodno,kitapadi,yazari,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi) values(@tc,@adsoyad,@yas,@telefon,@barkodno,@kitapadi,@yazari,@yayinevi,@sayfasayisi,@kitapsayisi, @teslimtarihi,@iadetarihi)", baglanti);
                            komut.Parameters.AddWithValue("@tc", txtTC.Text);
                            komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
                            komut.Parameters.AddWithValue("@yas", txtYas.Text);
                            komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                            komut.Parameters.AddWithValue("barkodno", dataGridView1.Rows[i].Cells["barkodno"].Value.ToString());
                            komut.Parameters.AddWithValue("kitapadi", dataGridView1.Rows[i].Cells["kitapadi"].Value.ToString());
                            komut.Parameters.AddWithValue("yazari", dataGridView1.Rows[i].Cells["yazari"].Value.ToString());
                            komut.Parameters.AddWithValue("yayinevi", dataGridView1.Rows[i].Cells["yayinevi"].Value.ToString());
                            komut.Parameters.AddWithValue("sayfasayisi", dataGridView1.Rows[i].Cells["sayfasayisi"].Value.ToString());
                            komut.Parameters.AddWithValue("kitapsayisi", int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString()));
                            komut.Parameters.AddWithValue("teslimtarihi", dataGridView1.Rows[i].Cells["teslimtarihi"].Value.ToString());
                            komut.Parameters.AddWithValue("iadetarihi", dataGridView1.Rows[i].Cells["iadetarihi"].Value.ToString());
                            komut.ExecuteNonQuery();
                            SqlCommand Komut1 = new SqlCommand("update uye set okukitapsayisi= okukitapsayisi+'" + int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString()) + "'where TC='" + txtTC + "'", baglanti);
                            Komut1.ExecuteNonQuery();
                            SqlCommand Komut2 = new SqlCommand("update kitap set stokSayisi = stoksayisi-'" + int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString()) + "'where barkodno='" + dataGridView1.Rows[i].Cells["barkodno"].Value.ToString() + "'", baglanti);
                            Komut2.ExecuteNonQuery();
                            baglanti.Close();

                        }
                        baglanti.Open();
                        SqlCommand komut3 = new SqlCommand("delete from sepet", baglanti);
                        komut3.ExecuteNonQuery();
                        baglanti.Close();
                        MessageBox.Show("Ödünç Verme İşlemi Tamamlandı");
                        daset.Tables["Sepet"].Clear();
                        sepetListele();
                        txtAdSoyad.Text = "";
                        lblKitapSayisi.Text = "";
                        KitapSayisi();
                        lblKayitliKitapSayisi.Text = "";

                    }
                    else
                    {
                        MessageBox.Show("lütfen üye ismi seçiniz", "uyarı");
                    }
                }

                else
                {
                    MessageBox.Show("Ödünc Kitap Sayısı 3 ten fazla olamaz", "Uyarı");
                }

            }
            else
            {
                MessageBox.Show("Önce Sepete Kitap Eklemelisiniz", "Uyarı");
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
