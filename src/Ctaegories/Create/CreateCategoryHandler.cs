namespace Lia_ippgift.src.Ctaegories.Create
{
    public class CreateCategoryHandler
    {
        private readonly AppDbContext _db;

        public CreateCategoryHandler(AppDbContext db) => _db = db;

        public async Task<int> Handle (CreateCategoryCommand cmd)
        {
           
        }
}
