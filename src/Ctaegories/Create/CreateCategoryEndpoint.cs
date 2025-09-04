using Microsoft.AspNetCore.Mvc;
using YourProject.Core.Models;
using YourProject.Infrastructure.Data;

namespace Lia_ippgift.src.Ctaegories.Create;

public class CreateCategoryEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPost("/api/categories", Handle)
        .WithSummary("Create a new category")
        .Produces<Response>(StatusCodes.Status200OK);

    public record Request(string Name);
    public record Response(int Id);

    private static async Task<IResult> Handle(
        [FromBody] Request request,
        [FromServices] AppDbContext dbContext)
    {
        try
        {
            var category = new Category { Name = request.Name };
            dbContext.Categories.Add(category);
            await dbContext.SaveChangesAsync();

            return TypedResults.Ok(new Response(category.Id));

        }
        catch (Exception e)
        {

            Console.WriteLine(e);
            return TypedResults.Problem("An error occurred while creating the category.");
        }
    }
}
