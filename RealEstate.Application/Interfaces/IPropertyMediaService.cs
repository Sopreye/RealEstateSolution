using RealEstate.Application.DTOs.PropertyMedia;

namespace RealEstate.Application.Interfaces
{
    public interface IPropertyMediaService
    {
        Task<IEnumerable<PropertyMediaDto>> GetByPropertyIdAsync(Guid propertyId);
        Task<PropertyMediaDto> AddAsync(CreatePropertyMediaDto dto);
        Task<PropertyMediaDto?> UpdateAsync(Guid id, UpdatePropertyMediaDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
