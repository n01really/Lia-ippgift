using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    public class UppdateEvent : IEndpoint
    { 

        public record Request(string EventName, DateTime EventDate, string Location, string Description);
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPut("/events/{id}", Handle)
            .WithTags("Events")
            .WithName("UpdateEvent");

        public static async Task<IResult> Handle(int id, Request request, [FromServices] Dbcontext _db)
        {
            var evt = await _db.Events.FindAsync(id);
            if (evt == null)
                return Results.NotFound();

            evt.EventName = request.EventName;
            evt.EventDate = request.EventDate;
            evt.Location = request.Location;
            evt.Description = request.Description;

            await _db.SaveChangesAsync();
            return Results.Ok(evt);
        }
    }
}
