using Lia_ippgift.src.Data;
using Lia_ippgift.src.Events;
using Lia_ippgift.src.Categories;
using Microsoft.EntityFrameworkCore;
using Lia_ippgift.src.Ctaegories;
using Scalar.AspNetCore;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Dbcontext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CreateEvent.Handler>();
builder.Services.AddScoped<UppdateEvent.UpdateEventHandler>();
builder.Services.AddScoped<CreateCategory.Handler>();
builder.Services.AddScoped<UppdateCategory.UpdateCategoryHandler>();


builder.Services.AddControllers();
builder.Services.Configure<JsonOptions>(options =>

{

    options.SerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;

    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

});
builder.Services.AddOpenApi();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference().AllowAnonymous();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Event endpoints
CreateEvent.MapEndpoint(app);
UppdateEvent.MapEndpoint(app);
GetEvent.MapEndpoint(app);
DeleteEvent.MapEndpoint(app);
GetAllEvents.MapEndpoint(app);

// Category endpoints
CreateCategory.MapEndpoint(app);
UppdateCategory.MapEndpoint(app);
GetCategory.MapEndpoint(app);
GetCategories.MapEndpoint(app);
DeleteCategory.MapEndpoint(app);

app.Run();
