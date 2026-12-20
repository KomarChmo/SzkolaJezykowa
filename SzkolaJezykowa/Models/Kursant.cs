
namespace SzkolaJezykowa.Models
{
    public class Kursant : Osoba
    {
        public int NumerKursanta { get; private set; }

        public Kursant(
            int numerKursanta,
            string imie,
            string nazwisko,
            string email)
            : base(imie, nazwisko, email)
        {
            ZmienNumerKursanta(numerKursanta);
        }

        public void ZmienNumerKursanta(int numerKursanta)
        {
            if (numerKursanta <= 0)
            {
                throw new ArgumentException(
                    "Nieprawidłowy numer kursanta."
                );
            }

            NumerKursanta = numerKursanta;
        }

        public override string PobierzOpis()
        {
            return $"Kursant: {Imie} {Nazwisko}, Email: {Email}";
        }
    }
}
