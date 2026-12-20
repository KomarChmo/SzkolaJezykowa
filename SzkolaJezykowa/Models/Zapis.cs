
namespace SzkolaJezykowa.Models
{
    public class Zapis
    {
        public int IdZapisu { get; private set; }
        public int IdKursanta { get; set; }
        public int IdGrupy { get; set; }
        public DateTime DataZapisu { get; set; }
        public bool Aktywny { get; set; }

        public Zapis(int idZapisu, int idKursanta,
            int idGrupy, DateTime dataZapisu)
        {
            if (idZapisu <= 0 || idKursanta <= 0 || idGrupy <= 0)
                throw new ArgumentException("Nieprawidłowe ID.");

            IdZapisu = idZapisu;
            IdKursanta = idKursanta;
            IdGrupy = idGrupy;
            DataZapisu = dataZapisu;
            Aktywny = true;
        }
    }
}
