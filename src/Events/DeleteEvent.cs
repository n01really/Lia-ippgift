using Lia_ippgift.src.Data;
using Lia_ippgift.src.Events;

namespace Lia_ippgift.src.Events
{
    public class DeleteEvent
    {
        public int Id { get; set; }

        public class DeleteEventHandler
        {
            private readonly Dbcontext _context;

            public DeleteEventHandler(Dbcontext context)
            {
                _context = context;
            }

            public async Task Handle(DeleteEvent request)
            {
                var entity = await _context.Events.FindAsync(request.Id);
                if (entity == null)
                {
                    throw new Exception("Event not found");
                }
                _context.Events.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        public static void MapDeleteEventEndpoint(WebApplication app)
        {
            app.MapDelete("/events/{id:int}", async (HttpContext context) =>
            {
                if (!int.TryParse((string?)context.Request.RouteValues["id"], out var id))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync("Invalid event id.");
                    return;
                }

                var db = context.RequestServices.GetRequiredService<Dbcontext>();
                var handler = new DeleteEventHandler(db);
                try
                {
                    await handler.Handle(new DeleteEvent { Id = id });
                    context.Response.StatusCode = StatusCodes.Status204NoContent;
                }
                catch (Exception ex)
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync(ex.Message);
                }
            });
        }

    }
}
