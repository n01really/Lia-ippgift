using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Categories
{
    public class DeleteCategory : IEndpoint
    {

        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapDelete("/categories/{id}", Handle)
            .WithTags("Categories")
            .WithName("DeleteCategory");

        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext _db)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity == null)
                return Results.NotFound();

            _db.Categories.Remove(entity);
            await _db.SaveChangesAsync();
            return Results.NoContent();
        }
    }
}
