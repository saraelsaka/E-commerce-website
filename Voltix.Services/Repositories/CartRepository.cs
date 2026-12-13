using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly VoltixDbContext _db;

        public CartRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public Cart? GetCartByUserId(int userId)
        {
            return _db.Carts.FirstOrDefault(c => c.UserId == userId);
        }

        public Cart GetOrCreateCart(int userId)
        {
            var cart = _db.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart();
                cart.UserId = userId;
                _db.Carts.Add(cart);
                _db.SaveChanges();
            }

            return cart;
        }

        public List<CartItem> GetItems(int cartId)
        {
            return _db.CartItems
                .Include(i => i.Product)
                .ThenInclude(p => p.Images)
                .Include(i => i.Product)
                .ThenInclude(p => p.Brand)
                .Include(i => i.Product)
                .ThenInclude(p => p.Category)
                .Where(i => i.CartId == cartId)
                .ToList();
        }

        public CartItem? GetItem(int cartItemId)
        {
            return _db.CartItems.FirstOrDefault(i => i.CartItemId == cartItemId);
        }

        public CartItem? GetItemByProduct(int cartId, int productId)
        {
            return _db.CartItems.FirstOrDefault(i => i.CartId == cartId && i.ProductId == productId);
        }

        public void AddItem(CartItem item)
        {
            _db.CartItems.Add(item);
        }

        public void RemoveItem(CartItem item)
        {
            _db.CartItems.Remove(item);
        }

        public void RemoveItems(List<CartItem> items)
        {
            _db.CartItems.RemoveRange(items);
        }

        public int GetItemCount(int userId)
        {
            return _db.CartItems.Where(i => i.Cart.UserId == userId).Sum(i => (int?)i.Quantity) ?? 0;
        }
    }
}
