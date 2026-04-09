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
            using var connection = new SqliteConnection(App.Ustawienia.SciezkaDB);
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
                    LOGIN TEXT  NOT NULL ,
                    HashHaslo TEXT NOT NULL,
                    ROLA Text );
                CREATE UNIQUE INDEX IF NOT EXISTS idx_UZYTKOWNICY1 
                on UZYTKOWNICY(login);
                ";
                command.ExecuteNonQuery();


                // Dodanie konta admin przy pierwszym uruchomieniu
                string hashAdmin = HashHaslo("admin"); // domyślne hasło: admin


                command.CommandText = @"
                INSERT OR IGNORE INTO UZYTKOWNICY (LOGIN, HashHaslo, ROLA)
                VALUES ('admin', @hash, 'A');
                ";
                command.Parameters.AddWithValue("@hash", hashAdmin);
                command.ExecuteNonQuery();


                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS kontrahenci (
                kodkon integer not null,
                datazmiany text not null,
                nazwa test not null,
                adres text not null,
                nip text,
                regon text,
                pesel text,
                vat text,
                krs text   
                );
                CREATE UNIQUE INDEX IF NOT EXISTS idx_kontrahenci1
                ON kontrahenci(kodkon, datazmiany);
                ";
                command.ExecuteNonQuery();

                UstawWersje(connection, 1);
                wersja = 1;
            }
        }

        private static void UstawWersje(SqliteConnection connection, int wersja)
        {
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM WERSJA_BD;";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO WERSJA_BD (WERSJA) VALUES (@wersja);";
            cmd.Parameters.AddWithValue("@wersja", wersja);
            cmd.ExecuteNonQuery();
        }
        public static string HashHaslo(string haslo)
        {
            //using var sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(haslo);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}