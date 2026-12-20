
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class PlatnosciForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private TextBox textKwota;

        private ComboBox comboKursant;
        private ComboBox comboSemestr;
        private ComboBox comboMetoda;

        private DateTimePicker dateData;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;

        public PlatnosciForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            ZaladujListy();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie płatnościami";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID płatności:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(150, 17),
                Width = 200
            };

            Label labelKursant = new Label()
            {
                Text = "Kursant:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            comboKursant = new ComboBox()
            {
                Location = new Point(150, 57),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelSemestr = new Label()
            {
                Text = "Semestr:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            comboSemestr = new ComboBox()
            {
                Location = new Point(150, 97),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelKwota = new Label()
            {
                Text = "Kwota:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            textKwota = new TextBox()
            {
                Location = new Point(150, 137),
                Width = 200
            };

            Label labelData = new Label()
            {
                Text = "Data płatności:",
                Location = new Point(20, 180),
                AutoSize = true
            };

            dateData = new DateTimePicker()
            {
                Location = new Point(150, 177),
                Width = 200,
                Format = DateTimePickerFormat.Short
            };

            Label labelMetoda = new Label()
            {
                Text = "Metoda płatności:",
                Location = new Point(20, 220),
                AutoSize = true
            };

            comboMetoda = new ComboBox()
            {
                Location = new Point(150, 217),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            comboMetoda.Items.AddRange(new string[]
            {
                "Gotówka",
                "Karta",
                "Przelew"
            });

            comboMetoda.SelectedIndex = 0;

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
                Location = new Point(20, 320),
                Size = new Size(890, 220),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                labelId, textId,
                labelKursant, comboKursant,
                labelSemestr, comboSemestr,
                labelKwota, textKwota,
                labelData, dateData,
                labelMetoda, comboMetoda,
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
                var kursanci = db.Kursanci
                    .AsNoTracking()
                    .OrderBy(k => k.Nazwisko)
                    .Select(k => new
                    {
                        Id = k.Id,
                        Nazwa = k.NumerKursanta + " - " +
                                k.Imie + " " + k.Nazwisko
                    })
                    .ToList();

                comboKursant.DataSource = kursanci;
                comboKursant.DisplayMember = "Nazwa";
                comboKursant.ValueMember = "Id";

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
                dataGridView.DataSource = db.Platnosci
                    .AsNoTracking()
                    .OrderBy(p => p.IdPlatnosci)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out int id,
            out int idKursanta,
            out int idSemestru,
            out decimal kwota)
        {
            id = 0;
            idKursanta = 0;
            idSemestru = 0;
            kwota = 0;

            if (!int.TryParse(textId.Text, out id) || id <= 0)
            {
                MessageBox.Show("Podaj poprawne ID płatności.");
                return false;
            }

            if (comboKursant.SelectedValue == null)
            {
                MessageBox.Show("Wybierz kursanta.");
                return false;
            }

            if (comboSemestr.SelectedValue == null)
            {
                MessageBox.Show("Wybierz semestr.");
                return false;
            }

            idKursanta = Convert.ToInt32(comboKursant.SelectedValue);
            idSemestru = Convert.ToInt32(comboSemestr.SelectedValue);

            bool poprawnaKwota =
                decimal.TryParse(
                    textKwota.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out kwota)
                ||
                decimal.TryParse(
                    textKwota.Text,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out kwota);

            if (!poprawnaKwota || kwota <= 0)
            {
                MessageBox.Show("Podaj poprawną kwotę większą od zera.");
                return false;
            }

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursanta,
                out int idSemestru,
                out decimal kwota))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Platnosc platnosc = new Platnosc(
                        id,
                        idKursanta,
                        idSemestru,
                        kwota,
                        dateData.Value,
                        comboMetoda.Text
                    );

                    db.Platnosci.Add(platnosc);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Płatność została dodana.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się dodać płatności: " + ex.Message);
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursanta,
                out int idSemestru,
                out decimal kwota))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Platnosc platnosc = db.Platnosci
                        .FirstOrDefault(p => p.IdPlatnosci == id);

                    if (platnosc == null)
                    {
                        MessageBox.Show("Nie znaleziono płatności.");
                        return;
                    }

                    platnosc.IdKursanta = idKursanta;
                    platnosc.IdSemestru = idSemestru;
                    platnosc.Kwota = kwota;
                    platnosc.DataPlatnosci = dateData.Value;
                    platnosc.MetodaPlatnosci = comboMetoda.Text;

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Płatność została zaktualizowana.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się edytować płatności: " + ex.Message);
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Podaj ID płatności do usunięcia.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tę płatność?",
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
                    Platnosc platnosc = db.Platnosci
                        .FirstOrDefault(p => p.IdPlatnosci == id);

                    if (platnosc == null)
                    {
                        MessageBox.Show("Nie znaleziono płatności.");
                        return;
                    }

                    db.Platnosci.Remove(platnosc);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Płatność została usunięta.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się usunąć płatności: " + ex.Message);
            }
        }

        private void DataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];

            textId.Text = row.Cells["IdPlatnosci"].Value?.ToString();

            int idKursanta = Convert.ToInt32(
                row.Cells["IdKursanta"].Value);

            int idSemestru = Convert.ToInt32(
                row.Cells["IdSemestru"].Value);

            comboKursant.SelectedValue = idKursanta;
            comboSemestr.SelectedValue = idSemestru;

            textKwota.Text = Convert.ToDecimal(
                row.Cells["Kwota"].Value).ToString(
                    CultureInfo.CurrentCulture);

            dateData.Value = Convert.ToDateTime(
                row.Cells["DataPlatnosci"].Value);

            string metoda = row.Cells["MetodaPlatnosci"].Value?.ToString();

            if (comboMetoda.Items.Contains(metoda))
            {
                comboMetoda.SelectedItem = metoda;
            }
        }

        private void WyczyscPola()
        {
            textId.Clear();
            textKwota.Clear();

            if (comboKursant.Items.Count > 0)
                comboKursant.SelectedIndex = 0;

            if (comboSemestr.Items.Count > 0)
                comboSemestr.SelectedIndex = 0;

            dateData.Value = DateTime.Today;
            comboMetoda.SelectedIndex = 0;
        }
    }
}

