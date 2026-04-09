using ETicaretSitesi.API.Services;
using ETicaretSitesi.Application.Common.Behaviours;
using ETicaretSitesi.Application.Common.Mappings;
using ETicaretSitesi.Application.Features.Carts.Commands.AddToCart;
using ETicaretSitesi.Infrastructure;
using FluentValidation;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR — Application assembly'sindeki tüm handler'ları tara
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(AddToCartHandler).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
});

// AutoMapper — MappingProfile'ı açık kaydet
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// FluentValidation — Application'daki tüm validator'ları kaydet
builder.Services.AddValidatorsFromAssembly(typeof(AddToCartCommandValidator).Assembly);

// Infrastructure (DbContext + Repositories + UnitOfWork)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddInfrastructureServices(connectionString);

// Cookie tabanlı misafir kimliği
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IGuestIdService, GuestIdService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
