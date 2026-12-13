using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly VoltixDbContext _db;

        public BrandRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<Brand> GetAll()
        {
            return _db.Brands.OrderBy(b => b.Name).ToList();
        }

        public Brand? GetById(int id)
        {
            return _db.Brands.FirstOrDefault(b => b.BrandId == id);
        }

        public void Add(Brand brand)
        {
            _db.Brands.Add(brand);
        }

        public void Update(Brand brand)
        {
            _db.Brands.Update(brand);
        }

        public void Delete(Brand brand)
        {
            _db.Brands.Remove(brand);
        }

        public int Count()
        {
            return _db.Brands.Count();
        }
    }
}
