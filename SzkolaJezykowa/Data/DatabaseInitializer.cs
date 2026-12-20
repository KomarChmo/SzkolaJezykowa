
using Microsoft.EntityFrameworkCore;

namespace SzkolaJezykowa.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using (var db = new DatabaseContext())
            {
                db.Database.EnsureCreated();

                DataSeeder.Seed(db);
            }
        }
    }
}
