using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nova_api.Models
{
    public class Carros
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public decimal Preco { get; set; }
    }
}