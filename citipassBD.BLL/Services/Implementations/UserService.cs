using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace citipassBD.BLL.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        

    }
}
