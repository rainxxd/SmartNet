using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class DhcpService
    {
        private Dictionary<string, string> _reservas = new();

        public bool Cadastrar(string mac, string ip)
        {
            if (_reservas.ContainsKey(mac))
                return false;

            _reservas[mac] = ip;
            return true;
        }

        public string ObterIP(string mac)
        {
            return _reservas.TryGetValue(mac, out var ip)
                ? ip
                : "IP NÃO RESERVADO";
        }
    }
}
