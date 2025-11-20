using RealEstate.Domain.Entities.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces.PropertyRepoType
{
    public interface IResidentialPropertyRepository : IRepository<ResidentialProperty>
    {
        // Add Residential-specific queries here later
    }
}
