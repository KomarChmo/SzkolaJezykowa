
namespace SzkolaJezykowa.Models
{
    public class Platnosc
    {
        public int IdPlatnosci { get; private set; }
        public int IdKursanta { get; set; }
        public int IdSemestru { get; set; }
        public decimal Kwota { get; set; }
        public DateTime DataPlatnosci { get; set; }
        public string MetodaPlatnosci { get; set; }

        public Platnosc(int idPlatnosci, int idKursanta,
            int idSemestru, decimal kwota,
            DateTime dataPlatnosci, string metodaPlatnosci)
        {
            if (idPlatnosci <= 0 || idKursanta <= 0 || idSemestru <= 0)
                throw new ArgumentException("Nieprawidłowe ID.");

            if (kwota <= 0)
                throw new ArgumentException("Kwota musi być większa od zera.");

            IdPlatnosci = idPlatnosci;
            IdKursanta = idKursanta;
            IdSemestru = idSemestru;
            Kwota = kwota;
            DataPlatnosci = dataPlatnosci;
            MetodaPlatnosci = metodaPlatnosci;
        }
    }
}
