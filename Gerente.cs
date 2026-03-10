using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Prova12026;

namespace Prova12026
{
    public class Gerente : Funcionario
    {
        public override void CalcularBonificacao(){

            Console.WriteLine($"Gerente recebeu 6000 de salário + 800 de bonificação");
        }
    }
}