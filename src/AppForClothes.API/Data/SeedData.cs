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
            SeedPromotions(dbContext, user);
            SeedMembershipCustomers(dbContext, user);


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
                ApplicationUser user = new ApplicationUser
                ("Maria", "Gomez", "maria@uclm.es", 0.0f, "2");
                    UserName = "maria@uclm.es",
                    Email = "maria@uclm.es",
                    Name = "María",
                    Surname = "García",
                    Address = "Calle Menor 2",
                    TotalSpending = 0
                };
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
                ("Pepe", "Lopez", "pepe@uclm.es", 0.0f, "3");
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

        public static void SeedPromotions(ApplicationDbContext dbContext, ApplicationUser user)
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
    }



}
