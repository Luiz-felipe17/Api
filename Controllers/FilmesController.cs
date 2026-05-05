using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class FilmesController : ControllerBase
    {
        private static List<Filmes>filmes = new List<Filmes>()
        {            
            new Filmes{ Nome="Interestelar"},
            new Filmes{ Nome="Destruidores de Estrela"},
            new Filmes{ Nome="avengers"},
            };
        [HttpGet("TodosOsFilmes")]

    public ActionResult<IEnumerable<Filmes>> GetTodos()
        {
                    {
            return Ok(filmes);
        }
        }

    }
}