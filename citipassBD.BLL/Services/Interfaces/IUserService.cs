using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace citipassBD.BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetUserByIdAsync(long userId);

        Task<IReadOnlyList<User>> GetAllUsersAsync();

        Task<bool> UpdateUserStatusAsync(
            long userId,
            UserStatus status);
    }
}
