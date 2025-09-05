using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;

namespace Lia_ippgift.src.Events
{
    public class GetAllEvents
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/categories/{categoryId}/events", Handle)
               .WithTags("Events")
               .WithName("GetEventsByCategoryId");

        public static async Task<IResult> Handle(int categoryId, Dbcontext db)
        {
            var events = await db.Events
                                 .Where(e => e.CategoryId == categoryId)
                                 .Include(e => e.Category)
                                 .ToListAsync();

            return Results.Ok(events);
        }
    }
}
