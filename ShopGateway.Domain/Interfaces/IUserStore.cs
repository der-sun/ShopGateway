using ShopGateway.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopGateway.Domain.Interfaces
{
    internal interface IUserStore
    {
        Task<User?> GetByUserName(string UserName);
        Task<User> AddAsync(User User);
        Task<User?> UpdateAsync(User OldUser, User NewUser);
        Task<User?> DeleteAsync(string UserName);
        Task<bool> ExistUser(string UserName); 
    }
}
