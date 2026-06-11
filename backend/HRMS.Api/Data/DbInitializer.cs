using HRMS.Api.Models;

namespace HRMS.Api.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(HrmsDbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = "Super Admin", Description = "Full access to all modules." },
                    new Role { Name = "HR Admin", Description = "Manage HR workflows and employee data." },
                    new Role { Name = "Employee", Description = "Regular employee user." }
                );
            }

            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        Name = "Super Admin",
                        Email = "neha.nayakawadi@newvision-software.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                        Role = "Super Admin",
                        IsActive = true,
                    },
                    new User
                    {
                        Name = "HR Manager",
                        Email = "hr.manager@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("HrManager@123"),
                        Role = "HR Manager",
                        IsActive = true,
                    }
                );
            }

            if (!context.Employees.Any())
            {
                context.Employees.AddRange(
                    new Employee
                    {
                        FirstName = "Seema",
                        LastName = "Karandikar",
                        Email = "seema.karandikar@company.com",
                        Department = "HR",
                        Designation = "HR Manager",
                        Status = "Active",
                        DateOfJoining = DateTime.UtcNow.AddYears(-2),
                    },
                    new Employee
                    {
                        FirstName = "Ankit",
                        LastName = "Vishwakarma",
                        Email = "ankit.vishwakarma@company.com",
                        Department = "Engineering",
                        Designation = "Software Engineer",
                        Status = "Active",
                        DateOfJoining = DateTime.UtcNow.AddYears(-1),
                    }
                );
            }

            // Seed clients, locations, projects and skills
            if (!context.Clients.Any())
            {
                context.Clients.AddRange(
                    new Client { Name = "Acme Corp", ContactEmail = "contact@acme.com", ContactNumber = "1234567890", Address = "123 Acme St" },
                    new Client { Name = "Globex", ContactEmail = "info@globex.com", ContactNumber = "0987654321", Address = "456 Globex Ave" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Locations.Any())
            {
                context.Locations.AddRange(
                    new Location { Name = "Mumbai Office", Address = "Mumbai, India" },
                    new Location { Name = "Pune Office", Address = "Pune, India" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Skills.Any())
            {
                context.Skills.AddRange(
                    new Skill { Name = "C#", Description = "C# programming" },
                    new Skill { Name = "ASP.NET Core", Description = "Web API development" },
                    new Skill { Name = "Angular", Description = "Frontend" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.ProjectDetails.Any())
            {
                var client = context.Clients.First();
                var location = context.Locations.First();
                var skills = context.Skills.Take(2).ToList();

                var project = new ProjectDetails
                {
                    Name = "RMG Onboarding",
                    Description = "Onboarding project for new hires",
                    StartDate = DateTime.UtcNow.AddMonths(-1),
                    ClientId = client.Id,
                    LocationId = location.Id,
                    IsActive = true,
                    ProjectSkills = skills.Select(s => new ProjectDetailsSkill { SkillId = s.Id, Level = "Intermediate" }).ToList()
                };

                context.ProjectDetails.Add(project);
            }

            await context.SaveChangesAsync();
        }
    }
}
