
using SzkolaJezykowa.Data;
using SzkolaJezykowa.Forms;

namespace SzkolaJezykowa
{
    public partial class Form1 : Form
    {
        private Panel menuPanel;
        private Panel contentPanel;

        private Label labelTitle;
        private Label labelDescription;

        private Button aktywnyPrzycisk;

        private readonly Color kolorMenu = Color.FromArgb(35, 45, 60);
        private readonly Color kolorAktywny = Color.FromArgb(52, 70, 91);
        private readonly Color kolorHover = Color.FromArgb(45, 60, 78);

        public Form1()
        {
            InitializeComponent();
            UtworzInterfejs();
            OdswiezStatystyki();
        }

        private void UtworzInterfejs()
        {
            Text = "System zarządzania szkołą językową";
            Size = new Size(1100, 700);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            menuPanel = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = kolorMenu
            };

            contentPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 251, 253)
            };

            Label labelLogo = new Label()
            {
                Text = "SZKOŁA\nJĘZYKOWA",
                ForeColor = Color.White,
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(20, 25),
                Size = new Size(190, 65),
                TextAlign = ContentAlignment.MiddleCenter
            };

            menuPanel.Controls.Add(labelLogo);

            string[] menuItems =
            {
                "Strona główna",
                "Kursanci",
                "Lektorzy",
                "Kursy",
                "Grupy",
                "Zapisy",
                "Płatności"
            };

            int y = 120;

            foreach (string item in menuItems)
            {
                AddMenuButton(item, y);
                y += 65;
            }

            labelTitle = new Label()
            {
                Text = "Strona główna",
                Font = new Font("Arial", 25, FontStyle.Bold),
                ForeColor = kolorMenu,
                Location = new Point(40, 40),
                AutoSize = true
            };

            labelDescription = new Label()
            {
                Text = "Witamy w systemie zarządzania szkołą językową.",
                Font = new Font("Arial", 12),
                ForeColor = Color.FromArgb(130, 140, 150),
                Location = new Point(42, 100),
                AutoSize = true
            };

            contentPanel.Controls.Add(labelTitle);
            contentPanel.Controls.Add(labelDescription);

            Controls.Add(contentPanel);
            Controls.Add(menuPanel);

            aktywnyPrzycisk = menuPanel.Controls
                .OfType<Button>()
                .FirstOrDefault();

            if (aktywnyPrzycisk != null)
            {
                aktywnyPrzycisk.BackColor = kolorAktywny;
            }
        }

        private void AddMenuButton(string text, int y)
        {
            Button button = new Button()
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(210, 50),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = kolorMenu,
                Font = new Font("Arial", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = kolorHover;
            button.FlatAppearance.MouseDownBackColor = kolorAktywny;

            button.Click += (sender, e) =>
            {
                if (aktywnyPrzycisk != null)
                {
                    aktywnyPrzycisk.BackColor = kolorMenu;
                }

                aktywnyPrzycisk = button;
                aktywnyPrzycisk.BackColor = kolorAktywny;

                labelTitle.Text = text;

                if (text == "Strona główna")
                {
                    labelDescription.Text =
                        "Witamy w systemie zarządzania szkołą językową.";

                    OdswiezStatystyki();
                }
                else if (text == "Kursanci")
                {
                    labelDescription.Text = "Zarządzanie kursantami.";

                    using (KursanciForm form = new KursanciForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
                else if (text == "Lektorzy")
                {
                    labelDescription.Text = "Zarządzanie lektorami.";

                    using (LektorzyForm form = new LektorzyForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
                else if (text == "Kursy")
                {
                    labelDescription.Text = "Zarządzanie kursami.";

                    using (KursyForm form = new KursyForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
                else if (text == "Grupy")
                {
                    labelDescription.Text = "Zarządzanie grupami.";

                    using (GrupyForm form = new GrupyForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
                else if (text == "Zapisy")
                {
                    labelDescription.Text = "Zarządzanie zapisami na kursy.";

                    using (ZapisyForm form = new ZapisyForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
                else if (text == "Płatności")
                {
                    labelDescription.Text = "Zarządzanie płatnościami.";

                    using (PlatnosciForm form = new PlatnosciForm())
                    {
                        form.ShowDialog();
                    }

                    OdswiezStatystyki();
                }
            };

            menuPanel.Controls.Add(button);
        }

        private void OdswiezStatystyki()
        {
            try
            {
                using (var db = new DatabaseContext())
                {
                    int liczbaKursantow = db.Kursanci.Count();
                    int liczbaLektorow = db.Lektorzy.Count();
                    int liczbaKursow = db.Kursy.Count();
                    int liczbaGrup = db.Grupy.Count();
                    int liczbaZapisow = db.Zapisy.Count();

                    decimal sumaPlatnosci =
                        db.Platnosci.Sum(p => (decimal?)p.Kwota) ?? 0m;

                    UtworzKartyStatystyk(
                        liczbaKursantow,
                        liczbaLektorow,
                        liczbaKursow,
                        liczbaGrup,
                        liczbaZapisow,
                        sumaPlatnosci
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nie udało się pobrać statystyk:\n" + ex.Message,
                    "Błąd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UtworzKartyStatystyk(
            int kursanci,
            int lektorzy,
            int kursy,
            int grupy,
            int zapisy,
            decimal platnosci)
        {
            Control[] stareKarty = contentPanel.Controls
                .Cast<Control>()
                .Where(c => c.Tag?.ToString() == "Statystyka")
                .ToArray();

            foreach (Control kontrolka in stareKarty)
            {
                contentPanel.Controls.Remove(kontrolka);
                kontrolka.Dispose();
            }

            DodajKarte(
                "Kursanci",
                kursanci.ToString(),
                40,
                190,
                Color.FromArgb(52, 152, 219)
            );

            DodajKarte(
                "Lektorzy",
                lektorzy.ToString(),
                340,
                190,
                Color.FromArgb(46, 204, 113)
            );

            DodajKarte(
                "Kursy",
                kursy.ToString(),
                640,
                190,
                Color.FromArgb(155, 89, 182)
            );

            DodajKarte(
                "Grupy",
                grupy.ToString(),
                40,
                390,
                Color.FromArgb(241, 196, 15)
            );

            DodajKarte(
                "Zapisy",
                zapisy.ToString(),
                340,
                390,
                Color.FromArgb(230, 126, 34)
            );

            DodajKarte(
                "Płatności",
                platnosci.ToString("0.00") + " zł",
                640,
                390,
                Color.FromArgb(26, 188, 156)
            );
        }

        private void DodajKarte(
            string tytul,
            string wartosc,
            int x,
            int y,
            Color kolor)
        {
            Panel karta = new Panel()
            {
                Location = new Point(x, y),
                Size = new Size(260, 150),
                BackColor = Color.White,
                Tag = "Statystyka"
            };

            Panel pasek = new Panel()
            {
                Location = new Point(0, 0),
                Size = new Size(5, 150),
                BackColor = kolor
            };

            Label labelKarty = new Label()
            {
                Text = tytul,
                Location = new Point(15, 20),
                Size = new Size(230, 35),
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(85, 95, 110),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label labelWartosc = new Label()
            {
                Text = wartosc,
                Location = new Point(15, 65),
                Size = new Size(230, 55),
                Font = new Font("Arial", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };

            karta.Controls.Add(pasek);
            karta.Controls.Add(labelKarty);
            karta.Controls.Add(labelWartosc);

            contentPanel.Controls.Add(karta);
        }
    }
}
