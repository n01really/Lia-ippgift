using Lia_ippgift.src.Data;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Ctaegories
{
    public class GetCategory
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories/{id}", async (int id, [FromServices] Dbcontext dbcontext) =>
            {
                var category = await dbcontext.Categories.FindAsync(id);
                if (category == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(category);
            })
            .WithTags("Categories")
            .WithName("GetCategoryById");

        public static async Task<IResult> Handle(int id, Dbcontext dbcontext)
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
