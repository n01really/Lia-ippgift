using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    // Klass som hanterar skapandet av ett nytt event via ett API-endpoint
    public class CreateEvent : IEndpoint
    {
        // Metod som mappar endpointen "/events" till Handle-metoden för POST-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/events", Handle)   // Kopplar POST-anrop till Handle
            .WithTags("Events")              // Lägger till taggen "Events" för OpenAPI-dokumentation
            .WithName("CreateEvent");        // Namnger endpointen

        // Record som beskriver hur en begäran om att skapa ett event ska se ut
        public record Request (string Name, DateTime Date, string Location, string Description, int CategoryId);

        // Metod som hanterar själva skapandet av ett nytt event
        public static async Task<Event> Handle(Request request, Dbcontext _db)
        {
            // Kontrollerar att kategorin finns i databasen
            var category = await _db.Categories.FindAsync(request.CategoryId);
            if (category == null)
                throw new Exception("Category not found");

            // Skapar ett nytt event-objekt med data från request
            var entity = new Event
            {
                EventName = request.Name,
                EventDate = request.Date,
                Location = request.Location,
                Description = request.Description,
                CategoryId = request.CategoryId,
                Category = category
            };

            // Lägger till det nya eventet i databasen
            _db.Events.Add(entity);
            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Returnerar det skapade eventet
            return entity;
        }
    }
}
