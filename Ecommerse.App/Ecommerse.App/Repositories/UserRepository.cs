using Ecommerse.App.Entities;

namespace Ecommerse.App.Repositories
{
    public class UserRepository: BaseRepository<User>
    {
        public UserRepository(EcommerseContext context): base(context) { }
    }
}
