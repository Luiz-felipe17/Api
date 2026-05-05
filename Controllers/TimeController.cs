using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{
[ApiController]
    [Route("api/[Controller]")]
    public class TimeController : ControllerBase
    {
        private static List<Times>times = new List<Times>()
        {            
            new Times{ Nome="Grêmio"},
            new Times{ Nome="Juventude"},
            new Times{ Nome="Vasco"},
            };
        [HttpGet("TodosOsTimes")]

    public ActionResult<IEnumerable<Times>> GetTodos()
        {
                    {
            return Ok(times);
        }
        }

    }
}