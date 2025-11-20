using Microsoft.AspNetCore.Http;
using RealEstate.Application.DTOs.Property;
using RealEstate.Application.DTOs.PropertyDocument;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces
{
    public interface IPropertyDocumentService
    {
        Task<PropertyDocumentDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<PropertyDocumentDto>> GetByPropertyIdAsync(Guid propertyId);
        Task<PropertyDocumentDto> AddAsync(CreatePropertyDocumentDto dto);
        Task<PropertyDocumentDto?> UpdateAsync(Guid id, UpdatePropertyDocumentDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
