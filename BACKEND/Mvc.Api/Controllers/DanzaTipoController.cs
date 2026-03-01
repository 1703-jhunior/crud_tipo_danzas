using DtoModel.Danza;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.DanzaTipoB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanzaTipoController : ControllerBase
    {
        private readonly IDanzaTipoBussnies _bussnies;

        public DanzaTipoController(IDanzaTipoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<DanzaTipoDto>>> Get()
            => Ok(await _bussnies.GetAll());
    }
}