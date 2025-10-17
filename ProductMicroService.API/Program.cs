
using eCommerce.ProductsService.DataAccessLayer;
using eCommerce.ProductsService.BusinessLogicLayer;
using FluentValidation.AspNetCore;
using eCommerce.ProductMicroService.API.Middleware;
using eCommerce.ProductMicroService.API.APIEndpoints;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Add  Data Access Layer
builder.Services.AddDataAccessLayer(builder.Configuration);

// Add Business Logic Layer
builder.Services.AddBusinesLogicLayer();

// Add Controllers
builder.Services.AddControllers();
// Fluent Validation
builder.Services.AddFluentValidationAutoValidation();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


var app = builder.Build();

app.UseExceptionHandlingMiddleware();
app.UseRouting();

//Auth
app.UseAuthorization();
app.UseAuthentication();
app.MapProductAPIEndpoints();

app.MapControllers();


app.Run();
