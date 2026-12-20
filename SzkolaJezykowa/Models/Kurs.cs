
namespace SzkolaJezykowa.Models
{
    public class Kurs
    {
        public int IdKursu { get; private set; }

        public string Nazwa { get; set; }

        public string Jezyk { get; set; }

        public string Poziom { get; set; }

        public decimal CenaSemestru { get; set; }

        // Konstruktor używany przy dodawaniu nowego kursu
        public Kurs(
            string nazwa,
            string jezyk,
            string poziom,
            decimal cenaSemestru)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa kursu nie może być pusta.");

            if (string.IsNullOrWhiteSpace(jezyk))
                throw new ArgumentException("Język nie może być pusty.");

            if (string.IsNullOrWhiteSpace(poziom))
                throw new ArgumentException("Poziom nie może być pusty.");

            if (cenaSemestru <= 0)
                throw new ArgumentException("Cena musi być większa od zera.");

            Nazwa = nazwa;
            Jezyk = jezyk;
            Poziom = poziom;
            CenaSemestru = cenaSemestru;
        }

        // Konstruktor zachowany dla istniejących danych początkowych
        public Kurs(
            int idKursu,
            string nazwa,
            string jezyk,
            string poziom,
            decimal cenaSemestru)
            : this(nazwa, jezyk, poziom, cenaSemestru)
        {
            if (idKursu <= 0)
                throw new ArgumentException("Nieprawidłowe ID kursu.");

            IdKursu = idKursu;
        }
    }
}
