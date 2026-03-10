using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public abstract class Funcionario
    {
       public string Nome { get; set; } 
       private string CPF { get; set; }
       private int Registro { get; set; }
       private float Salario { get; set; }

       public void BaterPonto()
       {
        Console.WriteLine("Bater ponto");
       }

       public void ReceberPagamento()
       {
         Console.WriteLine("Receber Pagamento");
       }
       public abstract void CalcularBonificacao();
    }
}





