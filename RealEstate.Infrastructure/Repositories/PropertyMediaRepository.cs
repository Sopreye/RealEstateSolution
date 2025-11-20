using Microsoft.EntityFrameworkCore;
using RealEsatate.Application.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories
{
    public class PropertyMediaRepository : BaseRepository<PropertyMedia>, IPropertyMediaRepository
    {
        public PropertyMediaRepository(RealEstateDbContext context) : base(context) {   }

        // You can add custom queries here if needed
        public async Task<IEnumerable<PropertyMedia>> GetMediaByPropertyIdAsync(Guid propertyId)
        {
            return await _context.PropertyMedias
                .Where(m => m.PropertyId == propertyId)
                .ToListAsync();
        }
        public async Task<PropertyMedia?> GetFeaturedMediaAsync(Guid propertyId)
        {
            return await _context.PropertyMedias
                .Where(m => m.PropertyId == propertyId && m.IsFeatured)
                .FirstOrDefaultAsync();
        }
        public async Task DeleteAsync(Guid id)
        {
            var media = await _context.PropertyMedias.FindAsync(id);
            if (media != null)
            {
                _context.PropertyMedias.Remove(media);
                await _context.SaveChangesAsync();
            }
        }


    }
}
