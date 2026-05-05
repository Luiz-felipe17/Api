using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CidadeController : ControllerBase
    {
        private static List<Cidade>cidade = new List<Cidade>()
        {            
            new Cidade{cidade="Caxias Do Sul", },
        };
        [HttpGet("Cidade")]

    public ActionResult<IEnumerable<Cidade>> GetTodos()
        {
                    {
            return Ok(cidade);
        }
        }

    }
}