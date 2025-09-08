using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Categories
{
    public class GetCategories : IEndpoint
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories", Handle)
            .WithTags("Categories")
            .WithName("GetCategories");

        public static async Task<IResult> Handle(Dbcontext dbcontext)
        {
            var categories = await dbcontext.Categories.ToListAsync();
            return Results.Ok(categories);
        }
    }
}
