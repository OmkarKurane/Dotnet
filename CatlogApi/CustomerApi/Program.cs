using CatalogApi.Repositories;
using CatalogApi.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//DI configurtaion
builder.Services.AddScoped<ICustomerRepository,CustomerRepository>();
builder.Services.AddScoped<ICustomerServices,CustomerServices>();
var app = builder.Build();
app.MapControllers();
app.Run();
