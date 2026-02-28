using ShopGateway.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopGateway.Domain.Entities;
internal class User
{
    public Guid Guid { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HashPassword { get; set; } = string.Empty;
    public UserRoles Roles { get; set; } = UserRoles.User;

}
