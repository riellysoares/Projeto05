using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class PessoaFisica : Cliente
    {
        public string CPF { get; set; }

        public override void ExibirDocumento()
        {
            Console.WriteLine($"CPF: {CPF}");
        }
    }

}
