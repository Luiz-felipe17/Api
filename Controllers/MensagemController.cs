using Microsoft.AspNetCore.Mvc;
using nova_api.Models;
namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class MensagemController : ControllerBase
    {
        private static List<Mensagem>mensagem = new List<Mensagem>()
        {            
            new Mensagem{mensagem="Bem-vindo à API .NET 8."},
        };
        [HttpGet("Mensagem")]

    public ActionResult<IEnumerable<Mensagem>> GetTodos()
        {
                    {
            return Ok(mensagem);
        }
        }

    }
}