using AutoMapper;
using RealEsatate.Application.Interfaces;
using RealEstate.Application.DTOs.PropertyMedia;
using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Services
{
    public class PropertyMediaService : IPropertyMediaService
    {
        private readonly IPropertyMediaRepository _mediaRepository;
        private readonly IMapper _mapper;

        public PropertyMediaService(IPropertyMediaRepository mediaRepository, IMapper mapper)
        {
            _mediaRepository = mediaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PropertyMediaDto>> GetByPropertyIdAsync(Guid propertyId)
        {
            var media = await _mediaRepository.GetMediaByPropertyIdAsync(propertyId);
            return _mapper.Map<IEnumerable<PropertyMediaDto>>(media);
        }

        public async Task<PropertyMediaDto> AddAsync(CreatePropertyMediaDto dto)
        {
            var media = _mapper.Map<PropertyMedia>(dto);
            await _mediaRepository.AddAsync(media);
            return _mapper.Map<PropertyMediaDto>(media);
        }

        public async Task<PropertyMediaDto?> UpdateAsync(Guid id, UpdatePropertyMediaDto dto)
        {
            var existing = await _mediaRepository.GetByIdAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            await _mediaRepository.UpdateAsync(existing);
            return _mapper.Map<PropertyMediaDto>(existing);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _mediaRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await _mediaRepository.DeleteAsync(id);
            return true;
        }
    }
}
