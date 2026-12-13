using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface ICartRepository
    {
        Cart? GetCartByUserId(int userId);
        Cart GetOrCreateCart(int userId);
        List<CartItem> GetItems(int cartId);
        CartItem? GetItem(int cartItemId);
        CartItem? GetItemByProduct(int cartId, int productId);
        void AddItem(CartItem item);
        void RemoveItem(CartItem item);
        void RemoveItems(List<CartItem> items);
        int GetItemCount(int userId);
    }
}
