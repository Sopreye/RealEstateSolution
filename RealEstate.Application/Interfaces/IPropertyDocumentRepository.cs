using RealEatate.Domain.Entities;
using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;


namespace RealEstate.Application.Interfaces
{
    public interface IPropertyDocumentRepository : IRepository<PropertyDocument>
    {
        Task<IEnumerable<PropertyDocument>> GetDocumentsByPropertyIdAsync(Guid propertyId);
        Task<IEnumerable<PropertyDocument>> GetVerifiedDocumentsAsync(Guid propertyId);
        Task DeleteAsync(Guid id);
    }
}
