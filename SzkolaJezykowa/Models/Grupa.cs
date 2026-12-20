
namespace SzkolaJezykowa.Models
{
    public class Grupa
    {
        public int IdGrupy { get; private set; }
        public string Nazwa { get; set; }
        public int IdKursu { get; set; }
        public int IdLektora { get; set; }
        public int IdSemestru { get; set; }
        public int LimitMiejsc { get; set; }

        public Grupa(int idGrupy, string nazwa, int idKursu,
            int idLektora, int idSemestru, int limitMiejsc)
        {
            if (idGrupy <= 0 || idKursu <= 0 ||
                idLektora <= 0 || idSemestru <= 0)
                throw new ArgumentException("Nieprawidłowe ID.");

            if (limitMiejsc <= 0)
                throw new ArgumentException("Limit miejsc musi być większy od zera.");

            IdGrupy = idGrupy;
            Nazwa = nazwa;
            IdKursu = idKursu;
            IdLektora = idLektora;
            IdSemestru = idSemestru;
            LimitMiejsc = limitMiejsc;
        }
    }
}
