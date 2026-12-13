using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class PromoCodeRepository : IPromoCodeRepository
    {
        private readonly VoltixDbContext _db;

        public PromoCodeRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<PromoCode> GetAll()
        {
            return _db.PromoCodes.OrderByDescending(c => c.PromoCodeId).ToList();
        }

        public PromoCode? GetById(int id)
        {
            return _db.PromoCodes.FirstOrDefault(c => c.PromoCodeId == id);
        }

        public PromoCode? GetByCode(string code)
        {
            // codes are stored in capitals, and the customer may type small letters
            string wanted = code.Trim().ToUpper();
            return _db.PromoCodes.FirstOrDefault(c => c.Code == wanted);
        }

        public void Add(PromoCode code)
        {
            _db.PromoCodes.Add(code);
        }

        public void Update(PromoCode code)
        {
            _db.PromoCodes.Update(code);
        }

        public void Delete(PromoCode code)
        {
            _db.PromoCodes.Remove(code);
        }
    }
}
