using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace veritabanıproje
{
    public partial class UyeGiris : Form
    {
        public UyeGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-LGTVNOF\\SQLEXPRESS;Initial Catalog=KutuphaneOtamasyon;Integrated Security=True");
        DataSet daset = new DataSet();
        private void txtparola_TextChanged(object sender, EventArgs e)
        {

        }

        private void btngirisyap_Click(object sender, EventArgs e)
        {
            string uyeadi = txtuyeadi.Text;
            string parola = txtparola.Text;

            string query = "SELECT * FROM uyegiris WHERE uyeadi = @uyeadi AND parola = @parola";

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(query, baglanti);
                komut.Parameters.AddWithValue("@uyeadi", uyeadi);
                komut.Parameters.AddWithValue("@parola", parola);

                SqlDataReader reader = komut.ExecuteReader();

                if (reader.HasRows) // Kullanıcı bulunduysa
                {
                    MessageBox.Show("Giriş başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();

                    // Ana formu aç
                    UyeKitap kitap = new UyeKitap(); // Ana formunuzun adı neyse onunla değiştirin.
                    kitap.Show();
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
    }
}
