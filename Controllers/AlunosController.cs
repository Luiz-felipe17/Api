using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using nova_api.Models;

namespace nova_api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AlunosController : ControllerBase
    {
        private static List<Alunos>alunos = new List<Alunos>()
        {            
            new Alunos{Id=1, Nome="osvaldo", Nota= 10},
            new Alunos{Id=2, Nome="jeferson", Nota= 5},
            new Alunos{Id=3, Nome="agnaldo", Nota= 3},
            new Alunos{Id=4, Nome="cleiton", Nota= 8},
        };
        [HttpGet("TodosOsAlunos")]

    public ActionResult<IEnumerable<Alunos>> GetTodos()
        {
                    {
            return Ok(alunos);
        }
        }

    }
}