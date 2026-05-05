using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{ 
    [ApiController]
    [Route("api/[Controller]")]
    public class CarrosController : ControllerBase
    {
        private static List<Carros>carros = new List<Carros>()
        {            
            new Carros{Id=1, Marca="Mercedes-AMG", Modelo= "C63", Preco= 900000},
            new Carros{Id=2, Marca="BMW", Modelo= "M5 Coupé", Preco= 600000},
            new Carros{Id=3, Marca="Ferrari", Modelo= "SF90", Preco= 8000000},
            new Carros{Id=4, Marca="Honda", Modelo= "NSX", Preco= 400000},
        };
        [HttpGet("TodosOsCarrosDisponiveis")]

    public ActionResult<IEnumerable<Carros>> GetTodos()
        {
                    {
            return Ok(carros);
        }
        }

    }
}