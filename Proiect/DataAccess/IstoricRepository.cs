using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Proiect.Models;

namespace Proiect.DataAccess
{
    public class IstoricRepository
    {
        // ===================== CONEXIUNE BAZĂ DE DATE =====================
        private readonly DbConnection _dbConnection = new DbConnection();

        // ===================== ÎNREGISTRARE (WRITE) =====================

        /// Salvează o acțiune nouă în "Audit Log" (Istoric).
        /// Folosită pentru trasabilitate (ex: știm exact când a fost șters un elev sau a fost creat un cont).
        public void AdaugaActiune(string rol, string actiune)
        {
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO IstoricLog (DataTimp, RolUtilizator, Actiune) VALUES (@Data, @Rol, @Actiune)";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    // Preia automat data și ora curentă din sistemul pe care rulează aplicația
                    cmd.Parameters.AddWithValue("@Data", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Rol", rol);
                    cmd.Parameters.AddWithValue("@Actiune", actiune);

                    conexiune.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===================== CITIRE (READ) =====================

        /// Extrage tot istoricul acțiunilor pentru a fi afișat în panoul Administratorului.
        /// Este sortat DESC (descrescător) pentru ca acțiunile noi să apară întotdeauna sus.
        public List<ActiuneIstoric> ObtineIstoric()
        {
            List<ActiuneIstoric> lista = new List<ActiuneIstoric>();
            using (SqlConnection conexiune = _dbConnection.GetConnection())
            {
                string query = "SELECT Id, DataTimp, RolUtilizator, Actiune FROM IstoricLog ORDER BY DataTimp DESC";
                using (SqlCommand cmd = new SqlCommand(query, conexiune))
                {
                    conexiune.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ActiuneIstoric
                            {
                                Id = (int)reader["Id"],
                                DataTimp = (DateTime)reader["DataTimp"],
                                RolUtilizator = reader["RolUtilizator"].ToString() ?? string.Empty,
                                Actiune = reader["Actiune"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}