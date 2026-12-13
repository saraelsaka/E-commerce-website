using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IAddressRepository
    {
        List<Address> GetByUser(int userId);
        Address? GetDefault(int userId);
        Address? GetById(int addressId);
        void Add(Address address);
        void Update(Address address);
        void Delete(Address address);
        void ClearDefault(int userId);
    }
}
