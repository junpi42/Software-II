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
            var user2 = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "Juan");


            SeedMemberships(dbContext);
            SeedPromotions(dbContext, user);
            SeedMembershipCustomers(dbContext, user);

            SeedTypesandProducts(dbContext);

            SeedOrder(dbContext,user);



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
                ApplicationUser user = new ApplicationUser ("Maria", "Gomez", "maria@uclm.es", 0.0f, "2");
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
                var gold = new Membership( "Gold", "Gold Membership", StatusTypes.Gold,  0.15m,  DateTime.Now,  DateTime.Now.AddDays(30), 2);
                dbContext.Memberships.Add(gold);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Platinum"))
            {
                var platinum = new Membership( "Platinum",  "Platinum Membership", StatusTypes.Platinum,  0.35m,  DateTime.Now,  DateTime.Now.AddDays(30), 3);
                dbContext.Memberships.Add(platinum);
            }
            dbContext.SaveChanges();
        }

        public static void SeedPromotions(ApplicationDbContext dbContext, ApplicationUser user)
        {
            if (!dbContext.Promotions.Any(p => p.Name == "Summer Offers"))
            {
                var summerOffers = new Promotion( "Summer Offers",  0.20m, DateTime.Now.Date, DateTime.Now.Date.AddMonths(1));
                dbContext.Promotions.Add(summerOffers);
            }
            dbContext.SaveChanges();

            if (!dbContext.Promotions.Any(p => p.Name == "Black Friday"))
            {
                var blackFriday = new Promotion(
                   name: "Black Friday",
                    discountPercentage: 0.30m,
                    startDate: new DateTime(DateTime.Now.Year, 11, 25),
                    endDate: new DateTime(DateTime.Now.Year, 11, 27)
                  );
                dbContext.Promotions.Add(blackFriday);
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
            string[] categoryNames = { "Camisetas", "Pantalones", "Accesorios" };
            List<TypeofClothes> categories = new List<TypeofClothes>();

            // Crear o obtener categorías existentes
            foreach (string categoryName in categoryNames)
            {
                var category = dbContext.TypeofClothes.FirstOrDefault(c => c.Name == categoryName);
                if (category == null)
                {
                    category = new TypeofClothes { Name = categoryName };
                    dbContext.TypeofClothes.Add(category);
                }
                categories.Add(category);
            }

            // Añadir productos bajo las categorías
            if (dbContext.Products.FirstOrDefault(p => p.Name == "T-Shirt") == null)
            {
                var product = new Product(
                    name: "T-Shirt",
                    gender: "Male",
                    size: "M",
                    quantity: 10,
                    purchasePrice: 15.99m,
                    sellPrice: 19.99m,
                    category: categories[0],
                    promotedProducts: null,
                    productsSupplied: null,
                    orderItems: null
                );
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(p => p.Name == "Jeans") == null)
            {
                var product = new Product(
                    name: "Jeans",
                    gender: "Female",
                    size: "L",
                    quantity: 5,
                    purchasePrice: 25.99m,
                    sellPrice: 39.99m,
                    category: categories[1],
                    promotedProducts: null,
                    productsSupplied: null,
                    orderItems: null
                );
                dbContext.Products.Add(product);
            }

            if (dbContext.Products.FirstOrDefault(p => p.Name == "Hat") == null)
            {
                var product = new Product(
                    name: "Hat",
                    gender: "Unisex",
                    size: "OneSize",
                    quantity: 0,
                    purchasePrice: 5.99m,
                    sellPrice: 9.99m,
                    category: categories[2],
                    promotedProducts: null,
                    productsSupplied: null,
                    orderItems: null
                );
                dbContext.Products.Add(product);
            }

            // Guardar cambios en la base de datos
            dbContext.SaveChanges();
        }

        public static void SeedOrder(ApplicationDbContext dbContext, ApplicationUser user)
        {
            // Verificar si ya existe un pedido con ID 1
            if (dbContext.Orders.FirstOrDefault(o => o.Id == 1) == null)
            {
                // Obtener el primer producto de la base de datos
                var product = dbContext.Products.First();

                // Crear un pedido con un producto
                var order = new Order(
                    
                    username : "Junpi42",
                    customerNameSurname: "Juan Picazo",
                    applicationUser: user,
                    deliveryAddress: "Avda. España s/n, Albacete",
                    orderDate: DateTime.Today,
                    orderItems: new List<OrderItem>(),
                    paymentMethod: PaymentMethodTypes.CreditCard
                );

                // Agregar el producto al pedido
                order.OrderItems.Add(new OrderItem(
                    product: product,
                    quantity: 1, // Cantidad de productos en el pedido
                    order: order
                ));

                // Agregar el pedido al contexto
                dbContext.Orders.Add(order);
            }

            // Guardar los cambios en la base de datos
            dbContext.SaveChanges();
        }


    }



}
