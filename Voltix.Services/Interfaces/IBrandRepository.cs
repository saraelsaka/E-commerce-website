using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IBrandRepository
    {
        List<Brand> GetAll();
        Brand? GetById(int id);
        void Add(Brand brand);
        void Update(Brand brand);
        void Delete(Brand brand);
        int Count();
    }
}
