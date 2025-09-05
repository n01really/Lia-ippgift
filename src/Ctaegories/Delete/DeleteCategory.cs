using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Categories
{
    public class DeleteCategory
    {
        public class Handler
        {
            private readonly Dbcontext _db;

            public Handler(Dbcontext db) => _db = db;

            public async Task<IResult> Handle(int id)
            {
                var entity = await _db.Categories.FindAsync(id);
                if (entity == null)
                    return Results.NotFound();
              
                _db.Categories.Remove(entity);
                await _db.SaveChangesAsync();
                return Results.NoContent();
            }
        }

        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapDelete("/categories/{id}", async (int id, [FromServices] Handler handler) =>
            {
                return await handler.Handle(id);
            })
            .WithTags("Categories")
            .WithName("DeleteCategory");
    }
}
