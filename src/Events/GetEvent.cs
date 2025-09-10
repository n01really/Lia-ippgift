using Lia_ippgift.src.Events;
using Lia_ippgift.src.Data;
using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    // Klass som hanterar hämtning av ett enskilt event via ett API-endpoint
    public class GetEvent : IEndpoint
    {
        // Metod som hanterar själva hämtningen av ett event baserat på id
        public static async Task<IResult> Handle(int id, Dbcontext dbcontext)
        {
            // Hämtar eventet med angivet id och inkluderar dess kategori från databasen
            var evnt = await dbcontext.Events
                        .Include(e => e.Category)
                        .FirstOrDefaultAsync(e => e.Id == id);
            // Om eventet inte finns, returnera 404 Not Found
            if (evnt == null)
            {
                return Results.NotFound();
            }
            // Om eventet hittas, returnera det med HTTP-status 200 OK
            return Results.Ok(evnt);
        }

        // Metod som mappar endpointen "/events/{id}" till en GET-metod
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/events/{id}", async (int id, [FromServices] Dbcontext dbcontext) =>
            {
                // Hämtar eventet med angivet id och inkluderar dess kategori från databasen
                var evnt = await dbcontext.Events
                                           .Include(e => e.Category)
                                           .FirstOrDefaultAsync(e => e.Id == id);

                // Om eventet inte finns, returnera 404 Not Found
                if (evnt == null)
                    return Results.NotFound();

                // Om eventet hittas, returnera det med HTTP-status 200 OK
                return Results.Ok(evnt);
            })
            .WithTags("Events")           // Lägger till taggen "Events" för OpenAPI-dokumentation
            .WithName("GetEventById");    // Namnger endpointen
    }
}
