using Microsoft.EntityFrameworkCore;
using RealEatate.Domain.Entities;
using RealEsatate.Application.Interfaces;
using RealEstate.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Infrastructure.Repositories
{
    public class PropertyDocumentRepository
    : BaseRepository<PropertyDocument>, IPropertyDocumentRepository
    {
        public PropertyDocumentRepository(RealEstateDbContext context) : base(context) {    }

        public async Task<IEnumerable<PropertyDocument>> GetDocumentsByPropertyIdAsync(Guid propertyId)
        {
            return await _context.PropertyDocuments
                .Where(d => d.PropertyId == propertyId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PropertyDocument>> GetVerifiedDocumentsAsync(Guid propertyId)
        {
            return await _context.PropertyDocuments
                .Where(d => d.PropertyId == propertyId && d.Verified)
                .ToListAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var document = await _context.PropertyDocuments.FindAsync(id);
            if (document != null)
            {
                _context.PropertyDocuments.Remove(document);
                await _context.SaveChangesAsync();
            }
        }

    }

}
