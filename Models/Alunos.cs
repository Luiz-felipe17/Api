using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nova_api.Models
{
    public class Alunos
    {   
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Nota { get; set; }
    }
}