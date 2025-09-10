using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    // Klass som hanterar uppdatering av ett event via ett API-endpoint
    public class UppdateEvent : IEndpoint
    { 
        // Record som beskriver hur en uppdateringsbegäran för ett event ska se ut
        public record Request(string EventName, DateTime EventDate, string Location, string Description);

        // Metod som mappar endpointen "/events/{id}" till Handle-metoden för PUT-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPut("/events/{id}", Handle)   // Kopplar PUT-anrop med id till Handle
            .WithTags("Events")                  // Lägger till taggen "Events" för OpenAPI-dokumentation
            .WithName("UpdateEvent");            // Namnger endpointen

        // Metod som hanterar själva uppdateringen av ett event baserat på id
        public static async Task<IResult> Handle(int id, Request request, [FromServices] Dbcontext _db)
        {
            // Försöker hitta eventet med angivet id i databasen
            var evt = await _db.Events.FindAsync(id);
            // Om eventet inte finns, returnera 404 Not Found
            if (evt == null)
                return Results.NotFound();

            // Uppdaterar eventets egenskaper med värden från request
            evt.EventName = request.EventName;
            evt.EventDate = request.EventDate;
            evt.Location = request.Location;
            evt.Description = request.Description;

            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Returnerar det uppdaterade eventet med HTTP-status 200 OK
            return Results.Ok(evt);
        }
    }
}
