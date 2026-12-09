using Microsoft.AspNetCore.Identity;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Core.Interfaces;
using SkyBookWeb.Core.Specifications;
using SkyBookWeb.Application.Dtos;

namespace SkyBookWeb.Application.Implements
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IGenericRepository<ApplicationUser, string> _applicationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        public ApplicationUserService(IGenericRepository<ApplicationUser, string> applicationRepository,
            UserManager<ApplicationUser> userManager)
        {
            _applicationRepository = applicationRepository;
            _userManager = userManager;
        }

        public async Task<IEnumerable<UserDto>> GetUserWithSpecification(UserSpecParams specParams)
        {
            var spec = new UserSpecification(specParams);

            var users = (await _applicationRepository.ListAsync(spec)).Select(x => new UserDto
            {
                Id = x.Id,
                Email = x.Email,
                Name = x.Name,
                PhoneNumber = x.PhoneNumber,
                Role = _userManager.GetRolesAsync(x).Result.ToArray(),
            }).ToList();
            return users;
        }

        public async Task<ApplicationUser> GetUserByIdAsync(string userId)
        {
            return await _applicationRepository.GetIdAsync(userId);
        }
    }
}
