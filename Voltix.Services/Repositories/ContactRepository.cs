using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly VoltixDbContext _db;

        public ContactRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public void Add(ContactMessage message)
        {
            _db.ContactMessages.Add(message);
        }

        // newest first, because the admin reads the last one
        public List<ContactMessage> GetAll()
        {
            return _db.ContactMessages
                .OrderByDescending(m => m.ContactMessageId)
                .ToList();
        }

        public int Count()
        {
            return _db.ContactMessages.Count();
        }
    }
}
