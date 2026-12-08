using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class HastaForm : Form
    {
        private ComboBox cmbBolum, cmbDoktor, cmbSaat;
        private DateTimePicker dtpTarih;
        private Button btnRandevuAl;
        private Label lblCezaUyari;
        private DataGridView dgvRandevularim;

        public HastaForm()
        {
            InitializeComponent();
            EkraniOlustur();
            CezaKontrolEt();
            BolumleriYukle();
            RandevularimiYukle();
        }

        private void EkraniOlustur()
        {
            this.Controls.Clear();
            this.Text = "Hasta Randevu Paneli - Hoş Geldiniz: " + SqlHelper.aktifAdSoyad;
            this.Size = new Size(880, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblBaslik = new Label
            {
                Text = "Hoş Geldiniz, " + SqlHelper.aktifAdSoyad,
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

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

            lblCezaUyari = new Label
            {
                Text = "",
                Location = new Point(20, 45),
                AutoSize = true,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Visible = false
            };

            GroupBox grpRandevuAl = new GroupBox
            {
                Text = "Yeni Randevu Al",
                Location = new Point(20, 72),
                Size = new Size(830, 95),
                Font = new Font("Segoe UI", 9.5f)
            };

            Label lblBolum = new Label { Text = "Poliklinik / Bölüm:", Location = new Point(15, 25), AutoSize = true };
            cmbBolum = new ComboBox { Location = new Point(15, 48), Size = new Size(185, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBolum.SelectedIndexChanged += CmbBolum_SelectedIndexChanged;

            Label lblDoktor = new Label { Text = "Doktor:", Location = new Point(215, 25), AutoSize = true };
            cmbDoktor = new ComboBox { Location = new Point(215, 48), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTarih = new Label { Text = "Tarih:", Location = new Point(430, 25), AutoSize = true };
            dtpTarih = new DateTimePicker { Location = new Point(430, 48), Size = new Size(130, 25), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };

            Label lblSaat = new Label { Text = "Saat:", Location = new Point(575, 25), AutoSize = true };
            cmbSaat = new ComboBox { Location = new Point(575, 48), Size = new Size(90, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSaat.Items.AddRange(new string[] { "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00" });
            cmbSaat.SelectedIndex = 0;

            btnRandevuAl = new Button
            {
                Text = "Randevu Al",
                Location = new Point(680, 44),
                Size = new Size(135, 32),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnRandevuAl.Click += BtnRandevuAl_Click;

            grpRandevuAl.Controls.AddRange(new Control[] { lblBolum, cmbBolum, lblDoktor, cmbDoktor, lblTarih, dtpTarih, lblSaat, cmbSaat, btnRandevuAl });

            Label lblListeBaslik = new Label
            {
                Text = "Geçmiş ve Aktif Randevularım",
                Location = new Point(20, 180),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            dgvRandevularim = new DataGridView
            {
                Location = new Point(20, 205),
                Size = new Size(830, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Button btnIptalEt = new Button
            {
                Text = "Seçili Randevuyu İptal Et",
                Location = new Point(20, 468),
                Size = new Size(210, 36),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnIptalEt.Click += BtnIptalEt_Click;

            this.Controls.AddRange(new Control[] { lblBaslik, btnCikis, lblCezaUyari, grpRandevuAl, lblListeBaslik, dgvRandevularim, btnIptalEt });
        }

        private void CezaKontrolEt()
        {
            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT BanEndDate FROM Users WHERE UserID=@uid", conn);
                cmd.Parameters.AddWithValue("@uid", SqlHelper.aktifKullaniciId);
                object sonuc = cmd.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    DateTime cezaBitis = Convert.ToDateTime(sonuc);
                    if (RandevuKurallari.CezaAktifMi(cezaBitis, DateTime.Today))
                    {
                        lblCezaUyari.Text = "DİKKAT: Randevuya gelmediğiniz için " + cezaBitis.ToString("dd.MM.yyyy") + " tarihine kadar yeni randevu alamazsınız.";
                        lblCezaUyari.Visible = true;
                        btnRandevuAl.Enabled = false;
                        btnRandevuAl.BackColor = Color.Gray;
                    }
                }
            }
        }

        private void BolumleriYukle()
        {
            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT DISTINCT Specialty FROM Doctors ORDER BY Specialty", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBolum.DisplayMember = "Specialty";
                cmbBolum.ValueMember = "Specialty";
                cmbBolum.DataSource = dt;
            }
        }

        private void CmbBolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBolum.SelectedValue == null || cmbBolum.SelectedValue is DataRowView) return;

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT DoctorID, FullName FROM Doctors WHERE Specialty=@brans ORDER BY FullName", conn);
                cmd.Parameters.AddWithValue("@brans", cmbBolum.SelectedValue.ToString());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDoktor.DisplayMember = "FullName";
                cmbDoktor.ValueMember = "DoctorID";
                cmbDoktor.DataSource = dt;
            }
        }

        private void BtnRandevuAl_Click(object sender, EventArgs e)
        {
            if (cmbDoktor.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir doktor seçin.");
                return;
            }

            DateTime secilenZaman = dtpTarih.Value.Date.Add(TimeSpan.Parse(cmbSaat.SelectedItem.ToString()));
            if (RandevuKurallari.GecmisZamanMi(secilenZaman, DateTime.Now))
            {
                MessageBox.Show("Geçmiş bir saat için randevu alamazsınız.");
                return;
            }

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                // Doktorun o saatte başka randevusu var mı?
                SqlCommand cmdDoktorKontrol = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@tarih AND Status != 'İptal Edildi'", conn);
                cmdDoktorKontrol.Parameters.AddWithValue("@did", cmbDoktor.SelectedValue);
                cmdDoktorKontrol.Parameters.AddWithValue("@tarih", secilenZaman);

                if ((int)cmdDoktorKontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Doktorun seçtiğiniz tarih ve saatteki randevusu doludur. Lütfen farklı bir saat seçin.");
                    return;
                }

                // Hastanın aynı saatte başka randevusu var mı?
                SqlCommand cmdHastaKontrol = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE PatientID=@pid AND AppointmentDate=@tarih AND Status != 'İptal Edildi'", conn);
                cmdHastaKontrol.Parameters.AddWithValue("@pid", SqlHelper.aktifKullaniciId);
                cmdHastaKontrol.Parameters.AddWithValue("@tarih", secilenZaman);

                if ((int)cmdHastaKontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Aynı tarih ve saatte zaten başka bir randevunuz bulunuyor.");
                    return;
                }

                SqlCommand cmdEkle = new SqlCommand("INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status) VALUES (@pid, @did, @tarih, 'Aktif')", conn);
                cmdEkle.Parameters.AddWithValue("@pid", SqlHelper.aktifKullaniciId);
                cmdEkle.Parameters.AddWithValue("@did", cmbDoktor.SelectedValue);
                cmdEkle.Parameters.AddWithValue("@tarih", secilenZaman);
                cmdEkle.ExecuteNonQuery();

                MessageBox.Show("Randevunuz başarıyla oluşturuldu.");
                RandevularimiYukle();
            }
        }

        private void RandevularimiYukle()
        {
            using (SqlConnection conn = SqlHelper.Baglan())
            {
                string sql = @"
                    SELECT a.AppointmentID AS [Randevu No], d.Specialty AS [Bölüm], d.FullName AS [Doktor],
                           a.AppointmentDate AS [Tarih / Saat], a.Status AS [Durum]
                    FROM Appointments a
                    INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                    WHERE a.PatientID = @pid
                    ORDER BY a.AppointmentDate DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pid", SqlHelper.aktifKullaniciId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevularim.DataSource = dt;
            }
        }

        private void BtnIptalEt_Click(object sender, EventArgs e)
        {
            if (dgvRandevularim.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal etmek istediğiniz randevuyu seçin.");
                return;
            }

            string durum = dgvRandevularim.SelectedRows[0].Cells["Durum"].Value.ToString();
            DateTime randevuTarihi = Convert.ToDateTime(dgvRandevularim.SelectedRows[0].Cells["Tarih / Saat"].Value);

            string hata = RandevuKurallari.IptalHatasi(durum, randevuTarihi, DateTime.Now);
            if (hata != null)
            {
                MessageBox.Show(hata);
                return;
            }

            int randevuId = Convert.ToInt32(dgvRandevularim.SelectedRows[0].Cells["Randevu No"].Value);

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Appointments SET Status='İptal Edildi' WHERE AppointmentID=@id", conn);
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Randevunuz iptal edildi.");
            RandevularimiYukle();
        }
    }
}