using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AppForClothes.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Humanizer.Localisation;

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
            SeedMembershipToApplicationUser(dbContext);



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

        //Vuelvo a poner el SeedUsers como antes 
        public static void SeedUsers(UserManager<IdentityUser> userManager, List<string> roles)
        {
            if (userManager.FindByEmailAsync("juanito@gmail.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser
                {

                    Email = "juanito@gmail.com",
                    UserName = "juanito@gmail.com",
                    Name = "Juanito",
                    Surname = "Pérez García",
                    Address = "Calle Falsa 123, Madrid",
                    TotalSpending = 100.50f,
                    EmailConfirmed = true
                };

                var result = userManager.CreateAsync(user, "APassword1234%3").Result;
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
                    UserName = "maria@gmail.com",
                    Name = "María",
                    Surname = "López Fernández",
                    Address = "Avenida Avenida 21, Barcelona",
                    TotalSpending = 250.00f,
                    EmailConfirmed = true
                };

                var result = userManager.CreateAsync(user, "APassword1234%").Result;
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
                    UserName = "pepe@gmail.com",
                    Name = "Pepe",
                    Surname = "Rodríguez Sánchez",
                    Address = "Plaza Mayor 232, Sevilla",
                    TotalSpending = 75.25f
                };

                var result = userManager.CreateAsync(user, "APassword1234%").Result;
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
                    UserName = "lucia@gmail.com",
                    Name = "Lucía",
                    Surname = "Martínez Gómez",
                    Address = "Camino Caminable 123313, Valencia",
                    TotalSpending = 500.00f
                };

                var result = userManager.CreateAsync(user, "APassword1234%").Result;
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }


        }

        public static void SeedMemberships(ApplicationDbContext dbContext)
        {
            if (!dbContext.Memberships.Any(m => m.MembershipName == "Silver"))
            {
                var silver = new Membership("Juanito", "juanito@gmail.com", "Silver", "Silver Membership", StatusTypes.Silver, 0.05m, DateTime.Now, DateTime.Now.AddDays(30), 1);
                dbContext.Memberships.Add(silver);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Gold"))
            {
                var gold = new Membership("Maria", "maria@gmail.com", "Gold", "Gold Membership", StatusTypes.Gold, 0.15m, DateTime.Now, DateTime.Now.AddDays(30), 2);
                dbContext.Memberships.Add(gold);
            }
            dbContext.SaveChanges();

            if (!dbContext.Memberships.Any(m => m.MembershipName == "Platinum"))
            {
                var platinum = new Membership("Pepe", "pepe@gmail.com", "Platinum", "Platinum Membership", StatusTypes.Platinum, 0.35m, DateTime.Now, DateTime.Now.AddDays(30), 3);
                dbContext.Memberships.Add(platinum);
            }
            dbContext.SaveChanges();
        }

        public static void SeedPromotions(ApplicationDbContext dbContext, ApplicationUser user)
        {
            if (!dbContext.Promotions.Any(p => p.Name == "Summer Offers"))
            {
                var summerOffers = new Promotion("Summer Offers", 0.20m, DateTime.Now.Date, DateTime.Now.Date.AddMonths(1));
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





        public static void SeedMembershipToApplicationUser(ApplicationDbContext dbContext)
        {
            var user = dbContext.ApplicationUsers.FirstOrDefault(u => u.UserName == "juanito@gmail.com");
            if (user != null && !dbContext.MembershipCustomers.Any(mc => mc.ApplicationUserId == user.Id))
            {
                var membership = dbContext.Memberships.FirstOrDefault(m => m.MembershipName == "Silver");
                if (membership != null)
                {
                    var membershipCustomer = new MembershipCustomer
                    {
                        MembershipId = membership.MembershipId,
                        ApplicationUserId = user.Id,
                        PersonalizedMessage = "Welcome to the silver membership"
                    };

                    dbContext.MembershipCustomers.Add(membershipCustomer);
                    dbContext.SaveChanges();
                }
            }
        }
       
        
    }
}







