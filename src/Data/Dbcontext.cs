using Microsoft.Extensions.Configuration;

namespace Lia_ippgift.src.Data
{
    public class Dbcontext
    {
        public string ConnectionString { get; }

        public Dbcontext(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

    }
}
