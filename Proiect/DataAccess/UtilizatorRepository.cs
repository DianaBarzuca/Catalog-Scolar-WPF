using System.Collections.Generic;
using Proiect.Models;
using Microsoft.Data.SqlClient;

namespace Proiect.DataAccess
{
    public class UtilizatorRepository
    {
        // Instantiem clasa de conexiune pe care am creat-o anterior
        private readonly DbConnection _dbConnection = new DbConnection();

        // 1. Verifica Login (Folosită la pornire)
        public Utilizator? VerificaLogin(string username, string parola)
        {
            Utilizator? utilizatorGasit = null;

            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "SELECT Id, Username, Parola, Rol FROM Utilizatori WHERE Username = @user AND Parola = @parola";

                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@user", username);
                    comanda.Parameters.AddWithValue("@parola", parola);

                    conexiune.Open();

                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            utilizatorGasit = new Utilizator
                            {
                                Id = (int)reader["Id"],
                                Username = reader["Username"].ToString() ?? string.Empty,
                                Parola = reader["Parola"].ToString() ?? string.Empty,
                                Rol = reader["Rol"].ToString() ?? string.Empty
                            };
                        }
                    }
                }
            }

            return utilizatorGasit;
        }

        // 2. Pentru panoul Administratorului

        // Citește toți utilizatorii din baza de date
        public List<Utilizator> ObtineTotiUtilizatorii()
        {
            List<Utilizator> lista = new List<Utilizator>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "SELECT Id, Username, Parola, Rol FROM Utilizatori";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Utilizator
                            {
                                Id = (int)reader["Id"],
                                Username = reader["Username"].ToString() ?? string.Empty,
                                Parola = reader["Parola"].ToString() ?? string.Empty,
                                Rol = reader["Rol"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // Adaugă un utilizator nou
        public void AdaugaUtilizator(Utilizator u)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Utilizatori (Username, Parola, Rol) VALUES (@User, @Pass, @Rol)";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@User", u.Username);
                    cmd.Parameters.AddWithValue("@Pass", u.Parola);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Șterge un utilizator
        public void StergeUtilizator(int id)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Utilizatori WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}