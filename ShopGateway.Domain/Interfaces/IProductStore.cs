using ShopGateway.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopGateway.Domain.Interfaces;
public interface IProductStore
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task<bool> ExistsByExternalIdAsync(string externalId);
}
