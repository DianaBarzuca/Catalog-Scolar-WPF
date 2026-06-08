using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Proiect.Models;

namespace Proiect.DataAccess
{
    public class ElevRepository
    {
        // ===================== CONEXIUNE BAZĂ DE DATE =====================
        private readonly DbConnection _dbConnection = new DbConnection();

        // ===================== CITIRE DATE (READ) =====================

        /// Extrage lista completă a elevilor înmatriculați în școală.
        /// Folosită în Dashboard-ul de Administrator.
        public List<Elev> ObtineTotiElevii()
        {
            List<Elev> lista = new List<Elev>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                // Facem un JOIN cu tabela Clase ca să afișăm direct "10 A", nu doar ID-ul clasei
                string query = @"
                    SELECT e.Id, e.Nume, e.Prenume, e.IdClasa, e.IdUtilizator, c.NumeClasa 
                    FROM Elevi e
                    LEFT JOIN Clase c ON e.IdClasa = c.Id";

                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Elev
                            {
                                Id = (int)reader["Id"],
                                Nume = reader["Nume"].ToString() ?? "",
                                Prenume = reader["Prenume"].ToString() ?? "",
                                IdClasa = reader["IdClasa"] != DBNull.Value ? (int)reader["IdClasa"] : 0,
                                IdUtilizator = reader["IdUtilizator"] != DBNull.Value ? (int)reader["IdUtilizator"] : 0,
                                NumeClasa = reader["NumeClasa"] != DBNull.Value ? reader["NumeClasa"].ToString()! : "Nerepartizat"
                            });
                        }
                    }
                }
            }
            return lista;
        }

        /// Extrage doar elevii care aparțin de o anumită clasă.
        /// Folosită în Dashboard-ul Profesorului pentru a afișa catalogul.
        public List<Elev> ObtineEleviiDinClasa(int idClasa)
        {
            List<Elev> listaElevi = new List<Elev>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT e.Id, e.Nume, e.Prenume, e.IdClasa, e.IdUtilizator, c.NumeClasa 
                    FROM Elevi e
                    LEFT JOIN Clase c ON e.IdClasa = c.Id
                    WHERE e.IdClasa = @IdClasa";

                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@IdClasa", idClasa);
                    conexiune.Open();

                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaElevi.Add(new Elev
                            {
                                Id = (int)reader["Id"],
                                Nume = reader["Nume"].ToString() ?? string.Empty,
                                Prenume = reader["Prenume"].ToString() ?? string.Empty,
                                IdClasa = reader["IdClasa"] != DBNull.Value ? (int)reader["IdClasa"] : 0,
                                IdUtilizator = reader["IdUtilizator"] != DBNull.Value ? (int)reader["IdUtilizator"] : 0,
                                NumeClasa = reader["NumeClasa"] != DBNull.Value ? reader["NumeClasa"].ToString()! : "Nerepartizat"
                            });
                        }
                    }
                }
            }
            return listaElevi;
        }

        /// Găsește profilul fizic al elevului (numele real și clasa) pe baza contului de logare.
        /// Folosită în secunda în care un Elev se loghează cu succes.
        public Elev? ObtineElevDupaIdUtilizator(int idUtilizator)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT e.Id, e.Nume, e.Prenume, e.IdClasa, e.IdUtilizator, c.NumeClasa 
                    FROM Elevi e
                    LEFT JOIN Clase c ON e.IdClasa = c.Id
                    WHERE e.IdUtilizator = @IdUtilizator";

                using (SqlCommand comanda = new SqlCommand(query, conexiune))
                {
                    comanda.Parameters.AddWithValue("@IdUtilizator", idUtilizator);
                    conexiune.Open();

                    using (SqlDataReader reader = comanda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Elev
                            {
                                Id = (int)reader["Id"],
                                Nume = reader["Nume"].ToString() ?? string.Empty,
                                Prenume = reader["Prenume"].ToString() ?? string.Empty,
                                IdClasa = reader["IdClasa"] != DBNull.Value ? (int)reader["IdClasa"] : 0,
                                IdUtilizator = (int)reader["IdUtilizator"],
                                NumeClasa = reader["NumeClasa"] != DBNull.Value ? reader["NumeClasa"].ToString()! : "Nerepartizat"
                            };
                        }
                    }
                }
            }
            return null; // Nu s-a găsit nicio persoană asociată acestui cont
        }

        // ===================== MODIFICARE DATE (WRITE/DELETE) =====================

        /// Înmatriculează un elev nou și îl asociază unei clase și unui cont de utilizator.
        public void AdaugaElev(Elev elev)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Elevi (Nume, Prenume, IdClasa, IdUtilizator) VALUES (@Nume, @Prenume, @IdClasa, @IdUtilizator)";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Nume", elev.Nume);
                    cmd.Parameters.AddWithValue("@Prenume", elev.Prenume);
                    cmd.Parameters.AddWithValue("@IdClasa", elev.IdClasa);
                    cmd.Parameters.AddWithValue("@IdUtilizator", elev.IdUtilizator);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// Șterge definitiv un elev din baza de date.
        /// Notă: Dacă există reguli CASCADE DELETE în SQL, se vor șterge automat și notele/absențele lui.
        public void StergeElev(int id)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Elevi WHERE Id = @Id";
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