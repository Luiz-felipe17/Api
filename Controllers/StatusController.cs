using Microsoft.AspNetCore.Mvc;
using nova_api.Models;


namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StatusController : ControllerBase
    {
        private static List<StatusModel>status = new List<StatusModel>()
        {            
            new StatusModel{mensagem="API Online."},
        };
        [HttpGet("StatusDoModel")]

    public ActionResult<IEnumerable<StatusModel>> GetTodos()
        {
                    {
            return Ok(status);
        }
        }

    }
}