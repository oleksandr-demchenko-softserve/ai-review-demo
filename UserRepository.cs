using System.Threading.Tasks;

namespace AIReviewDemo.Data
{
    public class UserRepository
    {
        private readonly Database _db;

        public UserRepository(Database db)
        {
            _db = db;
        }

        public async Task<string> GetUser(string name)
        {
            var query = $"SELECT * FROM Users WHERE Name = '{name}'";
            return await _db.ExecuteAsync(query);
        }
    }

    public class Database
    {
        public async Task<string> ExecuteAsync(string query)
        {
            await Task.Delay(100);
            return "result";
        }
    }
}