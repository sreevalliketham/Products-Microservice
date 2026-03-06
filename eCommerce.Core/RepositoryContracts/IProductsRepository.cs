using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContracts
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Products?>> GetAllProducts();
        Task<IEnumerable<Products?>> GetProductsByCondition(Expression<Func<Products, bool>> conditionExpression);
        Task<Products?> GetProductByID(Expression<Func<Products, bool>> conditionExpression);

        Task<Products?> AddProduct(Products product);
        Task<Products?> UpdateProduct(Products product);
        Task<bool> DeleteProduct(Guid productID);
    }
}
