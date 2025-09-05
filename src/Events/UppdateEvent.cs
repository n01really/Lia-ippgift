using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Events
{
    public class UppdateEvent
    {
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        public class UpdateEventHandler
        {
            private readonly Dbcontext _db;

            public UpdateEventHandler(Dbcontext db)
            {
                _db = db;
            }

            public async Task<IResult> Handle(int id, UppdateEvent request)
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

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPut("/events/{id}", async (
                int id,
                [FromBody] UppdateEvent request,
                [FromServices] UpdateEventHandler handler) =>
            {
                return await handler.Handle(id, request);
            })
            .WithTags("Events")
            .WithName("UpdateEvent");
    }
}
