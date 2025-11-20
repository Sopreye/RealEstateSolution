using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces;
using RealEstate.Application.DTOs.PropertyMedia;

namespace RealEstate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PropertyMediaController : ControllerBase
    {
        private readonly IPropertyMediaService _mediaService;

        public PropertyMediaController(IPropertyMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        // Avoid route collisions and require a GUID
        [HttpGet("property/{propertyId:guid}")]
        public async Task<IActionResult> GetMediaForProperty(Guid propertyId)
        {
            var media = await _mediaService.GetByPropertyIdAsync(propertyId);
            return Ok(media);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddMedia([FromForm] CreatePropertyMediaDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("File is required");

            var med = await _mediaService.AddAsync(dto);
            // Return location of the media list for the property
            return CreatedAtAction(nameof(GetMediaForProperty), new { propertyId = med.PropertyId }, med);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteMedia(Guid id)
        {
            var deleted = await _mediaService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
