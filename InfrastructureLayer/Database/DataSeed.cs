using DomainLayer.Contract;
using DomainLayer.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Database
{
    public class DataSeed : IDataSeed
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly BonDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public DataSeed(UserManager<User> userManager ,RoleManager<IdentityRole> roleManager , BonDbContext dbContext, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _dbContext = dbContext;
            _configuration = configuration;
        }
        public async Task Insert()
        {
            try
            {
               
                if (!_roleManager.Roles.Any())
                {
                   await _roleManager.CreateAsync(new IdentityRole("superAdmin"));
                   await _roleManager.CreateAsync(new IdentityRole("admin"));
                   await _roleManager.CreateAsync(new IdentityRole("user"));
                    await _dbContext.SaveChangesAsync();
                }
                if (!_userManager.Users.Any())
                {
                    var KhaledHadad = new User()
                    {
                        Email = "khadad819@gmail.com",
                        DisPlayName = "Khaled Hadad",
                        UserName = "KhaledHadad",
                        PhoneNumber = "01152916595"
                    };
                    var AhmedAbdeen = new User()
                    {
                        Email = "AhmedAbdeen819@gmail.com",
                        DisPlayName = "Ahmed Abdeen",
                        UserName = "AhmedAbdeen",
                        PhoneNumber = "01140653522"
                    };
                    var KhaledMohamed = new User()
                    {
                        Email = "khadadMohamed819@gmail.com",
                        DisPlayName = "Khaled Mohamed",
                        UserName = "KhaledMohamed",
                        PhoneNumber = "01025643378" 
                    };
                    await _userManager.CreateAsync(KhaledHadad, _configuration["DataSeed:Password"]!);
                    await _userManager.CreateAsync(AhmedAbdeen, _configuration["DataSeed:Password"]!);
                    await _userManager.CreateAsync(KhaledMohamed, _configuration["DataSeed:Password"]!);

                   await _userManager.AddToRoleAsync(KhaledHadad, "superAdmin");
                   await _userManager.AddToRoleAsync(AhmedAbdeen, "admin");
                   await _userManager.AddToRoleAsync(KhaledMohamed, "user");
                  await  _dbContext.SaveChangesAsync();
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
