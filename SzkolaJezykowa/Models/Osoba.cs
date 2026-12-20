
namespace SzkolaJezykowa.Models
{
    public abstract class Osoba
    {
        public int Id { get; private set; }

        private string _imie = string.Empty;
        private string _nazwisko = string.Empty;
        private string _email = string.Empty;

        public string Imie
        {
            get { return _imie; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Imie nie może być puste.");

                _imie = value;
            }
        }

        public string Nazwisko
        {
            get { return _nazwisko; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwisko nie może być puste.");

                _nazwisko = value;
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email nie może być pusty.");

                _email = value;
            }
        }

        protected Osoba(string imie, string nazwisko, string email)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Email = email;
        }

        public abstract string PobierzOpis();
    }
}
