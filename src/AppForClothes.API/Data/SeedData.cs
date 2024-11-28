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
                {
                    UserName = "juanito@uclm.es",
                    Email = "juanito@uclm.es",
                    Name = "Juanito",
                    Surname = "Pérez",
                    Address = "Calle Mayor 1",
                    TotalSpending = 0
                };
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
                ApplicationUser user = new ApplicationUser
                {
                    UserName = "maria@uclm.es",
                    Email = "maria@uclm.es",
                    Name = "María",
                    Surname = "García",
                    Address = "Calle Menor 2",
                    TotalSpending = 0
                };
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
                ApplicationUser user = new ApplicationUser
                {
                    UserName = "pepe@uclm.es",
                    Email = "pepe@uclm.es",
                    Name = "Pepe",
                    Surname = "López",
                    Address = "Calle Nueva 3",
                    TotalSpending = 0
                };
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
                {
                    UserName = "lucia@uclm.es",
                    Email = "lucia@uclm.es",
                    Name = "Lucía",
                    Surname = "Martínez",
                    Address = "Avenida Central 4",
                    TotalSpending = 0
                };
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
                var silver = new Membership
                {
                    MembershipName = "Silver",
                    MembershipDescription = "Membresía Silver",
                    ApplicableDiscounts = 0.05m,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(30)
                };
                dbContext.Memberships.Add(silver);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Gold"))
            {
                var gold = new Membership
                {
                    MembershipName = "Gold",
                    MembershipDescription = "Membresía Gold",
                    ApplicableDiscounts = 0.10m,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(90)
                };
                dbContext.Memberships.Add(gold);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Platinum"))
            {
                var platinum = new Membership
                {
                    MembershipName = "Platinum",
                    MembershipDescription = "Membresía Platinum",
                    ApplicableDiscounts = 0.15m,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(180)
                };
                dbContext.Memberships.Add(platinum);
            }
            dbContext.SaveChanges();
        }

        public static void SeedPromotions(ApplicationDbContext dbContext)
        {
            if (!dbContext.Promotions.Any(p => p.Name == "Summer Offers"))
            {
                var summerOffers = new Promotion
                {
                    Name = "Summer Offers",
                    DiscountPercentage = 0.20m,
                    StartDate = DateTime.Now.Date,
                    EndDate = DateTime.Now.Date.AddMonths(1)
                };
                dbContext.Promotions.Add(summerOffers);
            }
            dbContext.SaveChanges();

            if (!dbContext.Promotions.Any(p => p.Name == "Black Friday"))
            {
                var blackFriday = new Promotion
                {
                    Name = "Black Friday",
                    DiscountPercentage = 0.30m,
                    StartDate = new DateTime(DateTime.Now.Year, 11, 25),
                    EndDate = new DateTime(DateTime.Now.Year, 11, 27)
                };
                dbContext.Promotions.Add(blackFriday);
            }
            dbContext.SaveChanges();
        }

        public static void SeedMembershipCustomers(ApplicationDbContext dbContext)
        {
            var userJuanito = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "juanito@uclm.es");
            var userMaria = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "maria@uclm.es");

            var silverMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Silver");
            var goldMembership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Gold");

            if (userJuanito != null && silverMembership != null)
            {
                if (!dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == userJuanito.Id && mc.MembershipCustomerId == silverMembership.MembershipId))
                {
                    var membershipCustomer = new MembershipCustomer
                    {
                        ApplicationUserId = userJuanito.Id,
                        MembershipCustomerId = silverMembership.MembershipId,
                        PersonalizedMessage = "Welcome to the Silver membership!"
                    };
                    dbContext.MembershipCustomers.Add(membershipCustomer);
                }
            }
            dbContext.SaveChanges();

            if (userMaria != null && goldMembership != null)
            {
                if (!dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == userMaria.Id && mc.MembershipCustomerId == goldMembership.MembershipId))
                {
                    var membershipCustomer = new MembershipCustomer
                    {
                        ApplicationUserId = userMaria.Id,
                        MembershipCustomerId = goldMembership.MembershipId,
                        PersonalizedMessage = "Welcome to the Gold membership!"
                    };
                    dbContext.MembershipCustomers.Add(membershipCustomer);
                }
            }
            dbContext.SaveChanges();
        }
    }


       
}