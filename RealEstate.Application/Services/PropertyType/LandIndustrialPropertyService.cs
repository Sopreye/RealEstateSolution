using AutoMapper;
using RealEstate.Application.DTOs.Property.LandIndustrial;
using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Services.Common;
using RealEstate.Domain.Entities.Property;

namespace RealEstate.Application.Services.PropertyType
{
    public class LandIndustrialPropertyService : BasePropertyService<LandIndustrialProperty, LandIndustrialPropertyDto, CreateLandIndustrialPropertyDto, UpdateLandIndustrialPropertyDto>, ILandIndustrialPropertyService
    {
        public LandIndustrialPropertyService(ILandIndustrialPropertyRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }
    }
}
