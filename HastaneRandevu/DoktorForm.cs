using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class DoktorForm : Form
    {
        private int aktifDoktorId = 0;
        private Label lblDoktorBilgi;
        private DataGridView dgvRandevular;
        private CheckBox chkSadeceBugun;

        public DoktorForm()
        {
            InitializeComponent();
            EkraniOlustur();
            DoktorBilgisiniGetir();
            RandevulariYukle();
        }

        private void EkraniOlustur()
        {
            this.Controls.Clear();
            this.Text = "Doktor Paneli - " + SqlHelper.aktifAdSoyad;
            this.Size = new Size(880, 540);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblDoktorBilgi = new Label
            {
                Text = "Dr. " + SqlHelper.aktifAdSoyad,
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue
            };

            chkSadeceBugun = new CheckBox
            {
                Text = "Sadece Bugünün Randevularını Göster",
                Location = new Point(440, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            chkSadeceBugun.CheckedChanged += (s, e) => RandevulariYukle();

            Button btnCikis = new Button
            {
                Text = "Oturumu Kapat",
                Location = new Point(730, 12),
                Size = new Size(120, 30),
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCikis.Click += (s, e) => Application.Restart();

            dgvRandevular = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(830, 370),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Button btnTamamla = new Button
            {
                Text = "Muayene Tamamlandı",
                Location = new Point(20, 440),
                Size = new Size(180, 38),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTamamla.Click += (s, e) => DurumGuncelle("Tamamlandı", false);

            Button btnGelmedi = new Button
            {
                Text = "Hasta Gelmedi (15 Gün Ceza)",
                Location = new Point(215, 440),
                Size = new Size(210, 38),
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGelmedi.Click += (s, e) => DurumGuncelle("Gelmedi", true);

            Button btnIptal = new Button
            {
                Text = "Randevuyu İptal Et",
                Location = new Point(440, 440),
                Size = new Size(160, 38),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnIptal.Click += (s, e) => DurumGuncelle("İptal Edildi", false);

            Button btnYenile = new Button
            {
                Text = "Yenile",
                Location = new Point(740, 440),
                Size = new Size(110, 38)
            };
            btnYenile.Click += (s, e) => RandevulariYukle();

            this.Controls.AddRange(new Control[] { lblDoktorBilgi, chkSadeceBugun, btnCikis, dgvRandevular, btnTamamla, btnGelmedi, btnIptal, btnYenile });
        }

        private void DoktorBilgisiniGetir()
        {
            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT DoctorID, Specialty FROM Doctors WHERE UserID=@uid", conn);
                cmd.Parameters.AddWithValue("@uid", SqlHelper.aktifKullaniciId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    aktifDoktorId = Convert.ToInt32(dr["DoctorID"]);
                    lblDoktorBilgi.Text = "Dr. " + SqlHelper.aktifAdSoyad + "  |  Bölüm: " + dr["Specialty"].ToString();
                }
                else
                {
                    MessageBox.Show("Bu kullanıcı için Doctors tablosunda doktor kaydı bulunamadı!");
                }
            }
        }

        private void RandevulariYukle()
        {
            if (aktifDoktorId == 0) return;

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                string sql = @"
                    SELECT a.AppointmentID AS [No], a.PatientID, u.TcNo AS [Hasta TC], u.FullName AS [Hasta Adı Soyadı],
                           a.AppointmentDate AS [Randevu Tarihi], a.Status AS [Durum]
                    FROM Appointments a
                    INNER JOIN Users u ON a.PatientID = u.UserID
                    WHERE a.DoctorID = @did";

                if (chkSadeceBugun.Checked)
                    sql += " AND CAST(a.AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)";

                sql += " ORDER BY a.AppointmentDate ASC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@did", aktifDoktorId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevular.DataSource = dt;

                if (dgvRandevular.Columns["PatientID"] != null)
                    dgvRandevular.Columns["PatientID"].Visible = false;
            }
        }

        private void DurumGuncelle(string durum, bool cezaKes)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir hasta randevusu seçin.");
                return;
            }

            int randevuId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["No"].Value);
            int hastaId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["PatientID"].Value);

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Appointments SET Status=@durum WHERE AppointmentID=@id", conn);
                cmd.Parameters.AddWithValue("@durum", durum);
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.ExecuteNonQuery();

                if (cezaKes)
                {
                    SqlCommand cmdBan = new SqlCommand("UPDATE Users SET BanEndDate = DATEADD(DAY, 15, CAST(GETDATE() AS DATE)) WHERE UserID=@pid", conn);
                    cmdBan.Parameters.AddWithValue("@pid", hastaId);
                    cmdBan.ExecuteNonQuery();
                    MessageBox.Show("Hasta 'Gelmedi' olarak işaretlendi ve 15 gün randevu cezası tanımlandı.");
                }
                else
                {
                    MessageBox.Show("Randevu durumu güncellendi: " + durum);
                }
            }
            RandevulariYukle();
        }
    }
}