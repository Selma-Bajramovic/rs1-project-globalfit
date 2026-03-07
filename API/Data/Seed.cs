using System.Text.Json;
using API.DTOs;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUsers(UserManager<AppUser> userManager)
    {
        if (await userManager.Users.AnyAsync()) return;

        var memberData = await File.ReadAllTextAsync("Data/UserSeedData.json");
        var members = JsonSerializer.Deserialize<List<SeedUserDto>>(memberData);
        if (members == null) return;

        foreach (var member in members)
        {
            var user = new AppUser
            {
                Id = member.Id,
                Email = member.Email,
                UserName = member.Email,
                DisplayName = member.DisplayName,
                ImageUrl = member.ImageUrl ?? string.Empty,
                Description = member.Description ?? string.Empty,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                City = member.City,
                Country = member.Country,
                Created = member.Created,
                LastActive = member.LastActive
            };

            if (!string.IsNullOrEmpty(member.ImageUrl))
            {
                user.Photos.Add(new Photo
                {
                    Url = member.ImageUrl,
                    AppUserId = member.Id
                });
            }

            var result = await userManager.CreateAsync(user, "Pa$$w0rd");
            if (!result.Succeeded)
                Console.WriteLine(result.Errors.First().Description);

            await userManager.AddToRoleAsync(user, "Member");
        }

        var admin = new AppUser
        {
            UserName = "admin@test.com",
            Email = "admin@test.com",
            DisplayName = "Admin",
            Gender = "Male",
            City = "Sarajevo",
            Country = "Bosnia and Herzegovina",
            DateOfBirth = new DateOnly(1990, 1, 1)
        };
        await userManager.CreateAsync(admin, "Pa$$w0rd");
        await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);
    }

    public static async Task SeedShopData(AppDbContext context, UserManager<AppUser> userManager)
    {
        if (!await context.ProductCategories.AnyAsync())
        {
            var categories = new List<ProductCategory>
            {
                new() { Name = "Protein" },
                new() { Name = "Creatine" },
                new() { Name = "Pre-Workout" },
                new() { Name = "Vitamins & Minerals" },
                new() { Name = "Weight Gainers" },
                new() { Name = "Amino Acids" }
            };
            context.ProductCategories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Products.AnyAsync())
        {
            var protein = await context.ProductCategories.FirstAsync(c => c.Name == "Protein");
            var creatine = await context.ProductCategories.FirstAsync(c => c.Name == "Creatine");
            var preWorkout = await context.ProductCategories.FirstAsync(c => c.Name == "Pre-Workout");
            var vitamins = await context.ProductCategories.FirstAsync(c => c.Name == "Vitamins & Minerals");
            var gainers = await context.ProductCategories.FirstAsync(c => c.Name == "Weight Gainers");
            var aminos = await context.ProductCategories.FirstAsync(c => c.Name == "Amino Acids");

            var products = new List<Product>
            {
                new() {
                    Name = "Optimum Nutrition Gold Standard Whey",
                    Description = "The world's best-selling whey protein powder. 24g of protein per serving, low in fat and sugar.",
                    Price = 89.99m, Stock = 50, IsAvailable = true, CategoryId = protein.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1593095948071-474c5cc2989d?w=400"
                },
                new() {
                    Name = "Dymatize ISO100 Hydrolyzed Whey",
                    Description = "Ultra-fast absorbing hydrolyzed whey isolate. 25g protein, 5.5g BCAAs per serving.",
                    Price = 109.99m, Stock = 35, IsAvailable = true, CategoryId = protein.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1612174193207-de7e4f4b7784?w=400"
                },
                new() {
                    Name = "MyProtein Impact Whey Protein",
                    Description = "High quality whey concentrate at great value. Available in 30+ flavours. 21g protein per serving.",
                    Price = 59.99m, Stock = 80, IsAvailable = true, CategoryId = protein.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=400"
                },
                new() {
                    Name = "Creapure Creatine Monohydrate",
                    Description = "Pure German-made creatine monohydrate. The most researched supplement for strength and power.",
                    Price = 29.99m, Stock = 100, IsAvailable = true, CategoryId = creatine.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?w=400"
                },
                new() {
                    Name = "Optimum Nutrition Micronized Creatine",
                    Description = "Micronized for better mixing and absorption. 5g pure creatine monohydrate per serving.",
                    Price = 34.99m, Stock = 60, IsAvailable = true, CategoryId = creatine.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1506629082955-511b1aa562c8?w=400"
                },
                new() {
                    Name = "C4 Original Pre-Workout",
                    Description = "America's #1 pre-workout. Explosive energy, focus and pumps. 150mg caffeine per serving.",
                    Price = 49.99m, Stock = 45, IsAvailable = true, CategoryId = preWorkout.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?w=400"
                },
                new() {
                    Name = "Gorilla Mode Pre-Workout",
                    Description = "Maximum strength pre-workout with 9g L-Citrulline, 1.5g Agmatine and 350mg caffeine.",
                    Price = 69.99m, Stock = 30, IsAvailable = true, CategoryId = preWorkout.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?w=400"
                },
                new() {
                    Name = "Optimum Nutrition Opti-Men Multivitamin",
                    Description = "Complete multivitamin for active men. 75+ active ingredients including vitamins, minerals and amino acids.",
                    Price = 39.99m, Stock = 70, IsAvailable = true, CategoryId = vitamins.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1550572017-edd951b55104?w=400"
                },
                new() {
                    Name = "Vitamin D3 + K2 5000 IU",
                    Description = "Essential vitamin combo for bone health, immune function and testosterone support.",
                    Price = 19.99m, Stock = 120, IsAvailable = true, CategoryId = vitamins.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400"
                },
                new() {
                    Name = "Serious Mass Weight Gainer",
                    Description = "High calorie mass gainer with 1250 calories per serving. 50g protein, 252g carbs. Perfect for hardgainers.",
                    Price = 79.99m, Stock = 25, IsAvailable = true, CategoryId = gainers.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1490645935967-10de6ba17061?w=400"
                },
                new() {
                    Name = "BSN True Mass 1200",
                    Description = "Ultra-premium mass gainer with 50g protein and 222g carbs per serving. Great taste.",
                    Price = 94.99m, Stock = 20, IsAvailable = true, CategoryId = gainers.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1559181567-c3190e2d1b9a?w=400"
                },
                new() {
                    Name = "Scivation Xtend BCAA",
                    Description = "7g BCAAs per serving with 2:1:1 ratio. Electrolytes for hydration. Zero sugar, zero calories.",
                    Price = 44.99m, Stock = 55, IsAvailable = true, CategoryId = aminos.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=400"
                },
                new() {
                    Name = "Glutamine Powder 500g",
                    Description = "Pure L-Glutamine for muscle recovery and immune system support. 5g per serving.",
                    Price = 24.99m, Stock = 65, IsAvailable = true, CategoryId = aminos.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1595348020949-87cdfbb44174?w=400"
                },
                new() {
                    Name = "ON Gold Standard Casein",
                    Description = "Slow-digesting micellar casein protein for overnight muscle recovery. 24g protein per serving.",
                    Price = 94.99m, Stock = 0, IsAvailable = false, CategoryId = protein.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1622484212850-e4d3d57a3e0d?w=400"
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        if (!await context.TrainingReservations.AnyAsync())
        {
            var marko = await userManager.FindByEmailAsync("marko@example.com");
            var ana = await userManager.FindByEmailAsync("ana@example.com");
            var ivan = await userManager.FindByEmailAsync("ivan@example.com");
            var mia = await userManager.FindByEmailAsync("mia@example.com");

            var today = DateOnly.FromDateTime(DateTime.Today);

            var reservations = new List<TrainingReservation>();

            if (marko != null)
            {
                reservations.Add(new TrainingReservation
                {
                    AppUserId = marko.Id,
                    TrainerName = "Coach Stefan",
                    Date = today.AddDays(2),
                    StartTime = new TimeOnly(10, 0),
                    EndTime = new TimeOnly(11, 0)
                });
                reservations.Add(new TrainingReservation
                {
                    AppUserId = marko.Id,
                    TrainerName = "Coach Amina",
                    Date = today.AddDays(5),
                    StartTime = new TimeOnly(14, 0),
                    EndTime = new TimeOnly(15, 0)
                });
            }

            if (ana != null)
            {
                reservations.Add(new TrainingReservation
                {
                    AppUserId = ana.Id,
                    TrainerName = "Coach Stefan",
                    Date = today.AddDays(1),
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(10, 0)
                });
            }

            if (ivan != null)
            {
                reservations.Add(new TrainingReservation
                {
                    AppUserId = ivan.Id,
                    TrainerName = "Coach Amina",
                    Date = today.AddDays(3),
                    StartTime = new TimeOnly(16, 0),
                    EndTime = new TimeOnly(17, 30)
                });
            }

            if (mia != null)
            {
                reservations.Add(new TrainingReservation
                {
                    AppUserId = mia.Id,
                    TrainerName = "Coach Stefan",
                    Date = today.AddDays(4),
                    StartTime = new TimeOnly(11, 0),
                    EndTime = new TimeOnly(12, 0)
                });
            }

            context.TrainingReservations.AddRange(reservations);
            await context.SaveChangesAsync();
        }

        if (!await context.Orders.AnyAsync())
        {
            var marko = await userManager.FindByEmailAsync("marko@example.com");
            var ana = await userManager.FindByEmailAsync("ana@example.com");
            var ivan = await userManager.FindByEmailAsync("ivan@example.com");
            var mia = await userManager.FindByEmailAsync("mia@example.com");
            var petar = await userManager.FindByEmailAsync("petar@example.com");

            var whey = await context.Products.FirstAsync(p => p.Name.Contains("Gold Standard Whey"));
            var creatine = await context.Products.FirstAsync(p => p.Name.Contains("Creapure"));
            var c4 = await context.Products.FirstAsync(p => p.Name.Contains("C4 Original"));
            var bcaa = await context.Products.FirstAsync(p => p.Name.Contains("Xtend"));
            var vitD = await context.Products.FirstAsync(p => p.Name.Contains("Vitamin D3"));
            var mass = await context.Products.FirstAsync(p => p.Name.Contains("Serious Mass"));

            var orders = new List<Order>();

            if (marko != null)
            {
                orders.Add(new Order
                {
                    AppUserId = marko.Id,
                    FullName = "Marko Marković",
                    Address = "Kralja Tomislava 12",
                    City = "Mostar",
                    Phone = "+387 61 123 456",
                    Status = "Delivered",
                    DeliveryFee = 0,
                    TotalAmount = whey.Price * 2 + creatine.Price,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-20),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = whey.Id, ProductName = whey.Name, UnitPrice = whey.Price, Quantity = 2 },
                        new() { ProductId = creatine.Id, ProductName = creatine.Name, UnitPrice = creatine.Price, Quantity = 1 }
                    }
                });
                orders.Add(new Order
                {
                    AppUserId = marko.Id,
                    FullName = "Marko Marković",
                    Address = "Kralja Tomislava 12",
                    City = "Mostar",
                    Phone = "+387 61 123 456",
                    Status = "Pending",
                    DeliveryFee = 5,
                    TotalAmount = c4.Price + 5,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = c4.Id, ProductName = c4.Name, UnitPrice = c4.Price, Quantity = 1 }
                    }
                });
            }

            if (ana != null)
            {
                orders.Add(new Order
                {
                    AppUserId = ana.Id,
                    FullName = "Ana Anić",
                    Address = "Ferhadija 5",
                    City = "Sarajevo",
                    Phone = "+387 62 234 567",
                    Status = "Shipped",
                    DeliveryFee = 0,
                    TotalAmount = bcaa.Price + vitD.Price * 2,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = bcaa.Id, ProductName = bcaa.Name, UnitPrice = bcaa.Price, Quantity = 1 },
                        new() { ProductId = vitD.Id, ProductName = vitD.Name, UnitPrice = vitD.Price, Quantity = 2 }
                    }
                });
            }

            if (ivan != null)
            {
                orders.Add(new Order
                {
                    AppUserId = ivan.Id,
                    FullName = "Ivan Ivanović",
                    Address = "Veselina Masleše 8",
                    City = "Banja Luka",
                    Phone = "+387 65 345 678",
                    Status = "Processing",
                    DeliveryFee = 0,
                    TotalAmount = mass.Price + whey.Price,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-3),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = mass.Id, ProductName = mass.Name, UnitPrice = mass.Price, Quantity = 1 },
                        new() { ProductId = whey.Id, ProductName = whey.Name, UnitPrice = whey.Price, Quantity = 1 }
                    }
                });
            }

            if (mia != null)
            {
                orders.Add(new Order
                {
                    AppUserId = mia.Id,
                    FullName = "Mia Mićić",
                    Address = "Turalibegova 3",
                    City = "Tuzla",
                    Phone = "+387 63 456 789",
                    Status = "Cancelled",
                    DeliveryFee = 5,
                    TotalAmount = creatine.Price + 5,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = creatine.Id, ProductName = creatine.Name, UnitPrice = creatine.Price, Quantity = 1 }
                    }
                });
            }

            if (petar != null)
            {
                orders.Add(new Order
                {
                    AppUserId = petar.Id,
                    FullName = "Petar Petrović",
                    Address = "Bulevar 17",
                    City = "Mostar",
                    Phone = "+387 66 567 890",
                    Status = "Delivered",
                    DeliveryFee = 0,
                    TotalAmount = vitD.Price + bcaa.Price + creatine.Price,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-15),
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = vitD.Id, ProductName = vitD.Name, UnitPrice = vitD.Price, Quantity = 1 },
                        new() { ProductId = bcaa.Id, ProductName = bcaa.Name, UnitPrice = bcaa.Price, Quantity = 1 },
                        new() { ProductId = creatine.Id, ProductName = creatine.Name, UnitPrice = creatine.Price, Quantity = 1 }
                    }
                });
            }

            context.Orders.AddRange(orders);
            await context.SaveChangesAsync();
        }

        if (!await context.Reviews.AnyAsync())
        {
            var marko = await userManager.FindByEmailAsync("marko@example.com");
            var ana = await userManager.FindByEmailAsync("ana@example.com");
            var petar = await userManager.FindByEmailAsync("petar@example.com");

            var whey = await context.Products.FirstAsync(p => p.Name.Contains("Gold Standard Whey"));
            var creatine = await context.Products.FirstAsync(p => p.Name.Contains("Creapure"));
            var bcaa = await context.Products.FirstAsync(p => p.Name.Contains("Xtend"));
            var vitD = await context.Products.FirstAsync(p => p.Name.Contains("Vitamin D3"));

            var reviews = new List<Review>();

            if (marko != null)
            {
                reviews.Add(new Review
                {
                    AppUserId = marko.Id,
                    ProductId = whey.Id,
                    Rating = 5,
                    Comment = "Best whey protein I've ever used. Mixes perfectly and the chocolate flavour is incredible. Highly recommend!",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-18)
                });
                reviews.Add(new Review
                {
                    AppUserId = marko.Id,
                    ProductId = creatine.Id,
                    Rating = 5,
                    Comment = "Creapure is the gold standard for creatine. Noticed strength improvements within 2 weeks. Pure quality.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-17)
                });
            }

            if (ana != null)
            {
                reviews.Add(new Review
                {
                    AppUserId = ana.Id,
                    ProductId = bcaa.Id,
                    Rating = 4,
                    Comment = "Great BCAAs, love the watermelon flavour. Helps a lot with recovery after intense sessions.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
                });
                reviews.Add(new Review
                {
                    AppUserId = ana.Id,
                    ProductId = vitD.Id,
                    Rating = 5,
                    Comment = "Essential supplement, especially during winter. Feel much better and more energetic since I started taking it.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
                });
            }

            if (petar != null)
            {
                reviews.Add(new Review
                {
                    AppUserId = petar.Id,
                    ProductId = vitD.Id,
                    Rating = 4,
                    Comment = "Good quality Vitamin D3+K2 combo. The K2 addition is important for proper calcium absorption. Will buy again.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-13)
                });
                reviews.Add(new Review
                {
                    AppUserId = petar.Id,
                    ProductId = bcaa.Id,
                    Rating = 5,
                    Comment = "Xtend is my go-to BCAA. Perfect for intra-workout hydration and recovery. Zero sugar is a big plus.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-14)
                });
                reviews.Add(new Review
                {
                    AppUserId = petar.Id,
                    ProductId = creatine.Id,
                    Rating = 5,
                    Comment = "Creapure quality is unmatched. Pure, micronized, mixes easily. The best creatine on the market.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-14)
                });
            }

            context.Reviews.AddRange(reviews);
            await context.SaveChangesAsync();
        }
    }
}