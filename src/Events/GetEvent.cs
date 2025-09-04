using Lia_ippgift.src.Events;
using Lia_ippgift.src.Data;
using System.Reflection.Metadata;

namespace Lia_ippgift.src.Events
{
    public class GetEvent
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/events/{ID}", Handle)
            .WithTags("Events")
            .WithName("Get event by ID");

        public record Request(int ID);

        public static async Task<IResult> Handle(int ID, Dbcontext dbcontext)
        {
            var evnt = await dbcontext.Events.FindAsync(ID);
            if (evnt == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(evnt);
        }
    }
}
