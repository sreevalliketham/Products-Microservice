using eCommerce.Core.Entities;

namespace eCommerce.Core.DTOs;

public record ProductUpdateRequest(Guid ProductID, string ProductName, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
{
    public ProductUpdateRequest() : this(default, default, default, default, default)
    {
    }
}