using Lia_ippgift.src.Data;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Events
{
    // Klass som hanterar borttagning av ett event via ett API-endpoint
    public class DeleteEvent : Internal.IEndpoint
    {
        // Metod som mappar endpointen "/events/{id}" till Handle-metoden för DELETE-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapDelete("/events/{id}", Handle) // Kopplar DELETE-anrop med id till Handle
            .WithTags("Events")                   // Lägger till taggen "Events" för OpenAPI-dokumentation
            .WithName("DeleteEvent");             // Namnger endpointen
        
        // Metod som hanterar själva borttagningen av ett event baserat på id
        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext _db)
        {
            // Försöker hitta eventet med angivet id i databasen
            var evnt = await _db.Events.FindAsync(id);
            // Om eventet inte finns, returnera 404 Not Found
            if (evnt == null) return Results.NotFound();

            // Tar bort eventet från databasen
            _db.Events.Remove(evnt);
            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Returnerar 204 No Content för att visa att borttagningen lyckades
            return Results.NoContent();
        }
    }
}
