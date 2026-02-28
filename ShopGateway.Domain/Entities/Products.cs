using System;
using System.Collections.Generic;
using System.Text;

namespace ShopGateway.Domain.Products
{
    public class Product
    {
        #region User's scope
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public string Category { get; private set; } = string.Empty;
        public int Amount { get; private set; }
        #endregion

        #region Admin's scope
        public string ExternalID { get; private set; } = string.Empty;
        public string InternalNote { get; private set; } = string.Empty;
        public DateTime LastUpdate { get; private set; } = DateTime.MinValue;
        #endregion
    }
}
