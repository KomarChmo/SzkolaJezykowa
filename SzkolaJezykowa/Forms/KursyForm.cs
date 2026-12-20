
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class KursyForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private TextBox textNazwa;
        private TextBox textJezyk;
        private TextBox textPoziom;
        private TextBox textCena;
        private TextBox textSzukaj;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;
        private Button buttonWyczysc;

        public KursyForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie kursami";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID kursu:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(160, 17),
                Width = 220,
                ReadOnly = true
            };

            Label labelNazwa = new Label()
            {
                Text = "Nazwa kursu:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            textNazwa = new TextBox()
            {
                Location = new Point(160, 57),
                Width = 250
            };

            Label labelJezyk = new Label()
            {
                Text = "Język:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            textJezyk = new TextBox()
            {
                Location = new Point(160, 97),
                Width = 250
            };

            Label labelPoziom = new Label()
            {
                Text = "Poziom:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            textPoziom = new TextBox()
            {
                Location = new Point(160, 137),
                Width = 250
            };

            Label labelCena = new Label()
            {
                Text = "Cena semestru:",
                Location = new Point(20, 180),
                AutoSize = true
            };

            textCena = new TextBox()
            {
                Location = new Point(160, 177),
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
                Location = new Point(20, 280),
                AutoSize = true
            };

            textSzukaj = new TextBox()
            {
                Location = new Point(160, 277),
                Width = 300
            };

            dataGridView = new DataGridView()
            {
                Location = new Point(20, 330),
                Size = new Size(940, 290),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                labelId, textId,
                labelNazwa, textNazwa,
                labelJezyk, textJezyk,
                labelPoziom, textPoziom,
                labelCena, textCena,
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
                string fraza = textSzukaj?.Text.Trim() ?? "";

                var zapytanie = db.Kursy
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(fraza))
                {
                    zapytanie = zapytanie.Where(k =>
                        k.Nazwa.Contains(fraza) ||
                        k.Jezyk.Contains(fraza) ||
                        k.Poziom.Contains(fraza));
                }

                dataGridView.DataSource = zapytanie
                    .OrderBy(k => k.Nazwa)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out string nazwa,
            out string jezyk,
            out string poziom,
            out decimal cena)
        {
            nazwa = textNazwa.Text.Trim();
            jezyk = textJezyk.Text.Trim();
            poziom = textPoziom.Text.Trim();
            cena = 0;

            if (string.IsNullOrWhiteSpace(nazwa) ||
                string.IsNullOrWhiteSpace(jezyk) ||
                string.IsNullOrWhiteSpace(poziom))
            {
                MessageBox.Show("Uzupełnij wszystkie pola tekstowe.");
                return false;
            }

            if (!decimal.TryParse(
                textCena.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out cena) || cena <= 0)
            {
                MessageBox.Show("Podaj poprawną cenę większą od zera.");
                return false;
            }

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out string nazwa,
                out string jezyk,
                out string poziom,
                out decimal cena))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Kurs kurs = new Kurs(
                        nazwa,
                        jezyk,
                        poziom,
                        cena
                    );

                    db.Kursy.Add(kurs);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Kurs został dodany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się dodać kursu: " + ex.Message);
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Najpierw wybierz kurs z tabeli.");
                return;
            }

            if (!PobierzDane(
                out string nazwa,
                out string jezyk,
                out string poziom,
                out decimal cena))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Kurs kurs = db.Kursy
                        .FirstOrDefault(k => k.IdKursu == id);

                    if (kurs == null)
                    {
                        MessageBox.Show("Nie znaleziono kursu.");
                        return;
                    }

                    kurs.Nazwa = nazwa;
                    kurs.Jezyk = jezyk;
                    kurs.Poziom = poziom;
                    kurs.CenaSemestru = cena;

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Kurs został zaktualizowany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się edytować kursu: " + ex.Message);
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Najpierw wybierz kurs z tabeli.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć ten kurs?",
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
                    Kurs kurs = db.Kursy
                        .FirstOrDefault(k => k.IdKursu == id);

                    if (kurs == null)
                    {
                        MessageBox.Show("Nie znaleziono kursu.");
                        return;
                    }

                    db.Kursy.Remove(kurs);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Kurs został usunięty.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie można usunąć kursu. " +
                    "Sprawdź, czy nie jest przypisany do żadnej grupy.\n" +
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

            textId.Text = row.Cells["IdKursu"].Value?.ToString();
            textNazwa.Text = row.Cells["Nazwa"].Value?.ToString();
            textJezyk.Text = row.Cells["Jezyk"].Value?.ToString();
            textPoziom.Text = row.Cells["Poziom"].Value?.ToString();
            textCena.Text = row.Cells["CenaSemestru"].Value?.ToString();
        }

        private void WyczyscPola()
        {
            textId.Clear();
            textNazwa.Clear();
            textJezyk.Clear();
            textPoziom.Clear();
            textCena.Clear();
        }
    }
}
