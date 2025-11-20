using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs.Property.Commercial;
using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Application.DTOs.Property.LandIndustrial;
using RealEstate.Application.DTOs.Property.Residetial;
using RealEstate.Application.DTOs.Property.SpecialUse;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Services.PropertyType;

namespace RealEstate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly IResidentialPropertyService _residential;
        private readonly ICommercialPropertyService _commercial;
        private readonly ILandIndustrialPropertyService _LandIndustrial;
        private readonly ISpecialUsePropertyService _SpecialUse;

        public PropertyController(
            IResidentialPropertyService residential,
            ICommercialPropertyService commercial,
            ILandIndustrialPropertyService LandIndustrial,
            ISpecialUsePropertyService SpecialUse)
        {
            _residential = residential;
            _commercial = commercial;
            _LandIndustrial = LandIndustrial;
            _SpecialUse = SpecialUse;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllProperties()
        {
            var residential = await _residential.GetAllAsync();
            var commercial = await _commercial.GetAllAsync();
            var land = await _LandIndustrial.GetAllAsync();
            var special = await _SpecialUse.GetAllAsync();

            var allProperties = residential
                .Cast<BasePropertyDto>()
                .Concat(commercial)
                .Concat(land)
                .Concat(special);

            return Ok(allProperties);
        }

        [HttpGet("residential")]
        public async Task<IActionResult> GetAllResidential() =>
            Ok(await _residential.GetAllAsync());

        [HttpGet("commercial")]
        public async Task<IActionResult> GetAllCommercial() =>
            Ok(await _commercial.GetAllAsync());

        [HttpGet("LandIndustrial")]
        public async Task<IActionResult> GetAllLandIndustrial() =>
            Ok(await _LandIndustrial.GetAllAsync());

        [HttpGet("special")]
        public async Task<IActionResult> GetAllSpecial() =>
            Ok(await _SpecialUse.GetAllAsync());


        [HttpGet("residential/{id:guid}")]
        public async Task<IActionResult> GetResidential(Guid id)
        {
            var property = await _residential.GetByIdAsync(id);
            if (property == null) return NotFound();
            return Ok(property);
        }

        [HttpGet("commercial/{id:guid}")]
        public async Task<IActionResult> GetCommercial(Guid id)
        {
            var property = await _commercial.GetByIdAsync(id);
            if (property == null) return NotFound();
            return Ok(property);
        }

        [HttpGet("LandIndustrial/{id:guid}")]
        public async Task<IActionResult> GetLandIndustrial(Guid id)
        {
            var property = await _LandIndustrial.GetByIdAsync(id);
            if (property == null) return NotFound();
            return Ok(property);
        }

        [HttpGet("special/{id:guid}")]
        public async Task<IActionResult> GetSpecial(Guid id)
        {
            var property = await _SpecialUse.GetByIdAsync(id);
            if (property == null) return NotFound();
            return Ok(property);
        }


        [HttpPost("residential")]
        public async Task<IActionResult> CreateResidential([FromBody] CreateResidentialPropertyDto dto)
        {
            var created = await _residential.CreateAsync(dto);
            return CreatedAtAction(nameof(GetResidential), new { id = created.Id }, created);
        }

        [HttpPost("commercial")]
        public async Task<IActionResult> CreateCommercial([FromBody] CreateCommercialPropertyDto dto)
        {
            var created = await _commercial.CreateAsync(dto);
            return CreatedAtAction(nameof(GetCommercial), new { id = created.Id }, created);
        }

        [HttpPost("LandIndustrial")]
        public async Task<IActionResult> CreateLandIndustrial([FromBody] CreateLandIndustrialPropertyDto dto)
        {
            var created = await _LandIndustrial.CreateAsync(dto);
            return CreatedAtAction(nameof(GetLandIndustrial), new { id = created.Id }, created);
        }

        [HttpPost("special")]
        public async Task<IActionResult> CreateSpecial([FromBody] CreateSpecialUsePropertyDto dto)
        {
            var created = await _SpecialUse.CreateAsync(dto);
            return CreatedAtAction(nameof(GetSpecial), new { id = created.Id }, created);
        }


        [HttpPut("residential/{id:guid}")]
        public async Task<IActionResult> UpdateResidential(Guid id, [FromBody] UpdateResidentialPropertyDto dto)
        {
            var updated = await _residential.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPut("commercial/{id:guid}")]
        public async Task<IActionResult> UpdateCommercial(Guid id, [FromBody] UpdateCommercialPropertyDto dto)
        {
            var updated = await _commercial.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPut("LandIndustrial/{id:guid}")]
        public async Task<IActionResult> UpdateLandIndustrial(Guid id, [FromBody] UpdateLandIndustrialPropertyDto dto)
        {
            var updated = await _LandIndustrial.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPut("special/{id:guid}")]
        public async Task<IActionResult> UpdateSpecial(Guid id, [FromBody] UpdateSpecialUsePropertyDto dto)
        {
            var updated = await _SpecialUse.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }


        [HttpDelete("residential/{id:guid}")]
        public async Task<IActionResult> DeleteResidential(Guid id)
        {
            await _residential.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete("commercial/{id:guid}")]
        public async Task<IActionResult> DeleteCommercial(Guid id)
        {
            await _commercial.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete("LandIndustrial/{id:guid}")]
        public async Task<IActionResult> DeleteLandIndustrial(Guid id)
        {
            await _LandIndustrial.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete("special/{id:guid}")]
        public async Task<IActionResult> DeleteSpecial(Guid id)
        {
            await _SpecialUse.DeleteAsync(id);
            return NoContent();
        }
    }
}
