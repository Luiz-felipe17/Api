using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UsuarioController : ControllerBase
    {
        private static List<Usuario>usuario = new List<Usuario>()
        {            
            new Usuario{ Nome="Thiago", Idade= 30},
            };
        [HttpGet("TodosOsUsuarios")]

    public ActionResult<IEnumerable<Usuario>> GetTodos()
        {
                    {
            return Ok(usuario);
        }
        }

    }
}
