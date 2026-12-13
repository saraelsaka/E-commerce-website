using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        List<Category> GetForMenu();
        Category? GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(Category category);
        int Count();
    }
}
