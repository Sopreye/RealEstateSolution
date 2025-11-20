using AutoMapper;
using RealEstate.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Services.Common
{
    public abstract class BasePropertyService<TEntity, TPropertyDto, TCreateDto, TUpdateDto>  : IPropertyService<TPropertyDto, TCreateDto, TUpdateDto> where TEntity : class
    {
        protected readonly IRepository<TEntity> _repo;
        protected readonly IMapper _mapper;

        protected BasePropertyService(IRepository<TEntity> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public virtual async Task<IEnumerable<TPropertyDto>> GetAllAsync()
        {
            var entities = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<TPropertyDto>>(entities);
        }

        public virtual async Task<TPropertyDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return _mapper.Map<TPropertyDto>(entity);
        }

        public virtual async Task<TPropertyDto> CreateAsync(TCreateDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            await _repo.AddAsync(entity);
            return _mapper.Map<TPropertyDto>(entity);
        }

        public virtual async Task<TPropertyDto?> UpdateAsync(Guid id, TUpdateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return default;

            _mapper.Map(dto, entity);
            await _repo.UpdateAsync(entity);
            return _mapper.Map<TPropertyDto>(entity);
        }

        public virtual async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity);
            return true;
        }
    }
}
