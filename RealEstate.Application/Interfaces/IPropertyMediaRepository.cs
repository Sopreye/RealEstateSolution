using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;

namespace RealEsatate.Application.Interfaces
{
    public interface IPropertyMediaRepository : IRepository<PropertyMedia>
    {
        Task<IEnumerable<PropertyMedia>> GetMediaByPropertyIdAsync(Guid propertyId);
        Task<PropertyMedia?> GetFeaturedMediaAsync(Guid propertyId);
        Task DeleteAsync(Guid id);
    }
}
