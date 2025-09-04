using Lia_ippgift.src.Data;

namespace Lia_ippgift.src.Ctaegories
{
    public class GetCategory
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapGet("/categories/{ID}", Handle)
            .WithTags("Categories")
            .WithName("Get category by ID");

        public record Request(int ID);

        public static async Task<IResult> Handle(int ID, Dbcontext dbcontext)
        {
            var category = await dbcontext.Categories.FindAsync(ID);
            if (category == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(category);
        }
    }
}
