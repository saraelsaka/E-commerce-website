using Voltix.Data;
using Voltix.Services.Interfaces;
using Voltix.Services.Repositories;

namespace Voltix.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly VoltixDbContext _db;

        public UnitOfWork(VoltixDbContext db)
        {
            _db = db;
            Products = new ProductRepository(db);
            Categories = new CategoryRepository(db);
            Brands = new BrandRepository(db);
            Carts = new CartRepository(db);
            Orders = new OrderRepository(db);
            Addresses = new AddressRepository(db);
            Wishlist = new WishlistRepository(db);
            PromoCodes = new PromoCodeRepository(db);
            ContactMessages = new ContactRepository(db);
        }

        public IProductRepository Products { get; private set; }
        public ICategoryRepository Categories { get; private set; }
        public IBrandRepository Brands { get; private set; }
        public ICartRepository Carts { get; private set; }
        public IOrderRepository Orders { get; private set; }
        public IAddressRepository Addresses { get; private set; }
        public IWishlistRepository Wishlist { get; private set; }
        public IPromoCodeRepository PromoCodes { get; private set; }
        public IContactRepository ContactMessages { get; private set; }

        public int Save()
        {
            return _db.SaveChanges();
        }

        public Task<int> SaveAsync()
        {
            return _db.SaveChangesAsync();
        }
    }
}
