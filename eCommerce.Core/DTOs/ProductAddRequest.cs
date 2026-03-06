namespace eCommerce.Core.DTOs;

public record ProductAddRequest(

    string? ProductName, 
    CategoryOptions Category,
    double? UnitPrice,
    int? QuantityInStock
);

