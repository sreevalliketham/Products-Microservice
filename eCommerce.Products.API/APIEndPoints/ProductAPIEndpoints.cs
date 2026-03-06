using eCommerce.Core.DTOs;
using eCommerce.Core.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eCommerce.Products.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService _productsService;
        private readonly IValidator<ProductAddRequest> _productAddValidator;
        private readonly IValidator<ProductUpdateRequest> _productUpdateValidator;

        public ProductsController(
            IProductsService productsService,
            IValidator<ProductAddRequest> productAddValidator,
            IValidator<ProductUpdateRequest> productUpdateValidator)
        {
            _productsService = productsService;
            _productAddValidator = productAddValidator;
            _productUpdateValidator = productUpdateValidator;
        }

        // GET: /api/products
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productsService.GetAllProducts();
            return Ok(products);
        }

        // GET: /api/products/search/product-id/{ProductID}
        [HttpGet("search/product-id/{productId:guid}")]
        public async Task<IActionResult> GetProductById(Guid productId)
        {
            var product = await _productsService.GetProductsById(p => p.ProductID == productId);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // GET: /api/products/search/{searchString}
        [HttpGet("search/{searchString}")]
        public async Task<IActionResult> SearchProducts(string searchString)
        {
            if (string.IsNullOrWhiteSpace(searchString))
                return BadRequest("Search string cannot be empty.");

            var productsByName = await _productsService.GetProductsBySearch(
                p => p.ProductName != null &&
                     EF.Functions.Like(p.ProductName, $"%{searchString}%"));

            var productsByCategory = await _productsService.GetProductsBySearch(
                p => p.Category != null &&
                     EF.Functions.Like(p.Category, $"%{searchString}%"));

            var products = productsByName
                .Union(productsByCategory)
                .Distinct()
                .ToList();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] ProductAddRequest productAddRequest)
        {
            ValidationResult validationResult = await _productAddValidator.ValidateAsync(productAddRequest);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var addedProduct = await _productsService.AddProducts(productAddRequest);
            if (addedProduct != null)
                return Created($"/api/products/search/product-id/{addedProduct.ProductID}", addedProduct);

            return Problem("Error in adding product");
        }


        // PUT: /api/products
        [HttpPut]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductUpdateRequest productUpdateRequest)
        {
            // Validate using FluentValidation
            ValidationResult validationResult = await _productUpdateValidator.ValidateAsync(productUpdateRequest);

            if (!validationResult.IsValid)
            {
                // Add errors to ModelState
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                // Return standard validation problem response
                return ValidationProblem(ModelState);
            }

            var updatedProduct = await _productsService.UpdateProducts(productUpdateRequest);

            if (updatedProduct != null)
                return Ok(updatedProduct);

            return Problem("Error in updating product");
        }


        // DELETE: /api/products/{ProductID}
        [HttpDelete("{productId:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid productId)
        {
            bool isDeleted = await _productsService.DeleteProduct(productId);
            if (isDeleted)
                return Ok(true);

            return Problem("Error in deleting product");
        }
    }
}
