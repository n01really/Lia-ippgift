using Lia_ippgift.src.Data;
using Lia_ippgift.src.Internal;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Ctaegories
{
    // Klass som hanterar hämtning av en enskild kategori via ett API-endpoint
    public class GetCategory : IEndpoint
    {
        // Metod som mappar endpointen "/categories/{id}" till Handle-metoden för GET-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories/{id}", Handle) // Kopplar GET-anrop med id till Handle
            .WithTags("Categories")             // Lägger till taggen "Categories" för OpenAPI-dokumentation
            .WithName("GetCategoryById");       // Namnger endpointen

        // Metod som hanterar själva hämtningen av en kategori baserat på id
        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext dbcontext)
        {
            // Försöker hitta kategorin med angivet id i databasen
            var category = await dbcontext.Categories.FindAsync(id);
            // Om kategorin inte finns, returnera 404 Not Found
            if (category == null)
            {
                return Results.NotFound();
            }
            // Om kategorin hittas, returnera den med HTTP-status 200 OK
            return Results.Ok(category);
        }
    }
}
