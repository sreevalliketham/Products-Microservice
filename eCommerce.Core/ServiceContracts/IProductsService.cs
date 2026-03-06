using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
namespace eCommerce.Core.ServiceContracts
{
    public interface IProductsService
    {

        Task<List<ProductResponse?>> GetAllProducts();
        Task<ProductResponse?> GetProductsById(Expression<Func<Products, bool>> conditionExpression);
        Task<List<ProductResponse?>> GetProductsBySearch(Expression<Func<Products, bool>> conditionExpression);       
        Task<ProductResponse?> AddProducts(ProductAddRequest productRequest);
        Task<ProductResponse?> UpdateProducts(ProductUpdateRequest productRequest);
        Task<bool> DeleteProduct(Guid productID);
    }
}
