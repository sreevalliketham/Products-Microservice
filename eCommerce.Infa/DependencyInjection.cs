using eCommerce.Core.RepositoryContracts;
using eCommerce.Infa.Context;
using eCommerce.Infa.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infa
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfaLogicLayer(this IServiceCollection services, IConfiguration configuration)
        {
            //TO DO: Add Business Logic Layer services into the IoC container

            //services.AddDbContext<ApplicationDbContext>(options => {
            //    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")!);
            //});
            string connectionStringTemplate = configuration.GetConnectionString("DefaultConnection")!;
            //string connectionString = connectionStringTemplate
            //  .Replace("$MYSQL_HOST", Environment.GetEnvironmentVariable("MYSQL_HOST"));
            string connectionString = connectionStringTemplate
                .Replace("$SQLSERVER_HOST", Environment.GetEnvironmentVariable("SQLSERVER_HOST") ?? "localhost")
                .Replace("$SQLSERVER_PORT", Environment.GetEnvironmentVariable("SQLSERVER_PORT") ?? "localhost")
                .Replace("$SQLSERVER_DB", Environment.GetEnvironmentVariable("SQLSERVER_DB") ?? "localhost")
                .Replace("$SQLSERVER_USER", Environment.GetEnvironmentVariable("SQLSERVER_USER") ?? "localhost")
                .Replace("$SQLSERVER_PASSWORD", Environment.GetEnvironmentVariable("SQLSERVER_PASSWORD") ?? "localhost")
            +"Encrypt=False;TrustServerCertificate=True;";

            services.AddDbContext<ApplicationDbContext>(options => {
                  options.UseSqlServer(connectionString);
              });

            services.AddScoped<IProductsRepository, ProductsRepository>();
            return services;
        }
    }
}
