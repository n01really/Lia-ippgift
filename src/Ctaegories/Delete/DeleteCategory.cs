using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore; // Add this using directive

namespace Lia_ippgift.src.Ctaegories
{
    public class DeleteCategory
    {
        public int id { get; set; }

        public class DeleteCategoryHandler
        {
            private readonly Dbcontext _context;

            public DeleteCategoryHandler(Dbcontext context)
            {
                _context = context;
            }

            public async Task Handle(DeleteCategory request)
            {
                var entity = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Id == request.id); // Use Id property
                if (entity == null)
                {
                    throw new Exception("Category not found");
                }
                _context.Categories.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public static void MapDeleteCategoryEndpoint(WebApplication app)
        {
            app.MapDelete("/categories/{id}", async (HttpContext context) =>
            {
                var idValue = context.Request.RouteValues["id"];
                if (idValue == null || !int.TryParse(idValue.ToString(), out var id))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync("Invalid category id.");
                    return;
                }

                var db = context.RequestServices.GetRequiredService<Dbcontext>();
                var handler = new DeleteCategoryHandler(db);
                try
                {
                    await handler.Handle(new DeleteCategory { id = id });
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
