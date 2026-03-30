using Entities.Dtos;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IAuthService
    {
        public IEnumerable<IdentityRole> Roles { get; }
        public IEnumerable<IdentityUser> GetAllUsers();
        public Task<IdentityResult> CreateUser(UserDtoForCreation userDto);
        public Task<IdentityUser> GetOneUser(string userName);
        public Task<IdentityResult> DeleteOneUser(string userName);
        public Task<UserDtoForUpdate> GetOneUserForUpdate(string userName);
        
        Task Update(UserDtoForUpdate userDto);

        Task<IdentityResult> ResetPassword(ResetPasswordDto model);
    }
}
