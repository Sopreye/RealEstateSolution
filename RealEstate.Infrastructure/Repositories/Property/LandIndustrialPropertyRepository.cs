using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Domain.Entities.Property;
using RealEstate.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Infrastructure.Repositories.Property
{
    public class LandIndustrialPropertyRepository : BaseRepository<LandIndustrialProperty>, ILandIndustrialPropertyRepository
    {
        public LandIndustrialPropertyRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
