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
            SeedUsers(userManager);

            SeedMemberships(dbContext);
            SeedPromotions(dbContext);
            SeedMembershipCustomers(dbContext);
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
        {
            foreach (string roleName in roles)
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    IdentityRole role = new IdentityRole(roleName)
                    {
                        NormalizedName = roleName.ToUpper()
                    };
                    roleManager.CreateAsync(role).Wait();
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager)
        {
            var users = new List<(string Email, string Name, string Surname, string Address, float TotalSpending, string Password)>
                {
                    ("juanito@gmail.com", "Juanito", "Pérez García", "Calle Falsa 123, Madrid", 100.50f, "Contraseña123"),
                    ("maria@gmail.com", "María", "López Fernández", "Avenida Avenida 21, Barcelona", 250.00f, "Contraaa123%"),
                    ("pepe@gmail.com", "Pepe", "Rodríguez Sánchez", "Plaza Mayor 232, Sevilla", 75.25f, "ElPepe123"),
                    ("lucia@gmail.com", "Lucía", "Martínez Gómez", "Camino Caminable 123313, Valencia", 500.00f, "LuciaMartinez")
                };

            foreach (var (Email, Name, Surname, Address, TotalSpending, Password) in users)
            {
                if (userManager.FindByEmailAsync(Email).Result == null)
                {
                    ApplicationUser user = new ApplicationUser(Name, Surname, Address, Email, Password, TotalSpending, null)
                    {
                        UserName = Email,
                        EmailConfirmed = true
                    };

                    var result = userManager.CreateAsync(user, Password).Result;
                    if (result.Succeeded)
                    {
                        userManager.AddToRoleAsync(user, "Customer").Wait();
                    }
                }
            }
        }

        public static void SeedMemberships(ApplicationDbContext dbContext)
        {
            if (!dbContext.Memberships.Any())
            {
                var memberships = new List<Membership>
                    {
                        new Membership("Silver", "Silver Level", StatusTypes.Silver, 5.0m, DateTime.Today, DateTime.Today.AddYears(1), 1),
                        new Membership("Gold", "Gold Level", StatusTypes.Gold, 10.0m, DateTime.Today, DateTime.Today.AddYears(1), 2),
                        new Membership("Platinum", "Platinum Level", StatusTypes.Platinum, 15.0m, DateTime.Today, DateTime.Today.AddYears(1), 3)
                    };

                dbContext.Memberships.AddRange(memberships);
                dbContext.SaveChanges();
            }
        }

        public static void SeedPromotions(ApplicationDbContext dbContext)
        {
            if (!dbContext.Promotions.Any())
            {
                var promotions = new List<Promotion>
                    {
                        new Promotion("Summer Offers", 20.0m, DateTime.Today, DateTime.Today.AddMonths(1), new List<PromotedProduct>(), null),
                        new Promotion("Black Friday", 50.0m, new DateTime(DateTime.Today.Year, 11, 25), new DateTime(DateTime.Today.Year, 11, 27), new List<PromotedProduct>(), null)
                    };

                dbContext.Promotions.AddRange(promotions);
                dbContext.SaveChanges();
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
                        new MembershipCustomer(userJuanito.Id, "Enjoy your Silver membership!")
                        {
                            Membership = silverMembership
                        },
                        new MembershipCustomer(userMaria.Id, "Disfruta de tu Gold membership!")
                        {
                            Membership = goldMembership
                        }
                    };

                dbContext.MembershipCustomers.AddRange(membershipCustomers);
                dbContext.SaveChanges();
            }
        }
    }
}