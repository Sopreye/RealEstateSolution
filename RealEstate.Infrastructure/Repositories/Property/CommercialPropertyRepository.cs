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
    public class CommercialPropertyRepository : BaseRepository<CommercialProperty>, ICommercialPropertyRepository
    {
        //private new readonly RealEstateDbContext _context;

        public CommercialPropertyRepository(RealEstateDbContext context) : base(context)
        {
            //_context = context;
        }

        public async Task<IEnumerable<CommercialProperty>> GetWithAgentsAsync()
        {
            return await _context.CommercialProperties
                //.Include(c => c.AgentId)
                .ToListAsync();
        }
    }
}
