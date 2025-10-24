using System.Threading.Tasks;

namespace PhanVanLocDAL
{
    public static class DataSeeder
    {
        public static Task SeedAsync()
        {
            var db = DatabaseService.Instance;
            return Task.CompletedTask;
        }
    }
}
