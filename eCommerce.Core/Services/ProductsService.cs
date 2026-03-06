using AutoMapper;
using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using eCommerce.Core.FluentValidations;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace eCommerce.Core.Services
{
    public class ProductsService : IProductsService
    {
        private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
        private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
        private readonly IMapper _mapper;
        private readonly IProductsRepository _productsRepository;

        public ProductsService(IValidator<ProductAddRequest> productAddRequestValidator, IValidator<ProductUpdateRequest> productUpdateRequestValidator, IMapper mapper, IProductsRepository productsRepository)
        {
            _productAddRequestValidator = productAddRequestValidator;
            _productUpdateRequestValidator = productUpdateRequestValidator;
            _mapper = mapper;
            _productsRepository = productsRepository;
        }


        public async Task<ProductResponse?> AddProducts(ProductAddRequest productAddRequest)
        {

            if (productAddRequest == null)
            {
                throw new ArgumentNullException(nameof(productAddRequest));
            }

            //Validate the product using Fluent Validation
            ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(productAddRequest);

            // Check the validation result
            if (!validationResult.IsValid)
            {
                string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage)); //Error1, Error2, ...
                throw new ArgumentException(errors);
            }
            //Attempt to add product
            Products productInput = _mapper.Map<Products>(productAddRequest); //Map productAddRequest into 'Product' type (it invokes ProductAddRequestToProductMappingProfile)
            Products? addedProduct = await _productsRepository.AddProduct(productInput);

            if (addedProduct == null)
            {
                return null;
            }
            ProductResponse addedProductResponse = _mapper.Map<ProductResponse>(addedProduct); //Map addedProduct into 'ProductRepsonse' type (it invokes ProductToProductResponseMappingProfile)

            return addedProductResponse;

        }

        public async Task<bool> DeleteProduct(Guid productID)
        {
            Products? existingProduct= await _productsRepository.GetProductByID(temp => temp.ProductID == productID);
            //Order? existingOrder = await _ordersRepository.GetOrderByCondition(temp => temp.ProductID == productID);

            if (existingProduct == null)
            {
                return false;
            }


            bool isDeleted = await _productsRepository.DeleteProduct(productID);
            return isDeleted;
        }

        public async Task<List<ProductResponse?>> GetAllProducts()
        {
            IEnumerable<Products?> products = await _productsRepository.GetAllProducts();


            IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products); //Invokes ProductToProductResponseMappingProfile
            return productResponses.ToList();
        }

        public async Task<ProductResponse?> GetProductsById(Expression<Func<Products, bool>> conditionExpression)
        {
            Products? product = await _productsRepository.GetProductByID(conditionExpression);
            if (product == null)
            {
                return null;
            }

            ProductResponse productResponse = _mapper.Map<ProductResponse>(product); //Invokes ProductToProductResponseMappingProfile
            return productResponse;
        }

        public async Task<List<ProductResponse?>> GetProductsBySearch(Expression<Func<Products, bool>> conditionExpression)
        {
            IEnumerable<Products?> products = await _productsRepository.GetProductsByCondition(conditionExpression);

            IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products); //Invokes ProductToProductResponseMappingProfile
            return productResponses.ToList();
        }

        public async Task<ProductResponse?> UpdateProducts(ProductUpdateRequest productUpdateRequest)
        {
            Products? existingProduct = await _productsRepository.GetProductByID(temp => temp.ProductID == productUpdateRequest.ProductID);

            if (existingProduct == null)
            {
                throw new ArgumentException("Invalid Product ID");
            }


            //Validate the product using Fluent Validation
            ValidationResult validationResult = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);

            // Check the validation result
            if (!validationResult.IsValid)
            {
                string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage)); //Error1, Error2, ...
                throw new ArgumentException(errors);
            }


            //Map from ProductUpdateRequest to Product type
            Products product = _mapper.Map<Products>(productUpdateRequest); //Invokes ProductUpdateRequestToProductMappingProfile

            Products? updatedProduct = await _productsRepository.UpdateProduct(product);

            ProductResponse? updatedProductResponse = _mapper.Map<ProductResponse>(updatedProduct);

            return updatedProductResponse;
        }
    }
}
