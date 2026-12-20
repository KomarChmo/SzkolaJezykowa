
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class KursanciForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private TextBox textNumer;
        private TextBox textImie;
        private TextBox textNazwisko;
        private TextBox textEmail;
        private TextBox textSzukaj;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;
        private Button buttonWyczysc;

        public KursanciForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie kursantami";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(150, 17),
                Width = 200,
                ReadOnly = true,
                BackColor = Color.LightGray
            };

            Label labelNumer = new Label()
            {
                Text = "Numer kursanta:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            textNumer = new TextBox()
            {
                Location = new Point(150, 57),
                Width = 200
            };

            Label labelImie = new Label()
            {
                Text = "Imię:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            textImie = new TextBox()
            {
                Location = new Point(150, 97),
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
                Location = new Point(150, 137),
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
                Location = new Point(150, 177),
                Width = 250
            };

            buttonDodaj = new Button()
            {
                Text = "Dodaj",
                Location = new Point(20, 230),
                Width = 100
            };

            buttonEdytuj = new Button()
            {
                Text = "Edytuj",
                Location = new Point(130, 230),
                Width = 100
            };

            buttonUsun = new Button()
            {
                Text = "Usuń",
                Location = new Point(240, 230),
                Width = 100
            };

            buttonOdswiez = new Button()
            {
                Text = "Odśwież",
                Location = new Point(350, 230),
                Width = 100
            };

            buttonWyczysc = new Button()
            {
                Text = "Wyczyść",
                Location = new Point(460, 230),
                Width = 100
            };

            Label labelSzukaj = new Label()
            {
                Text = "Szukaj:",
                Location = new Point(20, 285),
                AutoSize = true
            };

            textSzukaj = new TextBox()
            {
                Location = new Point(150, 282),
                Width = 300
            };

            dataGridView = new DataGridView()
            {
                Location = new Point(20, 330),
                Size = new Size(940, 280),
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

                var zapytanie = db.Kursanci
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(szukanaFraza))
                {
                    zapytanie = zapytanie.Where(k =>
                        k.Imie.Contains(szukanaFraza) ||
                        k.Nazwisko.Contains(szukanaFraza) ||
                        k.Email.Contains(szukanaFraza) ||
                        k.NumerKursanta.ToString().Contains(szukanaFraza));
                }

                dataGridView.DataSource = zapytanie
                    .OrderBy(k => k.Nazwisko)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out int numer,
            out string imie,
            out string nazwisko,
            out string email)
        {
            numer = 0;
            imie = textImie.Text.Trim();
            nazwisko = textNazwisko.Text.Trim();
            email = textEmail.Text.Trim();

            if (!int.TryParse(textNumer.Text, out numer) || numer <= 0)
            {
                MessageBox.Show("Podaj poprawny numer kursanta.");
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

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int numer,
                out string imie,
                out string nazwisko,
                out string email))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Kursant kursant = new Kursant(
                        numer,
                        imie,
                        nazwisko,
                        email
                    );

                    db.Kursanci.Add(kursant);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Kursant został dodany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się dodać kursanta: " + ex.Message
                );
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Najpierw wybierz kursanta z tabeli.");
                return;
            }

            if (!PobierzDane(
                out int numer,
                out string imie,
                out string nazwisko,
                out string email))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Kursant kursant = db.Kursanci
                        .FirstOrDefault(k => k.Id == id);

                    if (kursant == null)
                    {
                        MessageBox.Show("Nie znaleziono kursanta.");
                        return;
                    }

                    kursant.ZmienNumerKursanta(numer);
                    kursant.Imie = imie;
                    kursant.Nazwisko = nazwisko;
                    kursant.Email = email;

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show(
                    "Dane kursanta zostały zaktualizowane."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się edytować kursanta: " + ex.Message
                );
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Wybierz kursanta z tabeli.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tego kursanta?",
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
                    Kursant kursant = db.Kursanci
                        .FirstOrDefault(k => k.Id == id);

                    if (kursant == null)
                    {
                        MessageBox.Show("Nie znaleziono kursanta.");
                        return;
                    }

                    db.Kursanci.Remove(kursant);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Kursant został usunięty.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się usunąć kursanta. " +
                    "Może posiadać zapisane kursy lub płatności.\n" +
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
            textNumer.Text = row.Cells["NumerKursanta"].Value?.ToString();
            textImie.Text = row.Cells["Imie"].Value?.ToString();
            textNazwisko.Text = row.Cells["Nazwisko"].Value?.ToString();
            textEmail.Text = row.Cells["Email"].Value?.ToString();
        }

        private void WyczyscPola()
        {
            textId.Clear();
            textNumer.Clear();
            textImie.Clear();
            textNazwisko.Clear();
            textEmail.Clear();
        }
    }
}
