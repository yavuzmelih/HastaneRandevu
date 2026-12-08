using System;
using System.Collections.Generic;

namespace HastaneRandevu
{
    public static class RandevuKurallari
    {
        public static bool CezaAktifMi(DateTime? banBitis, DateTime bugun)
        {
            return banBitis.HasValue && banBitis.Value.Date >= bugun.Date;
        }

        public static bool GecmisZamanMi(DateTime secilenZaman, DateTime simdi)
        {
            return secilenZaman <= simdi;
        }

        public static string IptalHatasi(string durum, DateTime randevuTarihi, DateTime simdi)
        {
            if (durum != "Aktif")
                return "Sadece 'Aktif' durumdaki randevular iptal edilebilir.";
            if (randevuTarihi <= simdi)
                return "Tarihi geçmiş randevular iptal edilemez.";
            return null;
        }

        // Liste en yeniden eskiye sıralı olmalı (en yeni randevu en başta)
        public static bool BanGerekliMi(List<string> durumlar)
        {
            if (durumlar == null || durumlar.Count < 3)
                return false;

            for (int i = 0; i < 3; i++)
            {
                if (durumlar[i] != "Gelmedi")
                    return false;
            }
            return true;
        }

        // null dönerse saat değiştirilebilir, değilse hata mesajı döner
        public static string SaatDegistirmeHatasi(string durum, DateTime eskiZaman, DateTime yeniZaman, DateTime simdi)
        {
            if (durum != "Aktif")
                return "Sadece 'Aktif' durumdaki randevuların saati değiştirilebilir.";
            if (eskiZaman <= simdi)
                return "Tarihi geçmiş randevunun saati değiştirilemez.";
            if (yeniZaman <= simdi)
                return "Yeni tarih ve saat geçmişte olamaz.";
            if (yeniZaman == eskiZaman)
                return "Yeni tarih ve saat mevcut randevuyla aynı.";
            return null;
        }
    }
}