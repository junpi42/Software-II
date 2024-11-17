using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AppForClothes.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForClothes.API.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            SeedRoles(roleManager, rolesNames);

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            SeedUsers(userManager, rolesNames);

            var userJuanito = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "juanito@gmail.com");

            SeedMemberships(dbContext);
            SeedPromotions(dbContext);
            SeedMembershipCustomers(dbContext);

            dbContext.SaveChanges();
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
        {
            foreach (string roleName in roles)
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    IdentityRole role = new IdentityRole
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpper()
                    };
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles)
        {
            if (userManager.FindByEmailAsync("juanito@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {
                    
                    Email = "juanito@gmail.com",
                    Name = "Juanito",
                    Surname = "Pérez García",
                    Address = "Calle Falsa 123, Madrid",
                    TotalSpending = 100.50f
                };

                var result = userManager.CreateAsync(user, "Contraseña123").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByEmailAsync("maria@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {
                    
                    Email = "maria@gmail.com",
                    Name = "María",
                    Surname = "López Fernández",
                    Address = "Avenida Avenida 21, Barcelona",
                    TotalSpending = 250.00f
                };

                var result = userManager.CreateAsync(user, "contraaa").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByEmailAsync("pepe@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {
                    
                    Email = "pepe@gmail.com",
                    Name = "Pepe",
                    Surname = "Rodríguez Sánchez",
                    Address = "Plaza Mayor 232, Sevilla",
                    TotalSpending = 75.25f
                };

                var result = userManager.CreateAsync(user, "ElPepe123").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByEmailAsync("lucia@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {
                    
                    Email = "lucia@gmail.com",
                    Name = "Lucía",
                    Surname = "Martínez Gómez",
                    Address = "Camino Caminable 123313, Valencia",
                    TotalSpending = 500.00f
                };

                var result = userManager.CreateAsync(user, "LuciaMartinez").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByEmailAsync("quijote@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {
                    
                    
                    Name = "Don Quijote",
                    Surname = "de la Mancha",
                    Address = "Molinos de Viento, La Mancha",
                    TotalSpending = 0.00f
                };

                var result = userManager.CreateAsync(user, "SanchoPanza").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }
        }

        public static void SeedMemberships(ApplicationDbContext dbContext)
        {
            if (!dbContext.Memberships.Any())
            {
                var memberships = new List<Membership>
                {
                    new Membership
                    {
                        MembershipName = "Silver",
                        MembershipDescription = "Silver Level",
                        Status = StatusTypes.Silver,
                        ApplicableDiscounts = 5.0m,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddYears(1)
                    },
                    new Membership
                    {
                        MembershipName = "Gold",
                        MembershipDescription = "Gold Level",
                        Status = StatusTypes.Gold,
                        ApplicableDiscounts = 10.0m,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddYears(1)
                    },
                    new Membership
                    {
                        MembershipName = "Platinum",
                        MembershipDescription = "Platinum Level",
                        Status = StatusTypes.Platinum,
                        ApplicableDiscounts = 15.0m,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddYears(1)
                    }
                };

                dbContext.Memberships.AddRange(memberships);
            }
        }

        public static void SeedPromotions(ApplicationDbContext dbContext)
        {
            if (!dbContext.Promotions.Any())
            {
                var promotions = new List<Promotion>
                {
                    new Promotion
                    {
                        Name = "Summer Offers",
                        DiscountPercentage = 20.0m,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddMonths(1)
                    },
                    new Promotion
                    {
                        Name = "Black Friday",
                        DiscountPercentage = 50.0m,
                        StartDate = new DateTime(DateTime.Today.Year, 11, 25),
                        EndDate = new DateTime(DateTime.Today.Year, 11, 27)
                    }
                };

                dbContext.Promotions.AddRange(promotions);
            }
        }

        public static void SeedMembershipCustomers(ApplicationDbContext dbContext)
        {
            if (!dbContext.MembershipCustomers.Any())
            {
                var userJuanito = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "juanito@gmail.com");
                var userMaria = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "maria@gmail.com");
                var silverMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Silver");
                var goldMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Gold");

                var membershipCustomers = new List<MembershipCustomer>
                {
                    new MembershipCustomer
                    {
                        ApplicationUserId = userJuanito.Id,
                        Membership = silverMembership,
                        PersonalizedMessage = "Enjoy your silver membership!"
                    },
                    new MembershipCustomer
                    {
                        ApplicationUserId = userMaria.Id,
                        Membership = goldMembership,
                        PersonalizedMessage = "Enjoy your gold membership!"
                    }
                };

                dbContext.MembershipCustomers.AddRange(membershipCustomers);
            }
        }
    }
}
