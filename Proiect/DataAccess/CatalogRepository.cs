using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Proiect.Models;

namespace Proiect.DataAccess
{
    public class CatalogRepository
    {
        // ===================== CONEXIUNE BAZĂ DE DATE =====================
        private readonly DbConnection _dbConnection = new DbConnection();

        // ===================== MODUL: NOTE =====================

        /// Extrage toate notele unui elev. 
        /// Folosește LEFT JOIN pentru a traduce IdMaterie în numele real al materiei.
        public List<Nota> ObtineNoteElev(int elevId)
        {
            List<Nota> note = new List<Nota>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT n.Id, n.ElevId, n.IdMaterie, n.Valoare, n.DataAcordarii, m.NumeMaterie 
                    FROM Note n
                    LEFT JOIN Materii m ON n.IdMaterie = m.Id
                    WHERE n.ElevId = @ElevId";

                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@ElevId", elevId);
                    conexiune.Open();

                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            note.Add(new Nota
                            {
                                Id = (int)reader["Id"],
                                IdElev = (int)reader["ElevId"],
                                IdMaterie = (int)reader["IdMaterie"],
                                Valoare = (int)reader["Valoare"],

                                // Protecție împotriva valorilor NULL din baza de date
                                DataNota = reader["DataAcordarii"] != DBNull.Value ? (DateTime)reader["DataAcordarii"] : DateTime.Now,
                                NumeMaterie = reader["NumeMaterie"] != DBNull.Value ? reader["NumeMaterie"].ToString()! : "Necunoscut"
                            });
                        }
                    }
                }
            }
            return note;
        }

        /// Adaugă o notă nouă. Folosește parametri (@) pentru a preveni SQL Injection.
        public void AdaugaNota(Nota nota)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Note (ElevId, IdMaterie, Valoare, DataAcordarii) VALUES (@ElevId, @IdMaterie, @Valoare, @DataAcordarii)";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@ElevId", nota.IdElev);
                    comanda.Parameters.AddWithValue("@IdMaterie", nota.IdMaterie);
                    comanda.Parameters.AddWithValue("@Valoare", nota.Valoare);
                    comanda.Parameters.AddWithValue("@DataAcordarii", nota.DataNota);

                    conexiune.Open();
                    comanda.ExecuteNonQuery();
                }
            }
        }

        /// Șterge o notă din catalog pe baza ID-ului său unic.
        public void StergeNota(int idNota)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Note WHERE Id = @Id";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@Id", idNota);
                    conexiune.Open();
                    comanda.ExecuteNonQuery();
                }
            }
        }

        // ===================== MODUL: ABSENȚE =====================

        /// Extrage istoricul absențelor unui elev.
        public List<Absenta> ObtineAbsenteElev(int elevId)
        {
            List<Absenta> absente = new List<Absenta>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT a.Id, a.ElevId, a.IdMaterie, a.DataAbsentei, a.Motivata, m.NumeMaterie 
                    FROM Absente a
                    LEFT JOIN Materii m ON a.IdMaterie = m.Id
                    WHERE a.ElevId = @ElevId";

                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@ElevId", elevId);
                    conexiune.Open();

                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            absente.Add(new Absenta
                            {
                                Id = (int)reader["Id"],
                                IdElev = (int)reader["ElevId"],
                                IdMaterie = (int)reader["IdMaterie"],

                                // Mapare date din SQL în modelul C#
                                DataAbsenta = reader["DataAbsentei"] != DBNull.Value ? (DateTime)reader["DataAbsentei"] : DateTime.Now,
                                Motivata = reader["Motivata"] != DBNull.Value && (bool)reader["Motivata"],
                                NumeMaterie = reader["NumeMaterie"] != DBNull.Value ? reader["NumeMaterie"].ToString()! : "Necunoscut"
                            });
                        }
                    }
                }
            }
            return absente;
        }

        /// Înregistrează o absență nouă (implicit este setată ca nemotivată = 0).
        public void AdaugaAbsenta(Absenta absenta)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Absente (ElevId, IdMaterie, DataAbsentei, Motivata) VALUES (@ElevId, @IdMaterie, @DataAbsentei, 0)";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@ElevId", absenta.IdElev);
                    comanda.Parameters.AddWithValue("@IdMaterie", absenta.IdMaterie);
                    comanda.Parameters.AddWithValue("@DataAbsentei", absenta.DataAbsenta);

                    conexiune.Open();
                    comanda.ExecuteNonQuery();
                }
            }
        }

        /// Schimbă statusul unei absențe în "Motivată" (Bit 1 în baza de date).
        public void MotiveazaAbsenta(int idAbsenta)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "UPDATE Absente SET Motivata = 1 WHERE Id = @Id";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@Id", idAbsenta);
                    conexiune.Open();
                    comanda.ExecuteNonQuery();
                }
            }
        }

        /// Șterge o absență introdusă din greșeală.
        public void StergeAbsenta(int idAbsenta)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Absente WHERE Id = @Id";
                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@Id", idAbsenta);
                    conexiune.Open();
                    comanda.ExecuteNonQuery();
                }
            }
        }

        // ===================== SECURITATE PROFESORI =====================

        /// Extrage doar materiile pe care un profesor are voie să le vadă/modifice.
        public List<string> ObtineMateriiProfesor(string usernameProfesor)
        {
            List<string> materii = new List<string>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "SELECT NumeMaterie FROM ProfesorMaterii WHERE UsernameProfesor = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Username", usernameProfesor);
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            materii.Add(reader["NumeMaterie"].ToString() ?? "");
                        }
                    }
                }
            }
            return materii;
        }
    }
}