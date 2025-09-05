using Lia_ippgift.src.Data;

namespace Lia_ippgift.src.Ctaegories
{
    public class GetCategory
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories/{id}", Handle)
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
