using Lia_ippgift.src.Data;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Events
{
    public class DeleteEvent
    {
        public class Handler
        {
            private readonly Dbcontext _db;
            public Handler(Dbcontext db) => _db = db;

            public async Task<IResult> Handle(int id)
            {
                var evnt = await _db.Events.FindAsync(id);
                if (evnt == null) return Results.NotFound();

                _db.Events.Remove(evnt);
                await _db.SaveChangesAsync();
                return Results.NoContent();
            }
        }

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapDelete("/events/{id}", async (int id, [FromServices] Handler handler) =>
                await handler.Handle(id))
            .WithTags("Events")
            .WithName("DeleteEvent");
    }
}
