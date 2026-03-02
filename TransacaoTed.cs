using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class TransacaoTed : Transacao
    {
        public override bool Validar()
        {
            return base.Validar() && _valor > 5000;
        }
    }
}
