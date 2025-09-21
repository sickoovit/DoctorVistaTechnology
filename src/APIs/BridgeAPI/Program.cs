using BridgeAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>(); // from your domain project

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.Run();