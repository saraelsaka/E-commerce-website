using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IWishlistRepository
    {
        List<WishlistItem> GetByUser(int userId);
        List<int> GetProductIds(int userId);
        bool IsSaved(int userId, int productId);
        bool Toggle(int userId, int productId);
        int Count(int userId);
    }
}
