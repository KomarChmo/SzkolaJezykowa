
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class GrupyForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private TextBox textNazwa;
        private TextBox textLimit;

        private ComboBox comboKurs;
        private ComboBox comboLektor;
        private ComboBox comboSemestr;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;

        public GrupyForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            ZaladujListy();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie grupami";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID grupy:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(150, 17),
                Width = 220
            };

            Label labelNazwa = new Label()
            {
                Text = "Nazwa grupy:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            textNazwa = new TextBox()
            {
                Location = new Point(150, 57),
                Width = 250
            };

            Label labelKurs = new Label()
            {
                Text = "Kurs:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            comboKurs = new ComboBox()
            {
                Location = new Point(150, 97),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelLektor = new Label()
            {
                Text = "Lektor:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            comboLektor = new ComboBox()
            {
                Location = new Point(150, 137),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelSemestr = new Label()
            {
                Text = "Semestr:",
                Location = new Point(20, 180),
                AutoSize = true
            };

            comboSemestr = new ComboBox()
            {
                Location = new Point(150, 177),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelLimit = new Label()
            {
                Text = "Limit miejsc:",
                Location = new Point(20, 220),
                AutoSize = true
            };

            textLimit = new TextBox()
            {
                Location = new Point(150, 217),
                Width = 220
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

            dataGridView = new DataGridView()
            {
                Location = new Point(20, 330),
                Size = new Size(940, 250),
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
                labelKurs, comboKurs,
                labelLektor, comboLektor,
                labelSemestr, comboSemestr,
                labelLimit, textLimit,
                buttonDodaj, buttonEdytuj,
                buttonUsun, buttonOdswiez,
                dataGridView
            });

            buttonDodaj.Click += ButtonDodaj_Click;
            buttonEdytuj.Click += ButtonEdytuj_Click;
            buttonUsun.Click += ButtonUsun_Click;

            buttonOdswiez.Click += (s, e) =>
            {
                ZaladujListy();
                OdswiezDane();
            };

            dataGridView.CellClick += DataGridView_CellClick;
        }

        private void ZaladujListy()
        {
            using (var db = new DatabaseContext())
            {
                var kursy = db.Kursy
                    .AsNoTracking()
                    .OrderBy(k => k.Nazwa)
                    .Select(k => new
                    {
                        Id = k.IdKursu,
                        Nazwa = k.Nazwa + " - " + k.Jezyk +
                                " (" + k.Poziom + ")"
                    })
                    .ToList();

                comboKurs.DataSource = kursy;
                comboKurs.DisplayMember = "Nazwa";
                comboKurs.ValueMember = "Id";

                var lektorzy = db.Lektorzy
                    .AsNoTracking()
                    .OrderBy(l => l.Nazwisko)
                    .Select(l => new
                    {
                        Id = l.Id,
                        Nazwa = l.Imie + " " + l.Nazwisko +
                                " - " + l.Specjalizacja
                    })
                    .ToList();

                comboLektor.DataSource = lektorzy;
                comboLektor.DisplayMember = "Nazwa";
                comboLektor.ValueMember = "Id";

                var semestry = db.Semestry
                    .AsNoTracking()
                    .OrderBy(s => s.DataRozpoczecia)
                    .Select(s => new
                    {
                        Id = s.IdSemestru,
                        Nazwa = s.Nazwa
                    })
                    .ToList();

                comboSemestr.DataSource = semestry;
                comboSemestr.DisplayMember = "Nazwa";
                comboSemestr.ValueMember = "Id";
            }
        }

        private void OdswiezDane()
        {
            using (var db = new DatabaseContext())
            {
                dataGridView.DataSource = db.Grupy
                    .AsNoTracking()
                    .OrderBy(g => g.IdGrupy)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out int id,
            out int idKursu,
            out int idLektora,
            out int idSemestru,
            out int limitMiejsc)
        {
            id = 0;
            idKursu = 0;
            idLektora = 0;
            idSemestru = 0;
            limitMiejsc = 0;

            if (!int.TryParse(textId.Text, out id) || id <= 0)
            {
                MessageBox.Show("Podaj poprawne ID grupy.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textNazwa.Text))
            {
                MessageBox.Show("Podaj nazwę grupy.");
                return false;
            }

            if (comboKurs.SelectedValue == null ||
                comboLektor.SelectedValue == null ||
                comboSemestr.SelectedValue == null)
            {
                MessageBox.Show("Wybierz kurs, lektora i semestr.");
                return false;
            }

            if (!int.TryParse(textLimit.Text, out limitMiejsc) ||
                limitMiejsc <= 0)
            {
                MessageBox.Show("Limit miejsc musi być większy od zera.");
                return false;
            }

            idKursu = Convert.ToInt32(comboKurs.SelectedValue);
            idLektora = Convert.ToInt32(comboLektor.SelectedValue);
            idSemestru = Convert.ToInt32(comboSemestr.SelectedValue);

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursu,
                out int idLektora,
                out int idSemestru,
                out int limitMiejsc))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Grupa grupa = new Grupa(
                        id,
                        textNazwa.Text,
                        idKursu,
                        idLektora,
                        idSemestru,
                        limitMiejsc
                    );

                    db.Grupy.Add(grupa);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Grupa została dodana.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się dodać grupy: " + ex.Message);
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursu,
                out int idLektora,
                out int idSemestru,
                out int limitMiejsc))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Grupa grupa = db.Grupy
                        .FirstOrDefault(g => g.IdGrupy == id);

                    if (grupa == null)
                    {
                        MessageBox.Show("Nie znaleziono grupy.");
                        return;
                    }

                    grupa.Nazwa = textNazwa.Text;
                    grupa.IdKursu = idKursu;
                    grupa.IdLektora = idLektora;
                    grupa.IdSemestru = idSemestru;
                    grupa.LimitMiejsc = limitMiejsc;

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Grupa została zaktualizowana.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się edytować grupy: " + ex.Message);
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Podaj ID grupy do usunięcia.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tę grupę?",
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
                    Grupa grupa = db.Grupy
                        .FirstOrDefault(g => g.IdGrupy == id);

                    if (grupa == null)
                    {
                        MessageBox.Show("Nie znaleziono grupy.");
                        return;
                    }

                    db.Grupy.Remove(grupa);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Grupa została usunięta.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się usunąć grupy. " +
                    "Sprawdź, czy w grupie nie ma zapisanych kursantów.\n" +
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

            textId.Text = row.Cells["IdGrupy"].Value?.ToString();
            textNazwa.Text = row.Cells["Nazwa"].Value?.ToString();

            int idKursu = Convert.ToInt32(
                row.Cells["IdKursu"].Value);

            int idLektora = Convert.ToInt32(
                row.Cells["IdLektora"].Value);

            int idSemestru = Convert.ToInt32(
                row.Cells["IdSemestru"].Value);

            comboKurs.SelectedValue = idKursu;
            comboLektor.SelectedValue = idLektora;
            comboSemestr.SelectedValue = idSemestru;

            textLimit.Text = row.Cells["LimitMiejsc"].Value?.ToString();
        }

        private void WyczyscPola()
        {
            textId.Clear();
            textNazwa.Clear();
            textLimit.Clear();

            if (comboKurs.Items.Count > 0)
                comboKurs.SelectedIndex = 0;

            if (comboLektor.Items.Count > 0)
                comboLektor.SelectedIndex = 0;

            if (comboSemestr.Items.Count > 0)
                comboSemestr.SelectedIndex = 0;
        }
    }
}
