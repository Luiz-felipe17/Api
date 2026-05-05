using Microsoft.AspNetCore.Mvc;
using nova_api.Models;


namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class LivrosController : ControllerBase
    {
          private static List<Livros>livros = new List<Livros>()
        {            
            new Livros{ Nome="O Castelo"},
            new Livros{ Nome="Carta ao Pai"},
            new Livros{ Nome="A Metamorfose"},
            };
        [HttpGet("TodosOsLivros")]

    public ActionResult<IEnumerable<Livros>> GetTodos()
        {
                    {
            return Ok(livros);
        }
        }
    }
}