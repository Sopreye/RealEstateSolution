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
    public class SpecialUsePropertyRepository : BaseRepository<SpecialUseProperty>, ISpecialUsePropertyRepository
    {
        public SpecialUsePropertyRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
