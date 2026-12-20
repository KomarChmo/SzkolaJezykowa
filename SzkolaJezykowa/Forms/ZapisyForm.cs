
using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Forms
{
    public partial class ZapisyForm : Form
    {
        private DataGridView dataGridView;

        private TextBox textId;
        private ComboBox comboKursant;
        private ComboBox comboGrupa;
        private DateTimePicker dateData;
        private CheckBox checkAktywny;

        private Button buttonDodaj;
        private Button buttonEdytuj;
        private Button buttonUsun;
        private Button buttonOdswiez;

        public ZapisyForm()
        {
            InitializeComponent();
            UtworzInterfejs();
            ZaladujListy();
            OdswiezDane();
        }

        private void UtworzInterfejs()
        {
            Text = "Zarządzanie zapisami";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label labelId = new Label()
            {
                Text = "ID zapisu:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textId = new TextBox()
            {
                Location = new Point(150, 17),
                Width = 220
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
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelGrupa = new Label()
            {
                Text = "Grupa:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            comboGrupa = new ComboBox()
            {
                Location = new Point(150, 97),
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label labelData = new Label()
            {
                Text = "Data zapisu:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            dateData = new DateTimePicker()
            {
                Location = new Point(150, 137),
                Width = 220,
                Format = DateTimePickerFormat.Short
            };

            checkAktywny = new CheckBox()
            {
                Text = "Zapis aktywny",
                Location = new Point(150, 180),
                AutoSize = true,
                Checked = true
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

            dataGridView = new DataGridView()
            {
                Location = new Point(20, 290),
                Size = new Size(890, 250),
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
                labelGrupa, comboGrupa,
                labelData, dateData,
                checkAktywny,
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

                var grupy = db.Grupy
                    .AsNoTracking()
                    .OrderBy(g => g.Nazwa)
                    .Select(g => new
                    {
                        Id = g.IdGrupy,
                        Nazwa = g.Nazwa
                    })
                    .ToList();

                comboGrupa.DataSource = grupy;
                comboGrupa.DisplayMember = "Nazwa";
                comboGrupa.ValueMember = "Id";
            }
        }

        private void OdswiezDane()
        {
            using (var db = new DatabaseContext())
            {
                dataGridView.DataSource = db.Zapisy
                    .AsNoTracking()
                    .OrderBy(z => z.IdZapisu)
                    .ToList();
            }
        }

        private bool PobierzDane(
            out int id,
            out int idKursanta,
            out int idGrupy)
        {
            id = 0;
            idKursanta = 0;
            idGrupy = 0;

            if (!int.TryParse(textId.Text, out id) || id <= 0)
            {
                MessageBox.Show("Podaj poprawne ID zapisu.");
                return false;
            }

            if (comboKursant.SelectedValue == null)
            {
                MessageBox.Show("Wybierz kursanta.");
                return false;
            }

            if (comboGrupa.SelectedValue == null)
            {
                MessageBox.Show("Wybierz grupę.");
                return false;
            }

            idKursanta = Convert.ToInt32(comboKursant.SelectedValue);
            idGrupy = Convert.ToInt32(comboGrupa.SelectedValue);

            return true;
        }

        private void ButtonDodaj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursanta,
                out int idGrupy))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Zapis zapis = new Zapis(
                        id,
                        idKursanta,
                        idGrupy,
                        dateData.Value
                    );

                    zapis.Aktywny = checkAktywny.Checked;

                    db.Zapisy.Add(zapis);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Zapis został dodany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się dodać zapisu: " + ex.Message);
            }
        }

        private void ButtonEdytuj_Click(object sender, EventArgs e)
        {
            if (!PobierzDane(
                out int id,
                out int idKursanta,
                out int idGrupy))
            {
                return;
            }

            try
            {
                using (var db = new DatabaseContext())
                {
                    Zapis zapis = db.Zapisy
                        .FirstOrDefault(z => z.IdZapisu == id);

                    if (zapis == null)
                    {
                        MessageBox.Show("Nie znaleziono zapisu.");
                        return;
                    }

                    zapis.IdKursanta = idKursanta;
                    zapis.IdGrupy = idGrupy;
                    zapis.DataZapisu = dateData.Value;
                    zapis.Aktywny = checkAktywny.Checked;

                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Zapis został zaktualizowany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się edytować zapisu: " + ex.Message);
            }
        }

        private void ButtonUsun_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Podaj ID zapisu do usunięcia.");
                return;
            }

            DialogResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć ten zapis?",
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
                    Zapis zapis = db.Zapisy
                        .FirstOrDefault(z => z.IdZapisu == id);

                    if (zapis == null)
                    {
                        MessageBox.Show("Nie znaleziono zapisu.");
                        return;
                    }

                    db.Zapisy.Remove(zapis);
                    db.SaveChanges();
                }

                OdswiezDane();
                WyczyscPola();

                MessageBox.Show("Zapis został usunięty.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się usunąć zapisu: " + ex.Message);
            }
        }

        private void DataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];

            textId.Text = row.Cells["IdZapisu"].Value?.ToString();

            int idKursanta = Convert.ToInt32(
                row.Cells["IdKursanta"].Value);

            int idGrupy = Convert.ToInt32(
                row.Cells["IdGrupy"].Value);

            comboKursant.SelectedValue = idKursanta;
            comboGrupa.SelectedValue = idGrupy;

            dateData.Value = Convert.ToDateTime(
                row.Cells["DataZapisu"].Value);

            checkAktywny.Checked = Convert.ToBoolean(
                row.Cells["Aktywny"].Value);
        }

        private void WyczyscPola()
        {
            textId.Clear();

            if (comboKursant.Items.Count > 0)
                comboKursant.SelectedIndex = 0;

            if (comboGrupa.Items.Count > 0)
                comboGrupa.SelectedIndex = 0;

            dateData.Value = DateTime.Today;
            checkAktywny.Checked = true;
        }
    }
}
