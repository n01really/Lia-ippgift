using Lia_ippgift.src.Ctaegories;
using Lia_ippgift.src.Data;
using Lia_ippgift.src.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lia_ippgift.src.Categories
{
    // Klass som hanterar skapandet av en ny kategori via ett API-endpoint
    public class CreateCategory : Internal.IEndpoint
    {
        // Metod som mappar endpointen "/categories" till Handle-metoden för POST-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/categories", Handle)
            .WithTags("Categories") // Lägger till taggen "Categories" för OpenAPI-dokumentation
            .WithName("CreateCategory") // Namnger endpointen
            .WithOpenApi() // Inkluderar endpointen i OpenAPI
            .Accepts<Request>("application/json") // Anger att endpointen tar emot JSON av typen Request
            .Produces<Response>(StatusCodes.Status201Created); // Anger att endpointen returnerar Response med status 201

        // Record som beskriver hur en begäran om att skapa en kategori ska se ut
        public record Request(string Name, string Description);

        // Record som beskriver svaret när en kategori har skapats
        public record Response(int Id);

        // Metod som hanterar själva skapandet av en ny kategori
        public static async Task<IResult> Handle(Request request, [FromServices] Dbcontext _db)
        {
            // Skapar en ny kategori baserat på inkommande data
            var entity = new Category
            {
                Name = request.Name,
                Description = request.Description
            };
            // Lägger till den nya kategorin i databasen
            _db.Categories.Add(entity);
            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Skapar ett svar med det nya ID:t
            var response = new Response(entity.Id);
            // Returnerar en 201 Created med länk till den nya resursen
            return TypedResults.Created($"/categories/{response.Id}", response);
        }
    }
}
