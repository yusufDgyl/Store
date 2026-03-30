using AutoMapper;
using Entities.Dtos;
using Microsoft.AspNetCore.Identity;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthManager : IAuthService
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IMapper mapper;

        public AuthManager(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.mapper = mapper;
        }

        public IEnumerable<IdentityRole> Roles => roleManager.Roles;

        public async Task<IdentityResult> CreateUser(UserDtoForCreation userDto)
        {
            var user = mapper.Map<IdentityUser>(userDto);
            var result = await userManager.CreateAsync(user,userDto.Password);

            if (!result.Succeeded)
                throw new Exception("User could not created");

            if (userDto.Roles.Count > 0)
            {
                var roleResult = await userManager.AddToRolesAsync(user, userDto.Roles);
                if (!roleResult.Succeeded)
                    throw new Exception("System have problems with roles");
            }

            return result;
        }

        public async Task<IdentityResult> DeleteOneUser(string userName)
        {
            var user = await GetOneUser(userName);
            return await userManager.DeleteAsync(user); 
        }

        public IEnumerable<IdentityUser> GetAllUsers()
        {
            return userManager.Users.ToList();
        }

        public async Task<IdentityUser> GetOneUser(string userName)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user is not null)
            {
                return user;
            }
            throw new Exception("User could not found!");
        }

        public async Task<UserDtoForUpdate> GetOneUserForUpdate(string userName)
        {
            var user = await GetOneUser(userName);
            if (user is not null)
            {
                var userDto = mapper.Map<UserDtoForUpdate>(user);
                userDto.Roles = new HashSet<string>(Roles.Select(x => x.Name).ToList());
                userDto.UserRoles = new HashSet<string>(await userManager.GetRolesAsync(user));
                return userDto;
            }
            throw new Exception("An Error occured.");
        }

        public async Task<IdentityResult> ResetPassword(ResetPasswordDto model)
        {
            var user = await GetOneUser(model.UserName);
            if (user is not null)
            {
                await userManager.RemovePasswordAsync(user);
                var result = await userManager.AddPasswordAsync(user, model.Password);
                return result; 
            }
            throw new Exception("User could not found!");
        }

        public async Task Update(UserDtoForUpdate userDto)
        {
            var user = await GetOneUser(userDto.UserName);
            user.PhoneNumber = userDto.PhoneNumber;
            user.Email = userDto.Email;

            if (user is not null)
            {
                var result = await userManager.UpdateAsync(user);
                if (userDto.Roles.Count > 0)
                {
                    var userRoles = await userManager.GetRolesAsync(user);
                    var r1 = await userManager.RemoveFromRolesAsync(user, userRoles);
                    var r2 = await userManager.AddToRolesAsync(user, userDto.Roles);
                }
                return;

            }
            throw new Exception("System have problem with user update");

        }
    }
}
