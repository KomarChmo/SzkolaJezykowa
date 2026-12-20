
namespace SzkolaJezykowa.Models
{
    public class Semestr
    {
        public int IdSemestru { get; private set; }
        public string Nazwa { get; set; }
        public DateTime DataRozpoczecia { get; set; }
        public DateTime DataZakonczenia { get; set; }

        public Semestr(int idSemestru, string nazwa,
            DateTime dataRozpoczecia, DateTime dataZakonczenia)
        {
            if (idSemestru <= 0)
                throw new ArgumentException("Nieprawidłowe ID semestru.");

            if (dataZakonczenia <= dataRozpoczecia)
                throw new ArgumentException("Nieprawidłowe daty semestru.");

            IdSemestru = idSemestru;
            Nazwa = nazwa;
            DataRozpoczecia = dataRozpoczecia;
            DataZakonczenia = dataZakonczenia;
        }
    }
}
