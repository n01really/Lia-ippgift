using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Categories
{
    // Klass som hanterar borttagning av en kategori via ett API-endpoint
    public class DeleteCategory : IEndpoint
    {
        // Metod som mappar endpointen "/categories/{id}" till Handle-metoden för DELETE-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapDelete("/categories/{id}", Handle) // Kopplar DELETE-anrop med id till Handle
            .WithTags("Categories")                // Lägger till taggen "Categories" för OpenAPI-dokumentation
            .WithName("DeleteCategory");           // Namnger endpointen

        // Metod som hanterar själva borttagningen av en kategori baserat på id
        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext _db)
        {
            // Försöker hitta kategorin med angivet id i databasen
            var entity = await _db.Categories.FindAsync(id);
            // Om kategorin inte finns, returnera 404 Not Found
            if (entity == null)
                return Results.NotFound();

            // Tar bort kategorin från databasen
            _db.Categories.Remove(entity);
            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Returnerar 204 No Content för att visa att borttagningen lyckades
            return Results.NoContent();
        }
    }
}
