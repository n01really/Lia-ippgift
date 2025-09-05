using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Categories
{
    public class GetCategories
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories", async ([FromServices] Dbcontext dbcontext) =>
            {
                var categories = await dbcontext.Categories.ToListAsync();
                return Results.Ok(categories);
            })
            .WithTags("Categories")
            .WithName("GetCategories");

        public static async Task<IResult> Handle(Dbcontext dbcontext)
        {
            var categories = await dbcontext.Categories.ToListAsync();
            return Results.Ok(categories);
        }
    }
}
