using AutoMapper;
using RealEstate.Application.DTOs.Property.Commercial;
using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Services.Common;
using RealEstate.Domain.Entities.Property;

namespace RealEstate.Application.Services.PropertyType
{
    public class CommercialPropertyService : BasePropertyService<CommercialProperty, CommercialPropertyDto, CreateCommercialPropertyDto, UpdateCommercialPropertyDto>, ICommercialPropertyService
    {
        public CommercialPropertyService(ICommercialPropertyRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }
    }
}
