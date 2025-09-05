using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Events
{
    public class CreateEvent
    {
        public class Request
        {
            public string EventName { get; set; }
            public DateTime EventDate { get; set; }
            public string Location { get; set; }
            public string Description { get; set; }
            public int CategoryId { get; set; }
        }

        public class Handler
        {
            private readonly Dbcontext _db;
            public Handler(Dbcontext db) => _db = db;

            public async Task<Event> Handle(Request request)
            {
                // Check that the category exists
                var category = await _db.Categories.FindAsync(request.CategoryId);
                if (category == null)
                    throw new Exception("Category not found");

                var entity = new Event
                {
                    EventName = request.EventName,
                    EventDate = request.EventDate,
                    Location = request.Location,
                    Description = request.Description,
                    CategoryId = request.CategoryId,
                    Category = category
                };

                _db.Events.Add(entity);
                await _db.SaveChangesAsync();
                return entity;
            }
        }

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/events", async ( [FromBody] Request request, [FromServices] Handler handler) =>
            {
                var result = await handler.Handle(request);
                return Results.Created($"/events/{result.Id}", result);
            })
            .WithTags("Events")
            .WithName("CreateEvent");
    }
}
