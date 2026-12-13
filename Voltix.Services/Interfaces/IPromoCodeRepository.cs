using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IPromoCodeRepository
    {
        List<PromoCode> GetAll();
        PromoCode? GetById(int id);
        PromoCode? GetByCode(string code);
        void Add(PromoCode code);
        void Update(PromoCode code);
        void Delete(PromoCode code);
    }
}
