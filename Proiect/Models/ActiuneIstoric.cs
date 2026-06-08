using System;

namespace Proiect.Models
{
    /// Este o clasă de tip Read-Only, folosită strict pentru a afișa datele în tabelul Administratorului.
    public class ActiuneIstoric
    {
        // ===================== PROPRIETĂȚI PUBLICE =====================

        public int Id { get; set; }

        /// Data și ora exactă la care s-a efectuat acțiunea.
        public DateTime DataTimp { get; set; }

        /// Cine a făcut modificarea (ex: "Administrator", "Profesor").
        public string RolUtilizator { get; set; } = string.Empty;

        /// Descrierea a ceea ce s-a întâmplat (ex: "A șters clasa 12 A").
        public string Actiune { get; set; } = string.Empty;
    }
}