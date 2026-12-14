namespace Voltix.Services.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        IBrandRepository Brands { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        IAddressRepository Addresses { get; }
        IWishlistRepository Wishlist { get; }
        IPromoCodeRepository PromoCodes { get; }
        IContactRepository ContactMessages { get; }

        int Save();
        Task<int> SaveAsync();
    }
}
