using System;
using System.Linq;
using SzkolaJezykowa.Models;

namespace SzkolaJezykowa.Data
{
    public static class DataSeeder
    {
        public static void Seed(DatabaseContext db)
        {
            if (db.Kursanci.Any())
                return;

            var kursant1 = new Kursant(
                1, "Jan", "Kowalski", "jan@gmail.com");

            var kursant2 = new Kursant(
                2, "Anna", "Nowak", "anna@gmail.com");

            var kursant3 = new Kursant(
                3, "Piotr", "Wisniewski", "piotr@gmail.com");

            var lektor1 = new Lektor(
                1, "Maria", "Zielinska",
                "maria@gmail.com", "Angielski");

            var lektor2 = new Lektor(
                2, "Tomasz", "Kaczmarek",
                "tomasz@gmail.com", "Niemiecki");

            var kurs1 = new Kurs(
                1, "Angielski A1", "Angielski", "A1", 900m);

            var kurs2 = new Kurs(
                2, "Angielski B1", "Angielski", "B1", 1100m);

            var kurs3 = new Kurs(
                3, "Niemiecki A1", "Niemiecki", "A1", 950m);

            var semestr1 = new Semestr(
                1, "Semestr zimowy 2026",
                new DateTime(2026, 10, 1),
                new DateTime(2027, 2, 28));

            var semestr2 = new Semestr(
                2, "Semestr letni 2027",
                new DateTime(2027, 3, 1),
                new DateTime(2027, 6, 30));

            db.Kursanci.AddRange(kursant1, kursant2, kursant3);
            db.Lektorzy.AddRange(lektor1, lektor2);

            db.Kursy.AddRange(kurs1, kurs2, kurs3);
            db.Semestry.AddRange(semestr1, semestr2);

            db.SaveChanges();

            var grupa1 = new Grupa(
                1, "ANG-A1-01", 1, 1, 1, 12);

            var grupa2 = new Grupa(
                2, "GER-A1-01", 3, 2, 1, 10);

            db.Grupy.AddRange(grupa1, grupa2);

            db.SaveChanges();

            var zapis1 = new Zapis(
                1, 1, 1, DateTime.Now);

            var zapis2 = new Zapis(
                2, 2, 1, DateTime.Now);

            var zapis3 = new Zapis(
                3, 3, 2, DateTime.Now);

            db.Zapisy.AddRange(zapis1, zapis2, zapis3);

            var platnosc1 = new Platnosc(
                1, 1, 1, 900m,
                DateTime.Now, "Karta");

            var platnosc2 = new Platnosc(
                2, 2, 1, 900m,
                DateTime.Now, "Gotowka");

            db.Platnosci.AddRange(platnosc1, platnosc2);

            db.SaveChanges();
        }
    }
}
