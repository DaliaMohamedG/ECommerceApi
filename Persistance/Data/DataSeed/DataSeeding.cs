using System.Text.Json;
using DomainLayer.Contracts;
using DomainLayer.Models;
using DomianLayer.Models.IdentityModule;
using DomianLayer.Models.OrderModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistance.Data.Identity;

namespace Persistance.Data.DataSeed
{
    public class DataSeeding(StoreDbContext _dbContext, UserManager<ApplicationUser> _userManager, RoleManager<IdentityRole> _roleManager, StoreIdentityDbContext _identityDbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            var PendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
            {
                _dbContext.Database.Migrate();
            }

            if (!_dbContext.ProductBrands.Any())
            {
                var BrandsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\brands.json");
                var Brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(BrandsData);
                if (Brands is not null && Brands.Any())
                {
                    await _dbContext.ProductBrands.AddRangeAsync(Brands);
                }

            }

            if (!_dbContext.ProductTypes.Any())
            {
                var TypesData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\types.json");
                var Types = await JsonSerializer.DeserializeAsync<List<ProductType>>(TypesData);
                if (Types is not null && Types.Any())
                {
                    await _dbContext.ProductTypes.AddRangeAsync(Types);
                }

            }

            if (!_dbContext.Products.Any())
            {
                var ProductsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\products.json");
                var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                if (Products is not null && Products.Any())
                {
                    await _dbContext.Products.AddRangeAsync(Products);//Local
                }

            }

            if (!_dbContext.DeliveryMethods.Any())
            {
                var DeliveryData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\delivery.json");
                var Deliveris = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryData);
                if (Deliveris is not null && Deliveris.Any())
                {
                    await _dbContext.DeliveryMethods.AddRangeAsync(Deliveris);
                }

            }

            await _dbContext.SaveChangesAsync();

        }
        public async Task IdentityDataSeedAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser
                    {
                        Email = "dalia@gmail.com",
                        DisplayName = "dalia mhmd",
                        PhoneNumber = "0123456789",
                        UserName = "dalia@gmail.com",
                        EmailConfirmed = true
                    };

                    var user02 = new ApplicationUser
                    {
                        Email = "Ahmed@gmail.com",
                        DisplayName = "Ahmed Ali",
                        PhoneNumber = "0123456789",
                        UserName = "Ahmed@gmail.com",
                        EmailConfirmed = true
                    };

                    var result1 = await _userManager.CreateAsync(user01, "P@ssw0rd1!");
                    var result2 = await _userManager.CreateAsync(user02, "P@ssw0rd1!");

                    if (result1.Succeeded && result2.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user01, "Admin");
                        await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                    }
                    else
                    {
                        Console.WriteLine($"User creation failed:");
                        Console.WriteLine(string.Join(", ", result1.Errors.Select(e => e.Description)));
                        Console.WriteLine(string.Join(", ", result2.Errors.Select(e => e.Description)));
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Identity seeding error: {ex.Message}");
            }
        }
    }
}
