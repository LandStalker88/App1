using Microsoft.Data.Sqlite;
using System;
using System.Security.Cryptography;
using System.Text;

namespace App1.Baza
{
    public static class Konstruktor
    {
        public static void Init()
        {
            using var connection = new SqliteConnection("Data Source=baza.db");
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"
            CREATE TABLE IF NOT EXISTS WERSJA_BD (
                WERSJA INTEGER UNIQUE
            );";
            command.ExecuteNonQuery();

            command.CommandText = "SELECT WERSJA FROM WERSJA_BD LIMIT 1;";
            var wynik = command.ExecuteScalar();
            int wersja = wynik == null ? 0 : Convert.ToInt32(wynik);

            if (wersja < 1)
            {
                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS UZYTKOWNICY (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    LOGIN TEXT NOT NULL,
                    HashHaslo TEXT NOT NULL,
                    ROLA Text
                );";
                command.ExecuteNonQuery();
                command.CommandText = @"
                INSERT INTO UZYTKOWNICY (login, haslo, rola)
                VALUES ('admin', 'Admin@1', 'A'
                );";
                command.ExecuteNonQuery();


                UstawWersje(connection, 1);
                wersja = 1;
            }
        }

        private static void UstawWersje(SqliteConnection connection, int wersja)
        {
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM WERSZA_BD;";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO WERSZA_BD (WERSZA) VALUES (@wersja);";
            cmd.Parameters.AddWithValue("@wersja", wersja);
            cmd.ExecuteNonQuery();
        }
        public static string HashHaslo(string haslo)
        {
            using var sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(haslo);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}