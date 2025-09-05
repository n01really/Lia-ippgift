using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Lia_ippgift.src.Ctaegories
{
    public class UppdateCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public class UpdateCategoryHandler
        {
            private readonly Dbcontext _db;

            public UpdateCategoryHandler(Dbcontext db)
            {
                _db = db;
            }

            public async Task<IResult> Handle(int id, UppdateCategory request)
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

        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapPut("/categories/{id}", async (int id, UppdateCategory request, [FromServices] UpdateCategoryHandler handler) =>
            {
                return await handler.Handle(id, request);
            })
            .WithTags("Categories")
            .WithName("UpdateCategory");
    }
}
