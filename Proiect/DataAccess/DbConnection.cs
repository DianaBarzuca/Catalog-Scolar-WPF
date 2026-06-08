using Microsoft.Data.SqlClient;

namespace Proiect.DataAccess
{
    public class DbConnection
    {
        // ===================== ȘIR DE CONEXIUNE (CONNECTION STRING) =====================

        /// Punctul central care leagă aplicația de baza de date SQL Server.
        private readonly string connectionString = @"Server=localhost\SQLEXPRESS;Database=CatalogScolar;Trusted_Connection=True;TrustServerCertificate=True;";

        // ===================== GENERARE CONEXIUNE =====================

        /// Generează și returnează o nouă conexiune către SQL Server.
        /// Este apelată de absolut toate clasele "Repository" ori de câte ori trebuie să citească sau să scrie date.
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}