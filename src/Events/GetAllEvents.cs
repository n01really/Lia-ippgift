using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    // Klass som hanterar hämtning av alla event för en viss kategori via ett API-endpoint
    public class GetAllEvents : IEndpoint
    {
        // Metod som hanterar själva hämtningen av event baserat på kategori-id
        public static async Task<IResult> Handle(int categoryId, Dbcontext db)
        {
            // Hämtar alla event som tillhör den angivna kategorin och inkluderar kategori-information
            var events = await db.Events
                                 .Where(e => e.CategoryId == categoryId)
                                 .Include(e => e.Category)
                                 .ToListAsync();

            // Returnerar eventen med HTTP-status 200 OK
            return Results.Ok(events);
        }

        // Metod som mappar endpointen "/categories/{categoryId}/events" till en GET-metod
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/categories/{categoryId}/events", async (int categoryId, [FromServices] Dbcontext db) =>
            {
                // Hämtar alla event som tillhör den angivna kategorin och inkluderar kategori-information
                var events = await db.Events
                                     .Where(e => e.CategoryId == categoryId)
                                     .Include(e => e.Category)
                                     .ToListAsync();

                // Returnerar eventen med HTTP-status 200 OK
                return Results.Ok(events);
            })
            .WithTags("Events")                  // Lägger till taggen "Events" för OpenAPI-dokumentation
            .WithName("GetEventsByCategoryId");  // Namnger endpointen
    }
}
