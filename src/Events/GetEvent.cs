using Lia_ippgift.src.Events;
using Lia_ippgift.src.Data;
using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    public class GetEvent : IEndpoint
    {
        public static async Task<IResult> Handle(int id, Dbcontext dbcontext)
        {
            var evnt = await dbcontext.Events
                        .Include(e => e.Category)
                        .FirstOrDefaultAsync(e => e.Id == id);
            if (evnt == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(evnt);
        }

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/events/{id}", async (int id, [FromServices] Dbcontext dbcontext) =>
            {
                var evnt = await dbcontext.Events
                                           .Include(e => e.Category)
                                           .FirstOrDefaultAsync(e => e.Id == id);

                if (evnt == null)
                    return Results.NotFound();

                return Results.Ok(evnt);
            })
            .WithTags("Events")
            .WithName("GetEventById");

    }
}
