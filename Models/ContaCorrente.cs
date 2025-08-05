using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO___in_C_.Models
{
    public class ContaCorrente
    {
        public ContaCorrente(int numeroConta, decimal SaldoConta)
        {
            NumeroConta = numeroConta;
            saldo = SaldoConta;
        }

        public int NumeroConta { get; set; }

        private decimal saldo; // encapsulamento de dados

        public void Sacar(decimal valor)
        {
            if (saldo >= valor)
            {
                saldo -= valor;
                Console.WriteLine($"Saque realizado com sucesso");
            }
            else
            {
                Console.WriteLine("Saldo indisponivel para saque");
            }
        }

        public void ExibaSaldo()
        {
            Console.WriteLine($"O saldo disponivel na conta é: {saldo}");
        }


    }
}