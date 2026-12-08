using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class SekreterForm : Form
    {
        private DataGridView dgvRandevular;
        private ComboBox cmbHastaSec, cmbDoktorSec, cmbSaatSec;
        private DateTimePicker dtpTarihSec;

        private DataGridView dgvHastalar;
        private TextBox txtYeniTc, txtYeniAd, txtYeniSifre, txtBrans;
        private ComboBox cmbYeniRol;
        private Label lblBrans;

        public SekreterForm()
        {
            InitializeComponent();
            EkraniOlustur();
            VerileriYukle();
        }

        private void EkraniOlustur()
        {
            this.Controls.Clear();
            this.Text = "Sekreter Paneli - Hoş Geldiniz: " + SqlHelper.aktifAdSoyad;
            this.Size = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;

            Button btnCikis = new Button
            {
                Text = "Oturumu Kapat",
                Location = new Point(830, 10),
                Size = new Size(120, 30),
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCikis.Click += (s, e) => Application.Restart();
            this.Controls.Add(btnCikis);

            TabControl tabControl = new TabControl
            {
                Location = new Point(12, 45),
                Size = new Size(940, 525),
                Font = new Font("Segoe UI", 9.5f)
            };

            // ================= SEKME 1: RANDEVU YÖNETİMİ =================
            TabPage tabRandevu = new TabPage("Randevu Yönetimi");

            GroupBox grpYeniRandevu = new GroupBox
            {
                Text = "Hasta Adına Randevu Oluştur",
                Location = new Point(15, 10),
                Size = new Size(900, 80)
            };

            cmbHastaSec = new ComboBox { Location = new Point(15, 32), Size = new Size(210, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDoktorSec = new ComboBox { Location = new Point(235, 32), Size = new Size(240, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            dtpTarihSec = new DateTimePicker { Location = new Point(485, 32), Size = new Size(130, 25), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };
            cmbSaatSec = new ComboBox { Location = new Point(625, 32), Size = new Size(95, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSaatSec.Items.AddRange(new string[] { "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00" });
            cmbSaatSec.SelectedIndex = 0;

            Button btnRandevuEkle = new Button
            {
                Text = "Randevu Oluştur",
                Location = new Point(735, 29),
                Size = new Size(145, 30),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRandevuEkle.Click += BtnRandevuEkle_Click;

            grpYeniRandevu.Controls.AddRange(new Control[] { cmbHastaSec, cmbDoktorSec, dtpTarihSec, cmbSaatSec, btnRandevuEkle });

            dgvRandevular = new DataGridView
            {
                Location = new Point(15, 100),
                Size = new Size(900, 325),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Button btnOnayla = new Button { Text = "Aktif Yap", Location = new Point(15, 440), Size = new Size(130, 35) };
            btnOnayla.Click += (s, e) => RandevuDurumGuncelle("Aktif", false);

            Button btnTamamlandi = new Button { Text = "Tamamlandı", Location = new Point(155, 440), Size = new Size(130, 35) };
            btnTamamlandi.Click += (s, e) => RandevuDurumGuncelle("Tamamlandı", false);

            Button btnGelmedi = new Button { Text = "Gelmedi (15 Gün Ceza)", Location = new Point(295, 440), Size = new Size(180, 35), BackColor = Color.DarkOrange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGelmedi.Click += (s, e) => RandevuDurumGuncelle("Gelmedi", true);

            Button btnIptal = new Button { Text = "İptal Et", Location = new Point(485, 440), Size = new Size(130, 35), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIptal.Click += (s, e) => RandevuDurumGuncelle("İptal Edildi", false);

            Button btnSaatDegistir = new Button { Text = "Saati Değiştir", Location = new Point(625, 440), Size = new Size(150, 35), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSaatDegistir.Click += BtnSaatDegistir_Click;

            Button btnYenile = new Button { Text = "Listeyi Yenile", Location = new Point(785, 440), Size = new Size(130, 35) };
            btnYenile.Click += (s, e) => VerileriYukle();

            tabRandevu.Controls.AddRange(new Control[] { grpYeniRandevu, dgvRandevular, btnOnayla, btnTamamlandi, btnGelmedi, btnIptal, btnSaatDegistir, btnYenile });

            // ================= SEKME 2: HASTA & CEZA YÖNETİMİ =================
            TabPage tabHastalar = new TabPage("Hasta & Ceza Listesi");

            dgvHastalar = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(900, 410),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Button btnBanKaldir = new Button
            {
                Text = "Seçili Hastanın Cezasını (Ban) Kaldır",
                Location = new Point(15, 440),
                Size = new Size(270, 35),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBanKaldir.Click += BtnBanKaldir_Click;

            tabHastalar.Controls.AddRange(new Control[] { dgvHastalar, btnBanKaldir });

            // ================= SEKME 3: YENİ KULLANICI / DOKTOR EKLE =================
            TabPage tabKayit = new TabPage("Yeni Hasta / Doktor Kaydı");

            Label lblRol = new Label { Text = "Kullanıcı Rolü:", Location = new Point(40, 40), AutoSize = true };
            cmbYeniRol = new ComboBox { Location = new Point(180, 37), Size = new Size(220, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbYeniRol.Items.AddRange(new string[] { "Hasta", "Doktor", "Sekreter" });
            cmbYeniRol.SelectedIndex = 0;
            cmbYeniRol.SelectedIndexChanged += (s, e) =>
            {
                bool doktorMu = cmbYeniRol.SelectedItem.ToString() == "Doktor";
                lblBrans.Visible = doktorMu;
                txtBrans.Visible = doktorMu;
            };

            Label lblTc = new Label { Text = "TC Kimlik No:", Location = new Point(40, 85), AutoSize = true };
            txtYeniTc = new TextBox { Location = new Point(180, 82), Size = new Size(220, 25), MaxLength = 11 };

            Label lblAd = new Label { Text = "Ad Soyad:", Location = new Point(40, 130), AutoSize = true };
            txtYeniAd = new TextBox { Location = new Point(180, 127), Size = new Size(220, 25) };

            Label lblSifre = new Label { Text = "Şifre:", Location = new Point(40, 175), AutoSize = true };
            txtYeniSifre = new TextBox { Location = new Point(180, 172), Size = new Size(220, 25) };

            lblBrans = new Label { Text = "Uzmanlık (Branş):", Location = new Point(40, 220), AutoSize = true, Visible = false };
            txtBrans = new TextBox { Location = new Point(180, 217), Size = new Size(220, 25), Visible = false };

            Button btnKaydet = new Button
            {
                Text = "Sisteme Kaydet",
                Location = new Point(180, 265),
                Size = new Size(220, 38),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnKaydet.Click += BtnKaydet_Click;

            tabKayit.Controls.AddRange(new Control[] { lblRol, cmbYeniRol, lblTc, txtYeniTc, lblAd, txtYeniAd, lblSifre, txtYeniSifre, lblBrans, txtBrans, btnKaydet });

            tabControl.TabPages.Add(tabRandevu);
            tabControl.TabPages.Add(tabHastalar);
            tabControl.TabPages.Add(tabKayit);
            this.Controls.Add(tabControl);
        }

        private void VerileriYukle()
        {
            try
            {
                using (SqlConnection conn = SqlHelper.Baglan())
                {
                    // Randevuları listele
                    string sqlRandevu = @"
                        SELECT a.AppointmentID AS [No], a.PatientID, u.TcNo AS [Hasta TC], u.FullName AS [Hasta Adı],
                               d.FullName AS [Doktor], d.Specialty AS [Bölüm], a.AppointmentDate AS [Tarih], a.Status AS [Durum]
                        FROM Appointments a
                        INNER JOIN Users u ON a.PatientID = u.UserID
                        INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                        ORDER BY a.AppointmentDate DESC";
                    SqlDataAdapter daRandevu = new SqlDataAdapter(sqlRandevu, conn);
                    DataTable dtRandevu = new DataTable();
                    daRandevu.Fill(dtRandevu);
                    dgvRandevular.DataSource = dtRandevu;
                    if (dgvRandevular.Columns["PatientID"] != null)
                        dgvRandevular.Columns["PatientID"].Visible = false;

                    // Hastaları listele
                    string sqlHasta = "SELECT UserID, TcNo AS [TC Kimlik], FullName AS [Ad Soyad], BanEndDate AS [Ceza Bitiş Tarihi] FROM Users WHERE Role = 'Hasta'";
                    SqlDataAdapter daHasta = new SqlDataAdapter(sqlHasta, conn);
                    DataTable dtHasta = new DataTable();
                    daHasta.Fill(dtHasta);
                    dgvHastalar.DataSource = dtHasta;

                    cmbHastaSec.DisplayMember = "Ad Soyad";
                    cmbHastaSec.ValueMember = "UserID";
                    cmbHastaSec.DataSource = dtHasta.Copy();

                    // Doktorları ComboBox'a yükle
                    SqlDataAdapter daDoktor = new SqlDataAdapter("SELECT DoctorID, FullName + ' (' + Specialty + ')' AS DoktorBilgi FROM Doctors", conn);
                    DataTable dtDoktor = new DataTable();
                    daDoktor.Fill(dtDoktor);
                    cmbDoktorSec.DisplayMember = "DoktorBilgi";
                    cmbDoktorSec.ValueMember = "DoctorID";
                    cmbDoktorSec.DataSource = dtDoktor;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu:\n" + ex.Message);
            }
        }


        private void BtnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (cmbHastaSec.SelectedValue == null || cmbDoktorSec.SelectedValue == null)
            {
                MessageBox.Show("Lütfen hasta ve doktor seçin.");
                return;
            }

            DateTime randevuZamani = dtpTarihSec.Value.Date.Add(TimeSpan.Parse(cmbSaatSec.SelectedItem.ToString()));

            if (RandevuKurallari.GecmisZamanMi(randevuZamani, DateTime.Now))
            {
                MessageBox.Show("Geçmiş bir saat için randevu oluşturulamaz.");
                return;
            }

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                // Hastanın cezası var mı?
                SqlCommand cmdBan = new SqlCommand("SELECT BanEndDate FROM Users WHERE UserID=@pid", conn);
                cmdBan.Parameters.AddWithValue("@pid", cmbHastaSec.SelectedValue);
                object sonuc = cmdBan.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    DateTime cezaBitis = Convert.ToDateTime(sonuc);
                    if (RandevuKurallari.CezaAktifMi(cezaBitis, DateTime.Today))
                    {
                        MessageBox.Show("Bu hastanın " + cezaBitis.ToString("dd.MM.yyyy") + " tarihine kadar randevu alma cezası var, randevu oluşturulamaz.");
                        return;
                    }
                }

                // Doktorun o saatte başka randevusu var mı?
                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@tarih AND Status != 'İptal Edildi'", conn);
                cmdKontrol.Parameters.AddWithValue("@did", cmbDoktorSec.SelectedValue);
                cmdKontrol.Parameters.AddWithValue("@tarih", randevuZamani);

                if ((int)cmdKontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Seçilen doktorun bu tarih ve saatte zaten aktif bir randevusu var!");
                    return;
                }

                SqlCommand cmdEkle = new SqlCommand("INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status) VALUES (@pid, @did, @tarih, 'Aktif')", conn);
                cmdEkle.Parameters.AddWithValue("@pid", cmbHastaSec.SelectedValue);
                cmdEkle.Parameters.AddWithValue("@did", cmbDoktorSec.SelectedValue);
                cmdEkle.Parameters.AddWithValue("@tarih", randevuZamani);
                cmdEkle.ExecuteNonQuery();

                MessageBox.Show("Randevu başarıyla oluşturuldu.");
                VerileriYukle();
            }
        }
        private void BtnRandevuEkle_ClickEski(object sender, EventArgs e)
        {
            if (cmbHastaSec.SelectedValue == null || cmbDoktorSec.SelectedValue == null)
            {
                MessageBox.Show("Lütfen hasta ve doktor seçin.");
                return;
            }

            DateTime randevuZamani = dtpTarihSec.Value.Date.Add(TimeSpan.Parse(cmbSaatSec.SelectedItem.ToString()));

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                // Çakışma kontrolü
                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@tarih AND Status != 'İptal Edildi'", conn);
                cmdKontrol.Parameters.AddWithValue("@did", cmbDoktorSec.SelectedValue);
                cmdKontrol.Parameters.AddWithValue("@tarih", randevuZamani);

                if ((int)cmdKontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Seçilen doktorun bu tarih ve saatte zaten aktif bir randevusu var!");
                    return;
                }

                SqlCommand cmdEkle = new SqlCommand("INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status) VALUES (@pid, @did, @tarih, 'Aktif')", conn);
                cmdEkle.Parameters.AddWithValue("@pid", cmbHastaSec.SelectedValue);
                cmdEkle.Parameters.AddWithValue("@did", cmbDoktorSec.SelectedValue);
                cmdEkle.Parameters.AddWithValue("@tarih", randevuZamani);
                cmdEkle.ExecuteNonQuery();

                MessageBox.Show("Randevu başarıyla oluşturuldu.");
                VerileriYukle();
            }
        }

        private void RandevuDurumGuncelle(string yeniDurum, bool cezaUygula)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir randevu seçin.");
                return;
            }

            int randevuId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["No"].Value);
            int hastaId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["PatientID"].Value);

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Appointments SET Status=@durum WHERE AppointmentID=@id", conn);
                cmd.Parameters.AddWithValue("@durum", yeniDurum);
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.ExecuteNonQuery();

                if (cezaUygula)
                {
                    List<string> durumlar = new List<string>();
                    SqlCommand cmdGecmis = new SqlCommand("SELECT Status FROM Appointments WHERE PatientID=@pid AND Status IN ('Gelmedi', 'Tamamlandı') ORDER BY AppointmentDate DESC", conn);
                    cmdGecmis.Parameters.AddWithValue("@pid", hastaId);
                    using (SqlDataReader dr = cmdGecmis.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            durumlar.Add(dr.GetString(0));
                        }
                    }

                    if (RandevuKurallari.BanGerekliMi(durumlar))
                    {
                        SqlCommand cmdBan = new SqlCommand("UPDATE Users SET BanEndDate = DATEADD(DAY, 15, CAST(GETDATE() AS DATE)) WHERE UserID=@pid", conn);
                        cmdBan.Parameters.AddWithValue("@pid", hastaId);
                        cmdBan.ExecuteNonQuery();
                        MessageBox.Show("Hasta üst üste 3 randevuya gelmedi, 15 gün randevu alma cezası uygulandı.");
                    }
                    else
                    {
                        MessageBox.Show("Randevu 'Gelmedi' olarak işaretlendi. Üst üste 3 kez gelmeyen hastaya 15 gün ceza uygulanır.");
                    }
                }
                else
                {
                    MessageBox.Show("Randevu durumu güncellendi: " + yeniDurum);
                }
            }
            VerileriYukle();
        }
        private void RandevuDurumGuncelleEski(string yeniDurum, bool cezaUygula)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir randevu seçin.");
                return;
            }

            int randevuId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["No"].Value);
            int hastaId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["PatientID"].Value);

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Appointments SET Status=@durum WHERE AppointmentID=@id", conn);
                cmd.Parameters.AddWithValue("@durum", yeniDurum);
                cmd.Parameters.AddWithValue("@id", randevuId);
                cmd.ExecuteNonQuery();

                if (cezaUygula)
                {
                    SqlCommand cmdBan = new SqlCommand("UPDATE Users SET BanEndDate = DATEADD(DAY, 15, CAST(GETDATE() AS DATE)) WHERE UserID=@pid", conn);
                    cmdBan.Parameters.AddWithValue("@pid", hastaId);
                    cmdBan.ExecuteNonQuery();
                    MessageBox.Show("Randevu 'Gelmedi' olarak işaretlendi ve hastaya 15 gün randevu alma cezası uygulandı.");
                }
                else
                {
                    MessageBox.Show("Randevu durumu güncellendi: " + yeniDurum);
                }
            }
            VerileriYukle();
        }


        private void BtnSaatDegistir_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir randevu seçin.");
                return;
            }

            int randevuId = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells["No"].Value);
            string durum = dgvRandevular.SelectedRows[0].Cells["Durum"].Value.ToString();
            DateTime eskiZaman = Convert.ToDateTime(dgvRandevular.SelectedRows[0].Cells["Tarih"].Value);
            DateTime yeniZaman = dtpTarihSec.Value.Date.Add(TimeSpan.Parse(cmbSaatSec.SelectedItem.ToString()));

            string hata = RandevuKurallari.SaatDegistirmeHatasi(durum, eskiZaman, yeniZaman, DateTime.Now);
            if (hata != null)
            {
                MessageBox.Show(hata);
                return;
            }

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                // Bu randevunun doktorunu bul
                SqlCommand cmdDoktor = new SqlCommand("SELECT DoctorID FROM Appointments WHERE AppointmentID=@id", conn);
                cmdDoktor.Parameters.AddWithValue("@id", randevuId);
                int doktorId = Convert.ToInt32(cmdDoktor.ExecuteScalar());

                // Doktorun yeni saatte başka randevusu var mı?
                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@tarih AND Status != 'İptal Edildi' AND AppointmentID != @id", conn);
                cmdKontrol.Parameters.AddWithValue("@did", doktorId);
                cmdKontrol.Parameters.AddWithValue("@tarih", yeniZaman);
                cmdKontrol.Parameters.AddWithValue("@id", randevuId);

                if ((int)cmdKontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Doktorun seçilen yeni saatte zaten bir randevusu var!");
                    return;
                }

                SqlCommand cmdGuncelle = new SqlCommand("UPDATE Appointments SET AppointmentDate=@tarih WHERE AppointmentID=@id", conn);
                cmdGuncelle.Parameters.AddWithValue("@tarih", yeniZaman);
                cmdGuncelle.Parameters.AddWithValue("@id", randevuId);
                cmdGuncelle.ExecuteNonQuery();

                MessageBox.Show("Randevu saati güncellendi: " + yeniZaman.ToString("dd.MM.yyyy HH:mm"));
            }
            VerileriYukle();
        }
        private void BtnBanKaldir_Click(object sender, EventArgs e)
        {
            if (dgvHastalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir hasta seçin.");
                return;
            }

            int hastaId = Convert.ToInt32(dgvHastalar.SelectedRows[0].Cells["UserID"].Value);

            using (SqlConnection conn = SqlHelper.Baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Users SET BanEndDate = NULL WHERE UserID=@pid", conn);
                cmd.Parameters.AddWithValue("@pid", hastaId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Hastanın randevu alma cezası kaldırıldı.");
            VerileriYukle();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string rol = cmbYeniRol.SelectedItem.ToString();
            if (txtYeniTc.Text.Trim().Length != 11 || string.IsNullOrWhiteSpace(txtYeniAd.Text) || string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("TC 11 haneli olmalı, ad soyad ve şifre doldurulmalıdır.");
                return;
            }
            if (rol == "Doktor" && string.IsNullOrWhiteSpace(txtBrans.Text))
            {
                MessageBox.Show("Doktor kaydı için uzmanlık (branş) girmelisiniz.");
                return;
            }

            try
            {
                using (SqlConnection conn = SqlHelper.Baglan())
                {
                    string sqlUser = "INSERT INTO Users (TcNo, FullName, Password, Role) OUTPUT INSERTED.UserID VALUES (@tc, @ad, @sifre, @rol)";
                    SqlCommand cmdUser = new SqlCommand(sqlUser, conn);
                    cmdUser.Parameters.AddWithValue("@tc", txtYeniTc.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@ad", txtYeniAd.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@sifre", txtYeniSifre.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@rol", rol);

                    int yeniUserId = (int)cmdUser.ExecuteScalar();

                    if (rol == "Doktor")
                    {
                        SqlCommand cmdDoktor = new SqlCommand("INSERT INTO Doctors (UserID, FullName, Specialty) VALUES (@uid, @ad, @brans)", conn);
                        cmdDoktor.Parameters.AddWithValue("@uid", yeniUserId);
                        cmdDoktor.Parameters.AddWithValue("@ad", txtYeniAd.Text.Trim());
                        cmdDoktor.Parameters.AddWithValue("@brans", txtBrans.Text.Trim());
                        cmdDoktor.ExecuteNonQuery();
                    }

                    MessageBox.Show(rol + " kaydı başarıyla tamamlandı.");
                    txtYeniTc.Clear();
                    txtYeniAd.Clear();
                    txtYeniSifre.Clear();
                    txtBrans.Clear();
                    VerileriYukle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası (TC numarası zaten kayıtlı olabilir):\n" + ex.Message);
            }
        }
    }
}