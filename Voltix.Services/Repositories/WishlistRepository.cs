using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly VoltixDbContext _db;

        public WishlistRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<WishlistItem> GetByUser(int userId)
        {
            return _db.WishlistItems
                .Include(w => w.Product)
                .ThenInclude(p => p.Brand)
                .Include(w => w.Product)
                .ThenInclude(p => p.Images)
                .Include(w => w.Product)
                .ThenInclude(p => p.Category)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.WishlistItemId)
                .ToList();
        }

        public List<int> GetProductIds(int userId)
        {
            return _db.WishlistItems.Where(w => w.UserId == userId).Select(w => w.ProductId).ToList();
        }

        public bool IsSaved(int userId, int productId)
        {
            return _db.WishlistItems.Any(w => w.UserId == userId && w.ProductId == productId);
        }

        public bool Toggle(int userId, int productId)
        {
            var item = _db.WishlistItems.FirstOrDefault(w => w.UserId == userId && w.ProductId == productId);

            if (item == null)
            {
                var newItem = new WishlistItem();
                newItem.UserId = userId;
                newItem.ProductId = productId;
                newItem.AddedAt = DateTime.Now;
                _db.WishlistItems.Add(newItem);
                _db.SaveChanges();
                return true;
            }

            _db.WishlistItems.Remove(item);
            _db.SaveChanges();
            return false;
        }

        public int Count(int userId)
        {
            return _db.WishlistItems.Count(w => w.UserId == userId);
        }
    }
}
