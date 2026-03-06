using eCommerce.Core.AutoMapper;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace eCommerce.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreAccessLayer(this IServiceCollection services)
        {
            //TO DO: Add Data Access Layer services into the IoC container

            services.AddAutoMapper(typeof(ProductAddRequestMappingProfile).Assembly);
            services.AddScoped<IProductsService, ProductsService>();
          
            return services;
        }
    }
}
