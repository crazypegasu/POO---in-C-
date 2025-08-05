using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO___in_C_.Models
{
    public class Aluno : Pessoa // nessa linha fazemos uma herança de dados de outra classa
    {
        public string EmailAluno { get; set; }
        public int nota { get; set; }
    }
}