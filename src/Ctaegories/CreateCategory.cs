using Lia_ippgift.src.Ctaegories;
using Lia_ippgift.src.Data;
using Lia_ippgift.src.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lia_ippgift.src.Categories
{
    public class CreateCategory : Internal.IEndpoint
    {

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/categories", Handle)
            .WithTags("Categories")
            .WithName("CreateCategory")
            .WithOpenApi()
            .Accepts<Request>("application/json")
            .Produces<Response>(StatusCodes.Status201Created);


        public record Request(string Name, string Description);
        public record Response(int Id);
        public static async Task<IResult> Handle(Request request, [FromServices] Dbcontext _db)
        {
            var entity = new Category
            {
                Name = request.Name,
                Description = request.Description
            };
            _db.Categories.Add(entity);
            await _db.SaveChangesAsync();
            var response = new Response(entity.Id);
            return TypedResults.Created($"/categories/{response.Id}", response);
        }
    }
}
