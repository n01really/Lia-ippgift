using Lia_ippgift.src.Events;
using Lia_ippgift.src.Data;
using Lia_ippgift.src.Ctaegories;

namespace Lia_ippgift.src.Ctaegories
{
    public class CreateCategoryRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public static void MapEndpoint(IEndpointRouteBuilder app) => app
          .MapPost("/Categories", async (CreateCategoryRequest request, CreateCategoryHandler handler) =>
          {
              var result = await handler.Handle(request);
              return Results.Created($"/categories/{result.Name}", result);
          })
          .WithTags("Categories")
          .WithName("CreateCategory")
          .WithOpenApi();
    }
    public class CreateCategoryHandler
    {
        private readonly Dbcontext _dbcontext;
        public CreateCategoryHandler(Dbcontext dbcontext) => _dbcontext = dbcontext;

        public async Task<Category> Handle(CreateCategoryRequest request)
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
}
