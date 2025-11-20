//using AutoMapper;
//using RealEsatate.Application.Interfaces;
//using RealEstate.Application.DTOs.Property;
//using RealEstate.Application.Interfaces;
//using RealEstate.Domain.Entities;


//namespace RealEstate.Application.Services
//{
//    public class PropertyService : IPropertyService
//    {
//        private readonly IPropertyRepository _propertyRepository;
//        private readonly IMapper _mapper;

//        public PropertyService(IPropertyRepository propertyRepository, IMapper mapper)
//        {
//            _propertyRepository = propertyRepository;
//            _mapper = mapper;
//        }

//        public async Task<PropertyDto?> GetByIdAsync(Guid id)
//        {
//            var property = await _propertyRepository.GetByIdAsync(id);
//            return property == null ? null : _mapper.Map<PropertyDto>(property);
//        }

//        public async Task<IEnumerable<PropertyDto>> GetAllAsync()
//        {
//            var properties = await _propertyRepository.GetAllAsync();
//            return _mapper.Map<IEnumerable<PropertyDto>>(properties);
//        }

//        public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto)
//        {
//            var property = _mapper.Map<Property>(dto);
//            await _propertyRepository.AddAsync(property);
//            return _mapper.Map<PropertyDto>(property);
//        }

//        public async Task<PropertyDto?> UpdateAsync(Guid id, UpdatePropertyDto dto)
//        {
//            var existing = await _propertyRepository.GetByIdAsync(id);
//            if (existing == null) return null;

//            _mapper.Map(dto, existing);
//            await _propertyRepository.UpdateAsync(existing);
//            return _mapper.Map<PropertyDto>(existing);
//        }

//        public async Task<bool> DeleteAsync(Guid id)
//        {
//            var existing = await _propertyRepository.GetByIdAsync(id);
//            if (existing == null) return false;

//            await _propertyRepository.DeleteAsync(id);
//            return true;
//        }
//    }
//}
