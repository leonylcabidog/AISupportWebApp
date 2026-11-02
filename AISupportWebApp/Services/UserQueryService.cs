using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AISupportWebApp.Models;
using Microsoft.AspNetCore.Identity;

namespace AISupportWebApp.Services
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class UserQueryService
    {
        private readonly UserManager<AppUser> _userManager;

        public UserQueryService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;

            // FindByNameAsync uses normalization (recommended)
            var user = await _userManager.FindByNameAsync(username);
            if (user == null) return null;

            var email = await _userManager.GetEmailAsync(user);
            var phone = await _userManager.GetPhoneNumberAsync(user);
            var roles = (await _userManager.GetRolesAsync(user)).ToList();

            return new UserDto
            {
                Id = user.Id,
                Username = user.UserName,
                Email = email,
                PhoneNumber = phone,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles
            };
        }
    }
}