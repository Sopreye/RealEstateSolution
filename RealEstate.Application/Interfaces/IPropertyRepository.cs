using RealEstate.Application.Interfaces;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;

namespace RealEsatate.Application.Interfaces;

public interface IPropertyRepository : IRepository<BaseProperty>
{
    Task<IEnumerable<BaseProperty>> GetByCityAsync(string city);
    Task<IEnumerable<BaseProperty>> GetByOwnerIdAsync(string ownerId);
    Task DeleteAsync(Guid id);
}
