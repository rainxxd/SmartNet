using SmartNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class FirewallService
    {
        public List<Dispositivo> Aplicar(List<Dispositivo> ativos, Func<Dispositivo, bool> regra)
        {
            var bloqueados = ativos.Where(regra).ToList();

            foreach (var d in bloqueados)
                ativos.Remove(d);

            return bloqueados;
        }
    }
}
