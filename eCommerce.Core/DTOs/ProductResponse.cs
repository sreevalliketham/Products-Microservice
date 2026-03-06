namespace eCommerce.Core.DTOs;
public record ProductResponse(
    Guid ProductID,
    string? ProductName,
    CategoryOptions Category,
    double? UnitPrice,
    int? QuantityInStock
)
{
  //Parameterless constructor
  public ProductResponse() : this(default, default, default, default, default)
{
}
}


