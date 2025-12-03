using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SAGARDHAKALASSIGNMENT_SMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAGARDHAKALASSIGNMENT_SMS.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Check if roles already exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Student"))
            {
                await roleManager.CreateAsync(new IdentityRole("Student"));
            }

            // i try to  Create  the admin user
            var adminEmail = "admin@sms.com";
            var adminPassword = "Admin@123";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            //  i try to Create sample student user
            var studentEmail = "student@sms.com";
            var studentPassword = "Student@123";

            if (await userManager.FindByEmailAsync(studentEmail) == null)
            {
                var studentUser = new IdentityUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(studentUser, studentPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "Student");
                }
            }

            // if all are delted then random Seed courses if none exist
            if (!context.Courses.Any())
            {
                var courses = new List<Course>
                {
                   new Course { Name = "BCS", Description = "Bachelors in Computer Science" },
                   new Course { Name = "BSc Mathematics", Description = "Bachelors in Advanced Mathematics" },
                   new Course { Name = "BSc Physics", Description = "Bachelors in Physics for Engineers" },
                   new Course { Name = "BSc Chemistry", Description = "Bachelors in Organic and Inorganic Chemistry" },
                   new Course { Name = "BSc Biology", Description = "Bachelors in Biological Sciences" }

                };

                await context.Courses.AddRangeAsync(courses);
                await context.SaveChangesAsync();
            }

            //if all are deleted randomly Seed students if none exist
            if (!context.Students.Any())
            {
                var courses = await context.Courses.ToListAsync();
                var random = new Random();

                var students = new List<Student>
                {
                    new Student {
                        Name = "Sagar Dhakal",
                        Gender = "Male",
                        Address = "123 Kathmandu",
                        PhoneNumber = "1234567890",
                        Email = "sagar123@sms.com",
                        Class = "Bachelors",
                        Section = "A",
                        CourseId = courses[random.Next(courses.Count)].Id
                    },
                    new Student {
                        Name = "Prinsa Dhakal",
                        Gender = "Female",
                        Address = "Kathmandu",
                        PhoneNumber = "9876543210",
                        Email = "Prinsa@sms.com",
                        Class = "Bachelors",
                        Section = "B",
                        CourseId = courses[random.Next(courses.Count)].Id
                    }
                };

                await context.Students.AddRangeAsync(students);
                await context.SaveChangesAsync();
            }
        }
    }
}