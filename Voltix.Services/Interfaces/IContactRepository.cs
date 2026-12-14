using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IContactRepository
    {
        void Add(ContactMessage message);
        List<ContactMessage> GetAll();
        int Count();
    }
}
