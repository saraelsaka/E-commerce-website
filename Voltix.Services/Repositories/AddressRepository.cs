using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly VoltixDbContext _db;

        public AddressRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<Address> GetByUser(int userId)
        {
            return _db.Addresses.Where(a => a.UserId == userId).OrderByDescending(a => a.IsDefault).ToList();
        }

        public Address? GetDefault(int userId)
        {
            return _db.Addresses.FirstOrDefault(a => a.UserId == userId && a.IsDefault);
        }

        public Address? GetById(int addressId)
        {
            return _db.Addresses.FirstOrDefault(a => a.AddressId == addressId);
        }

        public void Add(Address address)
        {
            _db.Addresses.Add(address);
        }

        public void Update(Address address)
        {
            _db.Addresses.Update(address);
        }

        public void Delete(Address address)
        {
            _db.Addresses.Remove(address);
        }

        // only one address per customer can be the default
        public void ClearDefault(int userId)
        {
            var addresses = _db.Addresses.Where(a => a.UserId == userId && a.IsDefault).ToList();

            foreach (var address in addresses)
            {
                address.IsDefault = false;
            }
        }
    }
}
