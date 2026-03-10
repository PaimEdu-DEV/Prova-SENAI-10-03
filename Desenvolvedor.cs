using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Prova12026;

namespace Prova12026
{
    public class Desenvolvedor : Funcionario
    {

        public override void CalcularBonificacao(){
            Console.WriteLine($"Desenvolvedor recebeu 2000 de salário + 500 de bonificação");
        }
    }
}