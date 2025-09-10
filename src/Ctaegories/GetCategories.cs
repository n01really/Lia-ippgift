using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Categories
{
    // Klass som hanterar hämtning av alla kategorier via ett API-endpoint
    public class GetCategories : IEndpoint
    {
        // Metod som mappar endpointen "/categories" till Handle-metoden för GET-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories", Handle) // Kopplar GET-anrop till Handle
            .WithTags("Categories")        // Lägger till taggen "Categories" för OpenAPI-dokumentation
            .WithName("GetCategories");    // Namnger endpointen

        // Metod som hanterar själva hämtningen av kategorier
        public static async Task<IResult> Handle(Dbcontext dbcontext)
        {
            // Hämtar alla kategorier från databasen asynkront
            var categories = await dbcontext.Categories.ToListAsync();
            // Returnerar kategorierna med HTTP-status 200 OK
            return Results.Ok(categories);
        }
    }
}
