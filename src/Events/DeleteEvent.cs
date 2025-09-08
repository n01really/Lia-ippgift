using Lia_ippgift.src.Data;
using Microsoft.AspNetCore.Mvc;


namespace Lia_ippgift.src.Events
{
    public class DeleteEvent : Internal.IEndpoint
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapDelete("/events/{id}", Handle)
            .WithTags("Events")
            .WithName("DeleteEvent");
        
        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext _db)
        {
            var evnt = await _db.Events.FindAsync(id);
            if (evnt == null) return Results.NotFound();

            _db.Events.Remove(evnt);
            await _db.SaveChangesAsync();
            return Results.NoContent();
        }

    }
}
