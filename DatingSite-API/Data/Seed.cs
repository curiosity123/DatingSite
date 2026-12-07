using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using DatingSite_API.Models;
using Newtonsoft.Json;

namespace DatingSite_API.Data
{
    public class Seed
    {
        private readonly DataContext _context;
        private readonly IWebHostEnvironment _environment;

        public Seed(DataContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }


        public void InitializeDatabase()
        {
            _context.Database.Migrate();

            if (_context.Users.Any())
                return;

            var seedFilePath = Path.Combine(_environment.ContentRootPath, "Data", "UserSeedData.json");
            var userData = File.ReadAllText(seedFilePath);
            var users = JsonConvert.DeserializeObject<List<User>>(userData);
            if (users == null || users.Count == 0)
            {
                throw new InvalidDataException($"No sample users were found in '{seedFilePath}'.");
            }

            foreach (var user in users)
            {
                byte[] passwordHash, passwordSalt;
                CreatePasswordHashSalt("password", out passwordHash, out passwordSalt);
                user.PasswordHash = passwordHash;
                user.PasswordSalt = passwordSalt;
                user.UserName = user.UserName.ToLower();
                _context.Users.Add(user);
            }

            _context.SaveChanges();
        }



        private void CreatePasswordHashSalt(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
    }
}