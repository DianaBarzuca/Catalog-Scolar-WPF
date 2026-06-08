using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Proiect.Models;

namespace Proiect.DataAccess
{
    public class ClasaRepository
    {
        // ===================== CONEXIUNE BAZĂ DE DATE =====================
        private readonly DbConnection _dbConnection = new DbConnection();

        // ===================== OPERAȚIUNI CLASE =====================

        /// Extrage lista completă a claselor din baza de date.
        /// Mapează coloana 'NumeClasa' din SQL la proprietatea 'Nume' din C#.
        public List<Clasa> ObtineToateClasele()
        {
            List<Clasa> clase = new List<Clasa>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "SELECT Id, NumeClasa FROM Clase";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    conexiune.Open();
                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clase.Add(new Clasa
                            {
                                Id = (int)reader["Id"],
                                Nume = reader["NumeClasa"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }
            return clase;
        }

        /// Adaugă o clasă nouă în baza de date. 
        /// Folosește parametri (@NumeClasa) pentru a preveni vulnerabilitățile de tip SQL Injection.
        public void AdaugaClasa(Clasa clasa)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Clase (NumeClasa) VALUES (@NumeClasa)";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@NumeClasa", clasa.Nume);
                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// Șterge o clasă din sistem pe baza ID-ului unic.
        public void StergeClasa(int id)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Clase WHERE Id = @Id";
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