using Lia_ippgift.src.Data;
using Lia_ippgift.src.Events;
using Lia_ippgift.src.Ctaegories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<Dbcontext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register handlers for DI
builder.Services.AddScoped<CreateEventHandler>();
builder.Services.AddScoped<UppdateEvent.UpdateEventHandler>();
builder.Services.AddScoped<CreateCategoryHandler>();
builder.Services.AddScoped<UppdateCategory.UpdateCategoryHandler>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Register all event endpoints
CreateEventRequest.MapEndpoint(app);
UppdateEvent.MapEndpoint(app);
GetEvent.MapEndpoint(app);
DeleteEvent.MapDeleteEventEndpoint(app);
CreateCategoryRequest.MapEndpoint(app);
UppdateCategory.MapEndpoint(app);
GetCategory.MapEndpoint(app);
DeleteCategory.MapDeleteCategoryEndpoint(app);

app.Run();
