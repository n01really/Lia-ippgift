using Lia_ippgift.src.Data;
using Lia_ippgift.src.Events;
using Lia_ippgift.src.Categories;
using Microsoft.EntityFrameworkCore;
using Lia_ippgift.src.Ctaegories;
using Scalar.AspNetCore;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;
using System.Text.Json.Serialization;
using Lia_ippgift.src.Internal;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Dbcontext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddScoped<CreateEvent.Handler>();
//builder.Services.AddScoped<UppdateEvent.UpdateEventHandler>();
//builder.Services.AddScoped<CreateCategory.Handler>();
//builder.Services.AddScoped<UppdateCategory.UpdateCategoryHandler>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173") 
              .AllowAnyHeader()
              .AllowAnyMethod());
});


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
//app.UseAuthorization();
app.MapEndpoints<Program>();
app.UseCors();

app.Run();
