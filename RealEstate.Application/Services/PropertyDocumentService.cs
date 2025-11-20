using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using RealEatate.Domain.Entities;
using RealEsatate.Application.Interfaces;
using RealEstate.Application.DTOs.PropertyDocument;
using RealEstate.Application.Interfaces;

namespace RealEstate.Application.Services
{
    public class PropertyDocumentService : IPropertyDocumentService
    {
        private readonly IPropertyDocumentRepository _documentRepository;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public PropertyDocumentService(IPropertyDocumentRepository documentRepository, IMapper mapper, IWebHostEnvironment env)
        {
            _documentRepository = documentRepository;
            _mapper = mapper;
            _env = env;
        }

        public async Task<PropertyDocumentDto?> GetByIdAsync(Guid id)
        {
            var doc = await _documentRepository.GetByIdAsync(id);
            if (doc == null) return null;

            var dto = _mapper.Map<PropertyDocumentDto>(doc);
            dto.FileUrl = $"{GetBaseUrl()}{doc.Document}";
            return dto;
        }
        public async Task<IEnumerable<PropertyDocumentDto>> GetByPropertyIdAsync(Guid propertyId)
        {
            var docs = await _documentRepository.GetAllAsync();
            var propertyDocs = docs.Where(d => d.PropertyId == propertyId);

            var dtoList = _mapper.Map<IEnumerable<PropertyDocumentDto>>(propertyDocs).ToList();

            foreach (var dto in dtoList)
            {
                dto.FileUrl = $"{GetBaseUrl()}{dto.Document}";
            }

            return dtoList;
        }

        public async Task<PropertyDocumentDto> AddAsync(CreatePropertyDocumentDto dto)
        {
            var relativePath = SaveFile(dto.File);

            var doc = new PropertyDocument
            {
                Id = Guid.NewGuid(),
                PropertyId = dto.PropertyId,
                Document = relativePath,
                DocumentType = dto.DocumentType,
                IssueDate = dto.IssueDate,
                ExpiryDate = dto.ExpiryDate,
                Verified = false
            };

            await _documentRepository.AddAsync(doc);

            var result = _mapper.Map<PropertyDocumentDto>(doc);
            result.FileUrl = $"{GetBaseUrl()}{doc.Document}";
            return result;
        }


        public async Task<PropertyDocumentDto?> UpdateAsync(Guid id, UpdatePropertyDocumentDto dto)
        {
            var doc = await _documentRepository.GetByIdAsync(id);
            if (doc == null) return null;

            // Update allowed fields
            doc.DocumentType = dto.DocumentType ?? doc.DocumentType;
            doc.IssueDate = dto.IssueDate ?? doc.IssueDate;
            doc.ExpiryDate = dto.ExpiryDate ?? doc.ExpiryDate;
            doc.Verified = dto.Verified ?? doc.Verified;

            await _documentRepository.UpdateAsync(doc);

            var updatedDto = _mapper.Map<PropertyDocumentDto>(doc);
            updatedDto.FileUrl = $"{GetBaseUrl()}{doc.Document}";
            return updatedDto;
        }



        public async Task<bool> DeleteAsync(Guid id)
        {
            var doc = await _documentRepository.GetByIdAsync(id);
            if (doc == null) return false;

            await _documentRepository.DeleteAsync(doc);
            return true;
        }
        private string GetBaseUrl()
        {
            // adjust if using reverse proxy
            return "https://localhost:7210";
        }
        private string SaveFile(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // return relative path to store in DB
            return $"/uploads/{uniqueFileName}";
        }
    }
}
