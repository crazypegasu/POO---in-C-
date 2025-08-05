using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO___in_C_.Models
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Age { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome {Nome} é e minha idade é {Age}");
        }
    }
} 