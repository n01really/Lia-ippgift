using Lia_ippgift.src.Data;
using Lia_ippgift.src.Internal;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Ctaegories
{
    public class GetCategory : IEndpoint
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories/{id}", Handle)
            .WithTags("Categories")
            .WithName("GetCategoryById");

        public static async Task<IResult> Handle(int id, [FromServices] Dbcontext dbcontext)
        {
            var category = await dbcontext.Categories.FindAsync(id);
            if (category == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(category);
        }
    }
}
