using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly VoltixDbContext _db;

        public CategoryRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<Category> GetAll()
        {
            return _db.Categories.Include(c => c.Products).OrderBy(c => c.SortOrder).ToList();
        }

        public List<Category> GetForMenu()
        {
            return _db.Categories.Where(c => c.ShowInMenu).OrderBy(c => c.SortOrder).ToList();
        }

        public Category? GetById(int id)
        {
            return _db.Categories.FirstOrDefault(c => c.CategoryId == id);
        }

        public void Add(Category category)
        {
            _db.Categories.Add(category);
        }

        public void Update(Category category)
        {
            _db.Categories.Update(category);
        }

        public void Delete(Category category)
        {
            _db.Categories.Remove(category);
        }

        public int Count()
        {
            return _db.Categories.Count();
        }
    }
}
