using eCommerce.Core;
using eCommerce.Core.FluentValidations;
using eCommerce.Infa;
using eCommerce.Products.API.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// DAL / BLL
builder.Services.AddInfaLogicLayer(builder.Configuration);
builder.Services.AddCoreAccessLayer();

// Controllers + Validation
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (named policy)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
//app.UseHttpsRedirection();
app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseCors("AllowAngular"); // ✅ only once

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
/*
app.UseSwagger(c =>
{
    c.PreSerializeFilters.Add((swagger, httpReq) =>
    {
        swagger.Servers = new List<Microsoft.OpenApi.Models.OpenApiServer> {
            new Microsoft.OpenApi.Models.OpenApiServer { Url = "/products" }
        };
    });
}); */
app.UseSwaggerUI();

app.MapControllers();
app.Run();
