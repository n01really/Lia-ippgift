using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Ctaegories
{
    public class UppdateCategory : IEndpoint
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapPut("/categories/{id}", Handle)
            .WithTags("Categories")
            .WithName("UpdateCategory");

        public static async Task<IResult> Handle(int id, UppdateCategory request, [FromServices] Dbcontext _db)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category == null)
                return Results.NotFound();

            category.Name = request.Name;
            category.Description = request.Description;

            await _db.SaveChangesAsync();
            return Results.Ok(category);
        }
    }
}
