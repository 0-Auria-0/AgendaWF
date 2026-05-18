using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using System.Data;

namespace AgendaWF
{
    public class DALAgenda
    {
        public static string path = Directory.GetCurrentDirectory() + "\\banco.sqlite";
        private static SQLiteConnection? sqliteConnection;

        private static SQLiteConnection GetDbConnection()
        {
            sqliteConnection = new SQLiteConnection("Data Source = " + path);
            sqliteConnection.Open();
            return sqliteConnection;
        }

        public static void CriarBancoSQlite()
        {
            try
            {
                if (File.Exists(path) == false)
                {
                    SQLiteConnection.CreateFile(path);
                }
            }
            catch
            {
                throw;
            }
        }

        public static void CriarTabelaSQlite()
        {
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))  
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Contatos (ID INTEGER PRIMARY KEY AUTOINCREMENT, Nome Varchar(200), Email Varchar(255))";
                    cmd.ExecuteNonQuery();
                }
            }
            catch(Exception ex)
            {
                throw ;
            }
        }

        public static DataTable GetContatos()
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable(); 
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "SELECT * FROM Contatos";
                    da = new SQLiteDataAdapter(cmd.CommandText, GetDbConnection());
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable GetContatos(string nome)
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "SELECT * FROM Contatos WHERE Nome like '%" + nome + "%'";
                    da = new SQLiteDataAdapter(cmd.CommandText, GetDbConnection());
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable GetContato(int id)
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "SELECT * FROM Contatos WHERE ID = " + id;
                    da = new SQLiteDataAdapter(cmd.CommandText, GetDbConnection());
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Add(Contato contato)
        {
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "INSERT INTO Contatos (Id, Nome, Email) VALUES (@Id, @Nome, @Email)";
                    cmd.Parameters.AddWithValue("@Id", contato.Id);
                    cmd.Parameters.AddWithValue("@Nome", contato.Nome);
                    cmd.Parameters.AddWithValue("@Email", contato.Email);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Update(Contato contato)
        {
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "UPDATE Contatos SET Nome = @Nome, Email = @Email WHERE ID = @Id";
                    cmd.Parameters.AddWithValue("@Id", contato.Id);
                    cmd.Parameters.AddWithValue("@Nome", contato.Nome);
                    cmd.Parameters.AddWithValue("@Email", contato.Email);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var cmd = (GetDbConnection().CreateCommand()))
                {
                    cmd.CommandText = "DELETE FROM Contatos WHERE ID = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
