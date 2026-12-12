#nullable disable
using System.Linq;
using PR10.Models;

namespace PR10
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();

                if (!context.Products.Any())
                {
                    context.Products.AddRange(
                        new Product
                        {
                            Name = "Galaxy S24 Ultra",
                            Price = 109999,
                            ImageUrl = "/Images/s24.jpg"
                        },
                        new Product
                        {
                            Name = "Galaxy Tab S9",
                            Price = 74999,
                            ImageUrl = "/Images/tab.jpg"
                        },
                        new Product
                        {
                            Name = "Galaxy Buds3 Pro",
                            Price = 19999,
                            ImageUrl = "/Images/buat.jpg"
                        },
                        new Product
                        {
                            Name = "Galaxy Watch6",
                            Price = 29999,
                            ImageUrl = "/Images/watch.jpg"
                        }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}