using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Prova12026;

namespace Prova12026
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }
        private string Cpf { get; set; }
        private int Registro { get; set; }
        protected float Salario { get; set; }


        public virtual void BaterPonto(){
            Console.WriteLine($"{Nome} bateu o ponto");
        }


        public virtual void ReceberPagamento(){
            Console.WriteLine($"Recebeu seu pagamento no valor de {Salario}");
        }


        public abstract void CalcularBonificacao();

    }
}