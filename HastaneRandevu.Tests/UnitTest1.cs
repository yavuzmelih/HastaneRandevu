using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HastaneRandevu;

namespace HastaneRandevu.Tests
{
    [TestClass]
    public class RandevuKurallariTests
    {
        private readonly DateTime bugun = new DateTime(2026, 12, 8);
        private readonly DateTime simdi = new DateTime(2026, 12, 8, 10, 0, 0);

        // ---------- Ceza kontrolü ----------
        [TestMethod]
        public void Ceza_BitisNull_CezaYok()
        {
            Assert.IsFalse(RandevuKurallari.CezaAktifMi(null, bugun));
        }

        [TestMethod]
        public void Ceza_BitisGecmis_CezaYok()
        {
            Assert.IsFalse(RandevuKurallari.CezaAktifMi(new DateTime(2026, 12, 1), bugun));
        }

        [TestMethod]
        public void Ceza_BitisGelecek_CezaVar()
        {
            Assert.IsTrue(RandevuKurallari.CezaAktifMi(new DateTime(2026, 12, 20), bugun));
        }

        [TestMethod]
        public void Ceza_BitisBugun_CezaVar_SinirDurumu()
        {
            Assert.IsTrue(RandevuKurallari.CezaAktifMi(bugun, bugun));
        }

        // ---------- Geçmiş zaman ----------
        [TestMethod]
        public void Zaman_Gelecek_Gecerli()
        {
            Assert.IsFalse(RandevuKurallari.GecmisZamanMi(new DateTime(2026, 12, 8, 14, 0, 0), simdi));
        }

        [TestMethod]
        public void Zaman_Gecmis_Reddedilir()
        {
            Assert.IsTrue(RandevuKurallari.GecmisZamanMi(new DateTime(2026, 12, 8, 9, 0, 0), simdi));
        }

        [TestMethod]
        public void Zaman_TamSimdi_Reddedilir_SinirDurumu()
        {
            Assert.IsTrue(RandevuKurallari.GecmisZamanMi(simdi, simdi));
        }

        // ---------- Randevu iptali ----------
        [TestMethod]
        public void Iptal_AktifVeGelecek_Yapilabilir()
        {
            Assert.IsNull(RandevuKurallari.IptalHatasi("Aktif", new DateTime(2026, 12, 10, 9, 0, 0), simdi));
        }

        [TestMethod]
        public void Iptal_ZatenIptalEdilmis_Reddedilir()
        {
            Assert.IsNotNull(RandevuKurallari.IptalHatasi("İptal Edildi", new DateTime(2026, 12, 10, 9, 0, 0), simdi));
        }

        [TestMethod]
        public void Iptal_TarihiGecmis_Reddedilir()
        {
            Assert.IsNotNull(RandevuKurallari.IptalHatasi("Aktif", new DateTime(2026, 12, 7, 9, 0, 0), simdi));
        }

        // ---------- Üst üste 3 kez gelmeme (ban) ----------
        [TestMethod]
        public void Ban_BosListe_BanYok()
        {
            Assert.IsFalse(RandevuKurallari.BanGerekliMi(new List<string>()));
        }

        [TestMethod]
        public void Ban_IkiGelmeme_BanYok()
        {
            var durumlar = new List<string> { "Gelmedi", "Gelmedi" };
            Assert.IsFalse(RandevuKurallari.BanGerekliMi(durumlar));
        }

        [TestMethod]
        public void Ban_UcGelmeme_BanVar_SinirDurumu()
        {
            var durumlar = new List<string> { "Gelmedi", "Gelmedi", "Gelmedi" };
            Assert.IsTrue(RandevuKurallari.BanGerekliMi(durumlar));
        }

        [TestMethod]
        public void Ban_ArayaGelisGirdi_SayacSifirlanir_BanYok()
        {
            var durumlar = new List<string> { "Gelmedi", "Gelmedi", "Tamamlandı", "Gelmedi" };
            Assert.IsFalse(RandevuKurallari.BanGerekliMi(durumlar));
        }

        // ---------- Saat değiştirme ----------
        [TestMethod]
        public void Saat_AktifVeGelecek_Degistirilebilir()
        {
            var eski = new DateTime(2026, 12, 9, 10, 0, 0);
            var yeni = new DateTime(2026, 12, 9, 11, 0, 0);
            Assert.IsNull(RandevuKurallari.SaatDegistirmeHatasi("Aktif", eski, yeni, simdi));
        }

        [TestMethod]
        public void Saat_AktifDegil_Reddedilir()
        {
            var eski = new DateTime(2026, 12, 9, 10, 0, 0);
            var yeni = new DateTime(2026, 12, 9, 11, 0, 0);
            Assert.IsNotNull(RandevuKurallari.SaatDegistirmeHatasi("Tamamlandı", eski, yeni, simdi));
        }

        [TestMethod]
        public void Saat_EskiRandevuGecmis_Reddedilir()
        {
            var eski = new DateTime(2026, 12, 7, 10, 0, 0);
            var yeni = new DateTime(2026, 12, 9, 11, 0, 0);
            Assert.IsNotNull(RandevuKurallari.SaatDegistirmeHatasi("Aktif", eski, yeni, simdi));
        }

        [TestMethod]
        public void Saat_YeniZamanGecmis_Reddedilir()
        {
            var eski = new DateTime(2026, 12, 9, 10, 0, 0);
            var yeni = new DateTime(2026, 12, 8, 9, 0, 0);
            Assert.IsNotNull(RandevuKurallari.SaatDegistirmeHatasi("Aktif", eski, yeni, simdi));
        }

        [TestMethod]
        public void Saat_AyniZaman_Reddedilir()
        {
            var eski = new DateTime(2026, 12, 9, 10, 0, 0);
            Assert.IsNotNull(RandevuKurallari.SaatDegistirmeHatasi("Aktif", eski, eski, simdi));
        }
    }
}