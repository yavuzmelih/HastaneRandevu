using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class Form1 : Form
    {
        private TextBox txtTc;
        private TextBox txtSifre;
        private Button btnGiris;

        public Form1()
        {
            InitializeComponent();
            EkraniOlustur();
        }

        private void EkraniOlustur()
        {
            this.Controls.Clear();
            this.Text = "Hastane Randevu Sistemi - Giriş";
            this.Size = new Size(420, 270);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTc = new Label();
            lblTc.Text = "TC Kimlik No:";
            lblTc.Location = new Point(45, 45);
            lblTc.AutoSize = true;
            lblTc.Font = new Font("Segoe UI", 10);

            txtTc = new TextBox();
            txtTc.Location = new Point(160, 42);
            txtTc.Size = new Size(190, 25);
            txtTc.MaxLength = 11;
            txtTc.Font = new Font("Segoe UI", 10);

            Label lblSifre = new Label();
            lblSifre.Text = "Şifre:";
            lblSifre.Location = new Point(45, 90);
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10);

            txtSifre = new TextBox();
            txtSifre.Location = new Point(160, 87);
            txtSifre.Size = new Size(190, 25);
            txtSifre.PasswordChar = '*';
            txtSifre.Font = new Font("Segoe UI", 10);

            btnGiris = new Button();
            btnGiris.Text = "Giriş Yap";
            btnGiris.Location = new Point(160, 138);
            btnGiris.Size = new Size(190, 36);
            btnGiris.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGiris.Click += btnGiris_Click;

            this.Controls.Add(lblTc);
            this.Controls.Add(txtTc);
            this.Controls.Add(lblSifre);
            this.Controls.Add(txtSifre);
            this.Controls.Add(btnGiris);
            this.AcceptButton = btnGiris;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTc.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("TC Kimlik No ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = SqlHelper.Baglan())
                {
                    string sorgu = "SELECT UserID, FullName, Role FROM Users WHERE TcNo=@tc AND Password=@sifre";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@tc", txtTc.Text.Trim());
                    cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        SqlHelper.aktifKullaniciId = Convert.ToInt32(dr["UserID"]);
                        SqlHelper.aktifAdSoyad = dr["FullName"].ToString();
                        string rol = dr["Role"].ToString();

                        Form acilacakForm;
                        if (rol == "Sekreter")
                            acilacakForm = new SekreterForm();
                        else if (rol == "Doktor")
                            acilacakForm = new DoktorForm();
                        else
                            acilacakForm = new HastaForm();

                        acilacakForm.FormClosed += (s, args) => Application.Exit();
                        acilacakForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("TC Kimlik No veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}