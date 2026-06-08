using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Proiect.Models;

namespace Proiect.DataAccess
{
    public class ProfesorRepository
    {
        // ===================== CONEXIUNE BAZĂ DE DATE =====================
        private readonly DbConnection _dbConnection = new DbConnection();

        // ===================== CITIRE DATE (READ) =====================

        /// Extrage lista tuturor profesorilor. 
        /// Folosește INNER JOIN cu tabela de Utilizatori pentru a prelua și afișa contul de logare (Username) în interfața Adminului.
        public List<Profesor> ObtineTotiProfesorii()
        {
            List<Profesor> lista = new List<Profesor>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT p.Id, p.Nume, p.Prenume, p.IdUtilizator, u.Username
                    FROM Profesori p
                    INNER JOIN Utilizatori u ON p.IdUtilizator = u.Id
                    ORDER BY p.Nume, p.Prenume";

                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Profesor
                            {
                                Id = (int)reader["Id"],
                                Nume = reader["Nume"].ToString() ?? string.Empty,
                                Prenume = reader["Prenume"].ToString() ?? string.Empty,
                                IdUtilizator = (int)reader["IdUtilizator"],
                                UsernameAsociat = reader["Username"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }
            return lista;
        }

        /// Funcție de UX (User Experience): Caută numele real al persoanei pe baza username-ului tehnic.
        /// Ex: Transformă "prof1" în "Keanu Reeves" pentru a fi afișat frumos la logare.
        public string ObtineNumeCompletProfesor(string username)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = @"
                    SELECT p.Nume, p.Prenume 
                    FROM Profesori p 
                    INNER JOIN Utilizatori u ON p.IdUtilizator = u.Id 
                    WHERE u.Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nume = reader["Nume"].ToString() ?? string.Empty;
                            string prenume = reader["Prenume"].ToString() ?? string.Empty;
                            return $"{nume} {prenume}"; // Le lipim automat cu un spațiu între ele
                        }
                    }
                }
            }
            return username; // Fail-safe: Dacă asociarea nu există, afișează măcar username-ul
        }

        // ===================== MODIFICARE DATE (WRITE/DELETE) =====================

        /// Creează o nouă persoană fizică (Profesor) și o asociază unui cont de utilizator.
        public void AdaugaProfesor(Profesor prof)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Profesori (Nume, Prenume, IdUtilizator) VALUES (@Nume, @Prenume, @IdUtilizator)";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Nume", prof.Nume);
                    cmd.Parameters.AddWithValue("@Prenume", prof.Prenume);
                    cmd.Parameters.AddWithValue("@IdUtilizator", prof.IdUtilizator);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// Leagă un cont de profesor de o materie specifică (ex: "prof1" -> "Matematica")
        public void AsociazaMaterieProfesor(string usernameProfesor, string numeMaterie)
        {
            using (Microsoft.Data.SqlClient.SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO ProfesorMaterii (UsernameProfesor, NumeMaterie) VALUES (@Username, @Materie)";
                using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@Username", usernameProfesor);
                    cmd.Parameters.AddWithValue("@Materie", numeMaterie);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// Șterge asocierea unui profesor din baza de date. 
        public void StergeProfesor(int id)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Profesori WHERE Id = @Id";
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