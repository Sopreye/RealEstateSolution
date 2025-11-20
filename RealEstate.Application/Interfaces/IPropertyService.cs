using RealEstate.Application.DTOs.Property;

namespace RealEstate.Application.Interfaces
{
    public interface IPropertyService<TPropertyDto, TCreateDto, TUpdateDto>
    {
        Task<TPropertyDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<TPropertyDto>> GetAllAsync();
        Task<TPropertyDto> CreateAsync(TCreateDto dto);
        Task<TPropertyDto?> UpdateAsync(Guid id, TUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
