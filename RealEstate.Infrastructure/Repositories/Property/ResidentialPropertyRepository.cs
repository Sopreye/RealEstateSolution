using Microsoft.EntityFrameworkCore;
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
    public class ResidentialPropertyRepository : BaseRepository<ResidentialProperty>, IResidentialPropertyRepository
    {
        
        public ResidentialPropertyRepository(RealEstateDbContext context) : base(context)
        {
            //_context = context;
        }

        public async Task<IEnumerable<ResidentialProperty>> GetPropertiesWithOwnersAsync()
        {
            return await _context.ResidentialProperties
                //.Include(p => p.OwnerId)
                .ToListAsync();
        }
    }
}
