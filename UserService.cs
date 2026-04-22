using System.Threading.Tasks;

namespace AIReviewDemo.Services
{
    public class UserService
    {
        public string GetUserProfile(int id)
        {
            return GetUserProfileAsync(id).Result;
        }

        public async Task<string> GetUserProfileAsync(int id)
        {
            await Task.Delay(500);
            return $"User-{id}";
        }
    }
}