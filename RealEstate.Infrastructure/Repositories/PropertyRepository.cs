//using Microsoft.EntityFrameworkCore;
//using RealEsatate.Application.Interfaces;
//using RealEstate.Domain.Common;
//using RealEstate.Domain.Entities;
//using RealEstate.Infrastructure.Data;

//namespace RealEstate.Infrastructure.Repositories
//{
//    public class PropertyRepository : BaseRepository<BaseProperty>, IPropertyRepository
//    {
//        public PropertyRepository(RealEstateDbContext context) : base(context)
//        {
//        }
//        //public PropertyRepository(RealEstateDbContext context) : base(context) {     }

//        public async Task<IEnumerable<BaseProperty>> GetByCityAsync(string city)
//        {
//            return await _context.Properties
//                .Include(p => p.Media)
//                .Include(p => p.Documents)
//                .Where(p => p.City == city)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<BaseProperty>> GetByOwnerIdAsync(string ownerId)
//        {
//            return await _context.Properties
//                .Include(p => p.Media)
//                .Include(p => p.Documents)
//                .Where(p => p.OwnerId == ownerId)
//                .ToListAsync();
//        }

//        public async Task DeleteAsync(Guid id)
//        {
//            var property = await _context.Properties.FindAsync(id);
//            if (property != null)
//            {
//                _context.Properties.Remove(property);
//                await _context.SaveChangesAsync();
//            }
//        }
//    }
//}
