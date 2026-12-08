using System;
using System.Data.SqlClient;

namespace HastaneRandevu
{
    class SqlHelper
    {
        public static string baglantiCumlesi = @"Data Source=.\SQLEXPRESS;Initial Catalog=HastaneRandevuDB;Integrated Security=True";
        public static int aktifKullaniciId;
        public static string aktifAdSoyad;

        public static SqlConnection Baglan()
        {
            SqlConnection conn = new SqlConnection(baglantiCumlesi);
            conn.Open();
            return conn;
        }
    }
}