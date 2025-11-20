using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces;
using RealEstate.Application.DTOs.PropertyDocument;

namespace RealEstate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PropertyDocumentController : ControllerBase
    {
        private readonly IPropertyDocumentService _documentService;

        public PropertyDocumentController(IPropertyDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var doc = await _documentService.GetByIdAsync(id);
            if (doc == null) return NotFound();
            return Ok(doc);
        }

        // Changed route to avoid conflict with GetById
        [HttpGet("property/{propertyId:guid}")]
        public async Task<IActionResult> GetDocumentsForProperty(Guid propertyId)
        {
            var docs = await _documentService.GetByPropertyIdAsync(propertyId);
            return Ok(docs);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] CreatePropertyDocumentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("File is required");

            var doc = await _documentService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = doc.Id }, doc);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePropertyDocumentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (dto.Id != Guid.Empty && dto.Id != id) return BadRequest("Id mismatch");

            var updated = await _documentService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var deleted = await _documentService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
