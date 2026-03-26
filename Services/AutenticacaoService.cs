using SmartNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class AutenticacaoService
    {
        public Queue<Dispositivo> Fila { get; } = new();
        public List<Dispositivo> Ativos { get; } = new();

        public void AdicionarNaFila(Dispositivo d)
        {
            Fila.Enqueue(d);
        }

        public Dispositivo ProcessarFila(DhcpService dhcp)
        {
            if (Fila.Count == 0)
                return null;

            var dispositivo = Fila.Dequeue();

            dispositivo.EnderecoIP = dhcp.ObterIP(dispositivo.MacAddress);
            dispositivo.DataConexao = DateTime.Now;

            Ativos.Add(dispositivo);

            return dispositivo;
        }
    }
}
