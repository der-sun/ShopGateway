using ShopGateway.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopGateway.Domain.Interfaces;
public interface IProductStore
{
    Task<Product?> GetByIdAsync(Guid Id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task AddAsync(Product Product);
    Task UpdateAsync(Product Product);
    Task<bool> ExistsByExternalIdAsync(string externalId);
}
