
using BookStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (await context.Books.AnyAsync())
                return;

            var categories = new[]
            {
                "Business",
                "Kids",
                "Art",
                "History",
                "Romance",
                "Fantasy"
            }
            .Select(n => new Category { Name = n })
            .ToList();

            var publishers = new[]
            {
                "EraaSoft Press",
                "Dar Al Maaref",
                "Nahdet Misr"
            }
            .Select(n => new Publisher { Name = n })
            .ToList();

            context.Categories.AddRange(categories);
            context.Publishers.AddRange(publishers);

            await context.SaveChangesAsync();

            const string imgBase =
                "https://book-store-chi-topaz.vercel.app/images/";

            var images = new[]
            {
                "book-1.jpg",
                "book-2.png",
                "book-3.jpg",
                "book-4.jpg",
                "book-5.jpg",
                "book-6.jpg",
                "book-7.png",
                "book-8.png"
            };

            var titles = new[]
            {
                "Rich Dad And Poor Dad",
                "The Art of War",
                "Atomic Habits",
                "Sapiens",
                "The Little Prince",
                "Pride and Prejudice",
                "The Hobbit",
                "Think and Grow Rich"
            };

            var authors = new[]
            {
                "Robert T. Kiyosaki",
                "Sun Tzu",
                "James Clear",
                "Yuval Noah Harari",
                "Antoine de Saint-Exupery",
                "Jane Austen",
                "J.R.R. Tolkien",
                "Napoleon Hill"
            };

            var books = new List<Book>();

            for (int i = 0; i < titles.Length; i++)
            {
                books.Add(new Book
                {
                    Title = titles[i],
                    Author = authors[i],

                    Description =
                        "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Mauris et ultricies est. Aliquam in justo varius, sagittis neque ut, malesuada leo.",

                    PublishYear = 1995 + i * 3,
                    Price = 40 + i * 5,
                    Rate = 4.0m + (i % 10) / 10m,
                    ReviewsCount = 100 + i * 20,

                    Image = imgBase + images[i],

                    Quantity = 4 + i,
                    IsBestSeller = i < 6,

                    DiscountPercent = i < 3 ? 25 : 0,
                    DiscountCode = i < 3 ? "Ne212" : null,

                    SaleEndDate = i < 3
                        ? DateTime.UtcNow.AddDays(30)
                        : null,

                    CategoryId =
                        categories[i % categories.Count].Id,

                    PublisherId =
                        publishers[i % publishers.Count].Id
                });
            }

            context.Books.AddRange(books);

            await context.SaveChangesAsync();
        }
    }
}
