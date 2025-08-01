namespace veritabanıproje
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnUyeListeleme = new System.Windows.Forms.Button();
            this.btnUyeEkle = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnKitapListeleme = new System.Windows.Forms.Button();
            this.btnKitapEkle = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnOduncIade = new System.Windows.Forms.Button();
            this.btnOduncVerme = new System.Windows.Forms.Button();
            this.btnOduncListeleme = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.btnUyeListeleme);
            this.groupBox1.Controls.Add(this.btnUyeEkle);
            this.groupBox1.Location = new System.Drawing.Point(186, 76);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(269, 138);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ÜYE İŞLEMLERİ";
            // 
            // btnUyeListeleme
            // 
            this.btnUyeListeleme.Location = new System.Drawing.Point(45, 86);
            this.btnUyeListeleme.Name = "btnUyeListeleme";
            this.btnUyeListeleme.Size = new System.Drawing.Size(157, 23);
            this.btnUyeListeleme.TabIndex = 1;
            this.btnUyeListeleme.Text = "Üye Listeleme";
            this.btnUyeListeleme.UseVisualStyleBackColor = true;
            this.btnUyeListeleme.Click += new System.EventHandler(this.btnUyeListeleme_Click);
            // 
            // btnUyeEkle
            // 
            this.btnUyeEkle.Location = new System.Drawing.Point(45, 44);
            this.btnUyeEkle.Name = "btnUyeEkle";
            this.btnUyeEkle.Size = new System.Drawing.Size(157, 23);
            this.btnUyeEkle.TabIndex = 0;
            this.btnUyeEkle.Text = "Üye Ekle";
            this.btnUyeEkle.UseVisualStyleBackColor = true;
            this.btnUyeEkle.Click += new System.EventHandler(this.btnUyeEkle_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox2.Controls.Add(this.btnKitapListeleme);
            this.groupBox2.Controls.Add(this.btnKitapEkle);
            this.groupBox2.Location = new System.Drawing.Point(186, 322);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(269, 136);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "KİTAP İŞLEMLERİ";
            // 
            // btnKitapListeleme
            // 
            this.btnKitapListeleme.Location = new System.Drawing.Point(45, 93);
            this.btnKitapListeleme.Name = "btnKitapListeleme";
            this.btnKitapListeleme.Size = new System.Drawing.Size(157, 23);
            this.btnKitapListeleme.TabIndex = 2;
            this.btnKitapListeleme.Text = "Kitap Listeleme";
            this.btnKitapListeleme.UseVisualStyleBackColor = true;
            this.btnKitapListeleme.Click += new System.EventHandler(this.btnKitapListeleme_Click);
            // 
            // btnKitapEkle
            // 
            this.btnKitapEkle.Location = new System.Drawing.Point(45, 49);
            this.btnKitapEkle.Name = "btnKitapEkle";
            this.btnKitapEkle.Size = new System.Drawing.Size(157, 23);
            this.btnKitapEkle.TabIndex = 1;
            this.btnKitapEkle.Text = "Kitap Ekle";
            this.btnKitapEkle.UseVisualStyleBackColor = true;
            this.btnKitapEkle.Click += new System.EventHandler(this.btnKitapEkle_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox3.Controls.Add(this.btnOduncIade);
            this.groupBox3.Controls.Add(this.btnOduncVerme);
            this.groupBox3.Controls.Add(this.btnOduncListeleme);
            this.groupBox3.Location = new System.Drawing.Point(186, 564);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(269, 145);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "ÖDÜNÇ KİTAP İŞLEMLERİ";
            // 
            // btnOduncIade
            // 
            this.btnOduncIade.Location = new System.Drawing.Point(45, 116);
            this.btnOduncIade.Name = "btnOduncIade";
            this.btnOduncIade.Size = new System.Drawing.Size(157, 23);
            this.btnOduncIade.TabIndex = 5;
            this.btnOduncIade.Text = "Ödünç Kitap İade";
            this.btnOduncIade.UseVisualStyleBackColor = true;
            this.btnOduncIade.Click += new System.EventHandler(this.btnOduncIade_Click);
            // 
            // btnOduncVerme
            // 
            this.btnOduncVerme.Location = new System.Drawing.Point(45, 37);
            this.btnOduncVerme.Name = "btnOduncVerme";
            this.btnOduncVerme.Size = new System.Drawing.Size(157, 23);
            this.btnOduncVerme.TabIndex = 3;
            this.btnOduncVerme.Text = "Ödünç Kitap Verme";
            this.btnOduncVerme.UseVisualStyleBackColor = true;
            this.btnOduncVerme.Click += new System.EventHandler(this.btnOduncVerme_Click);
            // 
            // btnOduncListeleme
            // 
            this.btnOduncListeleme.Location = new System.Drawing.Point(45, 79);
            this.btnOduncListeleme.Name = "btnOduncListeleme";
            this.btnOduncListeleme.Size = new System.Drawing.Size(157, 23);
            this.btnOduncListeleme.TabIndex = 4;
            this.btnOduncListeleme.Text = "Ödünç Kitap Listeleme";
            this.btnOduncListeleme.UseVisualStyleBackColor = true;
            this.btnOduncListeleme.Click += new System.EventHandler(this.btnOduncListeleme_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::veritabanıproje.Properties.Resources.kitap;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(700, 800);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(663, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(25, 25);
            this.button2.TabIndex = 4;
            this.button2.Text = "X";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(700, 800);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Sayfa";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnUyeListeleme;
        private System.Windows.Forms.Button btnUyeEkle;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnKitapListeleme;
        private System.Windows.Forms.Button btnKitapEkle;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnOduncIade;
        private System.Windows.Forms.Button btnOduncVerme;
        private System.Windows.Forms.Button btnOduncListeleme;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button2;
    }
}

