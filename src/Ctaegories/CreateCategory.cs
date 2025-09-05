using Lia_ippgift.src.Ctaegories;
using Lia_ippgift.src.Data;

namespace Lia_ippgift.src.Categories
{
    public class CreateCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public class Handler
        {
            private readonly Dbcontext _dbcontext;
            public Handler(Dbcontext dbcontext) => _dbcontext = dbcontext;

            public async Task<Category> Handle(CreateCategory request)
            {
                var entity = new Category
                {
                    Name = request.Name,
                    Description = request.Description
                };
                _dbcontext.Categories.Add(entity);
                await _dbcontext.SaveChangesAsync();
                return entity;
            }
        }

        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/categories", async (CreateCategory request, Handler handler) =>
            {
                var result = await handler.Handle(request);
                return Results.Created($"/categories/{result.Id}", result);
            })
            .WithTags("Categories")
            .WithName("CreateCategory");
    }
}
