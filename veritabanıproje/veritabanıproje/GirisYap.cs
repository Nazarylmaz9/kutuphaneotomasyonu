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
    public partial class GirisYap : Form
    {
        public GirisYap()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True");
        DataSet daset = new DataSet();
        private void button1_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı ve şifre girişleri
            string kullanici_adi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            // SQL sorgusu
            string query = "SELECT * FROM Kullanici_Bilgi WHERE kullanici_adi = @kullanici_adi AND sifre = @sifre";

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(query, baglanti);
                komut.Parameters.AddWithValue("@kullanici_adi", kullanici_adi);
                komut.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader reader = komut.ExecuteReader();

                if (reader.HasRows) // Kullanıcı bulunduysa
                {
                    MessageBox.Show("Giriş başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();

                    // Ana formu aç
                    Form1 anaForm = new Form1(); // Ana formunuzun adı neyse onunla değiştirin.
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
    
}
