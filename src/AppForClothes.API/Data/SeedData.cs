using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AppForClothes.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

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



            SeedMemberships(dbContext);


            SeedTypesandProducts(dbContext);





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



        public static void SeedTypesandProducts(ApplicationDbContext dbContext)
        {
            // Lista de nombres de categorías
            string[] categoryNames = { "Camisetas", "Pantalones", "Accesorios" };
            List<TypeofClothes> categories = [];
            Product product;

            foreach (string name in categoryNames)
            {

                var categoria = dbContext.TypeofClothes.FirstOrDefault(c => c.Name == name);
                if (categoria == null)
                    categories.Add(new TypeofClothes(name));
                else
                    categories.Add(categoria);

            }

            dbContext.SaveChanges();
            if(dbContext.Products.FirstOrDefault(m => m.Name == "Jomashirt") == null)
            {
                product = new Product(0, "Jomashirt", "Male", "M", 20, 9.99m, 9.99m, categories[0],null,null,null);
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(m => m.Name == "WideJeans") == null)
            {
                product = new Product(0, "WideJeans", "Female", "S", 5, 10.99m, 10.99m, categories[1], null, null, null);
                dbContext.Products.Add(product);
            }
            dbContext.SaveChanges();

        }

        public static void SeedOrder(ApplicationDbContext dbContext, ApplicationUser user)
        {
            if (dbContext.Orders.FirstOrDefault(p => p.Id == 1) == null)
            {
                var product = dbContext.Products.First();
                var order = new Order("junpi42", "Juan Picazo", user, "Afueras MedioDia", DateTime.Today, new List<OrderItem>());
                order.OrderItems.Add(new OrderItem(product, 10, order));
                dbContext.Orders.Add(order);
            }
            dbContext.SaveChanges();
        
        }


    }
}