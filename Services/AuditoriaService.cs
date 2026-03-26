using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class AuditoriaService
    {
        private Stack<string> _historico = new();

        public void Registrar(string mensagem)
        {
            _historico.Push(mensagem);
        }

        public string Desfazer()
        {
            if (_historico.Count == 0)
                return "Nada para desfazer.";

            return _historico.Pop();
        }
    }
}
