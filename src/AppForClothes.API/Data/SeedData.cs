using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AppForClothes.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Drawing2D;

namespace AppForClothes.API.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            List<string> roleNames = new List<string> { "Administrator", "Employee", "Customer" };
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            SeedRoles(roleManager, roleNames);

            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            SeedUsers(userManager, roleNames);

            var user = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "juanito@uclm.es");
            

            SeedTypesandProducts(dbContext);

            SeedOrder(dbContext);

            SeedOffers(dbContext);

        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
        {
            foreach (string roleName in roles)
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<IdentityUser> userManager, List<string> roles)
        {
            if (userManager.FindByNameAsync("juanito@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                ("Juanito", "Perez", "juanito@uclm.es", 0.0f, "1");
                
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[0]).Wait(); // Administrator
                }
            }

            if (userManager.FindByNameAsync("maria@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("Maria", "Gomez", "maria@uclm.es", 0.0f, "2");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[1]).Wait(); // Employee
                }
            }

            if (userManager.FindByNameAsync("pepe@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("Pepe", "Lopez", "pepe@uclm.es", 0.0f, "3");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait(); // Customer
                }
            }

            if (userManager.FindByNameAsync("lucia@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                ("Lucia", "Martinez", "lucia@uclm.es", 0.0f, "4");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait(); // Customer
                }
            }
        }
        public static void SeedMemberships(ApplicationDbContext dbContext)
        {
            if (!dbContext.Memberships.Any(m => m.MembershipName == "Silver"))
            {
                var silver = new Membership("Silver", "Silver Membership", StatusTypes.Silver, 0.05m, DateTime.Now, DateTime.Now.AddDays(30), 1);
                dbContext.Memberships.Add(silver);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Gold"))
            {
                var gold = new Membership("Gold", "Gold Membership", StatusTypes.Gold, 0.15m, DateTime.Now, DateTime.Now.AddDays(30), 2);
                dbContext.Memberships.Add(gold);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Platinum"))
            {
                var platinum = new Membership("Platinum", "Platinum Membership", StatusTypes.Platinum, 0.35m, DateTime.Now, DateTime.Now.AddDays(30), 3);
                dbContext.Memberships.Add(platinum);
            }
            dbContext.SaveChanges();
        }


        public static void SeedMembershipCustomers(ApplicationDbContext dbContext, ApplicationUser user)
        {
            var userJuanito = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "juanito@uclm.es");
            var userMaria = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "maria@uclm.es");

            var silverMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Silver");
            var goldMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Gold");

            if (userJuanito != null && silverMembership != null)
            {
                if (!dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == userJuanito.Id && mc.MembershipCustomerId == silverMembership.MembershipId))
                {

                    if (userMaria != null && goldMembership != null)
                    {
                        if (!dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == userMaria.Id && mc.MembershipCustomerId == goldMembership.MembershipId))
                        {
                            var membershipCustomer = new MembershipCustomer(goldMembership.MembershipId, userMaria.Id, 0.0f, "Welcome to the Gold membership!");
                            dbContext.MembershipCustomers.Add(membershipCustomer);
                        }

                    }
                    dbContext.SaveChanges();


                }
            }
            dbContext.SaveChanges();

            if (userMaria != null && goldMembership != null)
            {
                if (!dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == userMaria.Id && mc.MembershipCustomerId == goldMembership.MembershipId))
                {
                    var membershipCustomer = new MembershipCustomer(goldMembership.MembershipId, userMaria.Id, 0.0f, "Welcome to the Gold membership!");
                    dbContext.MembershipCustomers.Add(membershipCustomer);
                }
            }
            dbContext.SaveChanges();

        }





        public static void SeedTypesandProducts(ApplicationDbContext dbContext)
        {
            // Lista de nombres de categorías
            string[] categoryNames = { "T-Shirt", "Jeans", "Accessory" };
            List<TypeofClothes> categories = [];
            Product product;
            Brand brand;

            foreach (string name in categoryNames)
            {

                var categoria = dbContext.TypeofClothes.FirstOrDefault(c => c.Name == name);
                if (categoria == null)
                    categories.Add(new TypeofClothes(name));
                else
                    categories.Add(categoria);
            }

            brand = new Brand("Addidas");

            dbContext.SaveChanges();
            if (dbContext.Products.FirstOrDefault(m => m.Name == "Jomashirt") == null)
            {
                product = new Product(0, "Jomashirt", "Male", "M", categories[0], 20, 9.99m, 9.99m, null, null, null, brand);

                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "WideJeans") == null)
            {
                product = new Product(0, "WideJeans", "Female", "S", categories[1], 5, 10.99m, 10.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "AddidosV2") == null)
            {
                product = new Product(0, "AddidosV2", "Male", "XL", categories[0], 5, 10.99m, 10.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "PumaWear") == null)
            {
                product = new Product(0, "PumaWear", "Female", "L", categories[0], 5, 10.99m, 10.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            //Alejandro's Products
            if (dbContext.Products.FirstOrDefault(m => m.Name == "Hat") == null)
            {
                product = new Product(0, "Hat", "Unisex", "L", categories[2], 10, 7.99m, 10.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "Blue Banana") == null)
            {
                product = new Product(0, "Blue Banana", "Male", "S", categories[0], 30, 10.99m, 10.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "Levis") == null)
            {
                product = new Product(0, "Levis Straight", "Male", "M", categories[1], 200, 50.99m, 111.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "Levis2") == null)
            {
                product = new Product(0, "Levis Loose", "Male", "M", categories[1], 0, 50.99m, 111.99m, null, null, null, brand);
                dbContext.Products.Add(product);
            }

            dbContext.SaveChanges();

        }

        public static void SeedOrder(ApplicationDbContext dbContext)
        {
            if (dbContext.Orders.FirstOrDefault(p => p.Id == 1) == null)
            {
                var user5 = new ApplicationUser("Pedro", "Picazo", "pedropi","Villanueva 25");
                var product = dbContext.Products.First();
                var order = new Order(0,user5.Email,user5.Name+user5.Surname,user5,user5.Address, DateTime.Today, new List<OrderItem>(),AppForClothes.Shared.PaymentMethodTypes.PayPal);
                order.OrderItems.Add(new OrderItem(product, 3, order));
                dbContext.Orders.Add(order);
            }
            

            // Guardamos los cambios al final
            dbContext.SaveChanges();
        }

        public static void SeedOffers(ApplicationDbContext dbContext)
        {
            if (dbContext.Offers.FirstOrDefault(o => o.Name == "Special Offer") == null)
            {
                var hat = dbContext.Products.FirstOrDefault(p => p.Name == "Hat");
                var blueBanana = dbContext.Products.FirstOrDefault(p => p.Name == "Blue Banana");
                var levis = dbContext.Products.FirstOrDefault(p => p.Name == "Levis Straight");
                var levis2 = dbContext.Products.FirstOrDefault(p => p.Name == "Levis Loose");

                var offer = new Offer("Special Offer", 0.2m, DateTime.Today, DateTime.Today);

                dbContext.Offers.Add(offer);
                dbContext.SaveChanges();

                var offeredProducts = new List<OfferedProduct>
                {
                    new OfferedProduct ( hat, offer, offer.DiscountPercentage, hat.SellPrice*(1-offer.DiscountPercentage) ),
                    new OfferedProduct ( blueBanana, offer, offer.DiscountPercentage, blueBanana.SellPrice*(1-offer.DiscountPercentage) ),
                    new OfferedProduct ( levis, offer, offer.DiscountPercentage, levis.SellPrice*(1-offer.DiscountPercentage) ),
                    new OfferedProduct ( levis2, offer, offer.DiscountPercentage, levis2.SellPrice*(1-offer.DiscountPercentage) )
                };

                dbContext.OfferedProducts.AddRange(offeredProducts);
                dbContext.SaveChanges();
            }
        }

    }
}