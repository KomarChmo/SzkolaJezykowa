
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class LektorzyForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private TextBox textNumer;
        private TextBox textImie;
        private TextBox textNazwisko;
        private TextBox textEmail;
        private TextBox textSpecjalizacja;
        private TextBox textSzukaj;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;
        private Button buttonWyczysc;

        public LektorzyForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie lektorami";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(160, 17),
                Width = 220,
                ReadOnly = true,
                BackColor = Color.LightGray
            };

            Label labelNumer = new Label()
            {
                Text = "Numer lektora:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            textNumer = new TextBox()
            {
                Location = new Point(160, 57),
                Width = 220
            };

            Label labelImie = new Label()
            {
                Text = "Imię:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            textImie = new TextBox()
            {
                Location = new Point(160, 97),
                Width = 250
            };

            Label labelNazwisko = new Label()
            {
                Text = "Nazwisko:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            textNazwisko = new TextBox()
            {
                Location = new Point(160, 137),
                Width = 250
            };

            Label labelEmail = new Label()
            {
                Text = "Email:",
                Location = new Point(20, 180),
                AutoSize = true
            };

            textEmail = new TextBox()
            {
                Location = new Point(160, 177),
                Width = 250
            };

            Label labelSpecjalizacja = new Label()
            {
                Text = "Specjalizacja:",
                Location = new Point(20, 220),
                AutoSize = true
            };

            textSpecjalizacja = new TextBox()
            {
                Location = new Point(160, 217),
                Width = 250
            };

            buttonDodaj = new Button()
            {
                Text = "Dodaj",
                Location = new Point(20, 270),
                Width = 100
            };

            buttonEdytuj = new Button()
            {
                Text = "Edytuj",
                Location = new Point(130, 270),
                Width = 100
            };

            buttonUsun = new Button()
            {
                Text = "Usuń",
                Location = new Point(240, 270),
                Width = 100
            };

            buttonOdswiez = new Button()
            {
                Text = "Odśwież",
                Location = new Point(350, 270),
                Width = 100
            };

            buttonWyczysc = new Button()
            {
                Text = "Wyczyść",
                Location = new Point(460, 270),
                Width = 100
            };

            Label labelSzukaj = new Label()
            {
                Text = "Szukaj:",
                Location = new Point(20, 320),
                AutoSize = true
            };

            textSzukaj = new TextBox()
            {
                Location = new Point(160, 317),
                Width = 300
            };

            dataGridView = new DataGridView()
            {
                Location = new Point(20, 365),
                Size = new Size(940, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                labelId, textId,
                labelNumer, textNumer,
                labelImie, textImie,
                labelNazwisko, textNazwisko,
                labelEmail, textEmail,
                labelSpecjalizacja, textSpecjalizacja,
                buttonDodaj, buttonEdytuj,
                buttonUsun, buttonOdswiez,
                buttonWyczysc,
                labelSzukaj, textSzukaj,
                dataGridView
            });

            buttonDodaj.Click += ButtonDodaj_Click;
            buttonEdytuj.Click += ButtonEdytuj_Click;
            buttonUsun.Click += ButtonUsun_Click;

            buttonOdswiez.Click += (s, e) => OdswiezDane();
            buttonWyczysc.Click += (s, e) => WyczyscPola();

            textSzukaj.TextChanged += (s, e) => OdswiezDane();

            dataGridView.CellClick += DataGridView_CellClick;
        }

        private void OdswiezDane()
        {
            using (var db = new DatabaseContext())
            {
                string szukanaFraza = textSzukaj?.Text.Trim() ?? "";

                var zapytanie = db.Lektorzy
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(szukanaFraza))
                {
                    zapytanie = zapytanie.Where(l =>
                        l.Imie.Contains(szukanaFraza) ||
                        l.Nazwisko.Contains(szukanaFraza) ||
                        l.Email.Contains(szukanaFraza) ||
                        l.Specjalizacja.Contains(szukanaFraza) ||
                        l.NumerLektora.ToString().Contains(szukanaFraza));
                }

                dataGridView.DataSource = zapytanie
                    .OrderBy(l => l.Nazwisko)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out int numer,
            out string imie,
            out string nazwisko,
            out string email,
            out string specjalizacja)
        {
            numer = 0;
            imie = textImie.Text.Trim();
            nazwisko = textNazwisko.Text.Trim();
            email = textEmail.Text.Trim();
            specjalizacja = textSpecjalizacja.Text.Trim();

            if (!int.TryParse(textNumer.Text, out numer) || numer <= 0)
            {
                MessageBox.Show("Podaj poprawny numer lektora.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(imie) ||
                string.IsNullOrWhiteSpace(nazwisko))
            {
                MessageBox.Show("Podaj imię i nazwisko.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(email) ||
                !email.Contains("@") ||
                !email.Contains("."))
            {
                MessageBox.Show("Podaj poprawny adres email.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(specjalizacja))
            {
                MessageBox.Show("Podaj specjalizację lektora.");
                return false;
            }

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int numer,
                out string imie,
                out string nazwisko,
                out string email,
                out string specjalizacja))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Lektor lektor = new Lektor(
                        numer,
                        imie,
                        nazwisko,
                        email,
                        specjalizacja
                    );

                    db.Lektorzy.Add(lektor);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Lektor został dodany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się dodać lektora: " + ex.Message
                );
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Najpierw wybierz lektora z tabeli.");
                return;
            }

            if (!PobierzDane(
                out int numer,
                out string imie,
                out string nazwisko,
                out string email,
                out string specjalizacja))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Lektor lektor = db.Lektorzy
                        .FirstOrDefault(l => l.Id == id);

                    if (lektor == null)
                    {
                        MessageBox.Show("Nie znaleziono lektora.");
                        return;
                    }

                    lektor.ZmienNumerLektora(numer);
                    lektor.Imie = imie;
                    lektor.Nazwisko = nazwisko;
                    lektor.Email = email;
                    lektor.ZmienSpecjalizacje(specjalizacja);

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Dane lektora zostały zaktualizowane.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się edytować lektora: " + ex.Message
                );
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Wybierz lektora z tabeli.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tego lektora?",
                "Potwierdzenie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (wynik != DialogResult.Yes)
                return;

            try
            {
                using (var db = new DatabaseContext())
                {
                    Lektor lektor = db.Lektorzy
                        .FirstOrDefault(l => l.Id == id);

                    if (lektor == null)
                    {
                        MessageBox.Show("Nie znaleziono lektora.");
                        return;
                    }

                    db.Lektorzy.Remove(lektor);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Lektor został usunięty.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się usunąć lektora. " +
                    "Sprawdź, czy lektor nie prowadzi żadnej grupy.\n" +
                    ex.Message
                );
            }
        }

        private void DataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];

            textId.Text = row.Cells["Id"].Value?.ToString();
            textNumer.Text = row.Cells["NumerLektora"].Value?.ToString();
            textImie.Text = row.Cells["Imie"].Value?.ToString();
            textNazwisko.Text = row.Cells["Nazwisko"].Value?.ToString();
            textEmail.Text = row.Cells["Email"].Value?.ToString();
            textSpecjalizacja.Text = row.Cells["Specjalizacja"].Value?.ToString();
        }

        private void WyczyscPola()
        {
            textId.Clear();
            textNumer.Clear();
            textImie.Clear();
            textNazwisko.Clear();
            textEmail.Clear();
            textSpecjalizacja.Clear();
        }
    }
}
