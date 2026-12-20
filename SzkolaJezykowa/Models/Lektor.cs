
namespace SzkolaJezykowa.Models
{
    public class Lektor : Osoba
    {
        public int NumerLektora { get; private set; }

        public string Specjalizacja { get; private set; }

        public Lektor(
            int numerLektora,
            string imie,
            string nazwisko,
            string email,
            string specjalizacja)
            : base(imie, nazwisko, email)
        {
            ZmienNumerLektora(numerLektora);
            ZmienSpecjalizacje(specjalizacja);
        }

        public void ZmienNumerLektora(int numerLektora)
        {
            if (numerLektora <= 0)
            {
                throw new ArgumentException(
                    "Nieprawidłowy numer lektora."
                );
            }

            NumerLektora = numerLektora;
        }

        public void ZmienSpecjalizacje(string specjalizacja)
        {
            if (string.IsNullOrWhiteSpace(specjalizacja))
            {
                throw new ArgumentException(
                    "Specjalizacja nie może być pusta."
                );
            }

            Specjalizacja = specjalizacja;
        }

        public override string PobierzOpis()
        {
            return $"Lektor: {Imie} {Nazwisko}, Specjalizacja: {Specjalizacja}";
        }
    }
}
