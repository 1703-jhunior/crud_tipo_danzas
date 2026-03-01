using DtoModel.Danza;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.DanzaB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class DanzaController : ControllerBase
    {
        private readonly IDanzaBussnies _bussnies;

        public DanzaController(IDanzaBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<DanzaDto>>> GetAll()
            => Ok(await _bussnies.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<DanzaDto>> GetById(int id)
        {
            DanzaDto? danza = await _bussnies.GetById(id);
            if (danza == null) return NotFound(new { message = "Danza no encontrada" });
            return Ok(danza);
        }

        [HttpPost]
        public async Task<ActionResult<DanzaDto>> Create([FromBody] DanzaDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            DanzaDto result = await _bussnies.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<ActionResult<DanzaDto>> Update([FromBody] DanzaDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            DanzaDto? result = await _bussnies.Update(request);
            if (result == null) return NotFound(new { message = "Danza no encontrada" });
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            DanzaDto? danza = await _bussnies.GetById(id);
            if (danza == null) return NotFound(new { message = "Danza no encontrada" });
            await _bussnies.Delete(id);
            return NoContent();
        }
    }
}