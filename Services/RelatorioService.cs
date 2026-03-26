using SmartNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class RelatorioService
    {
        public void ImprimirRelatorio(IEnumerable<Dispositivo> colecao)
        {
            Console.WriteLine("\n--- RELATÓRIO ---");

            foreach (var d in colecao)
            {
                Console.WriteLine($"Nome: {d.Nome}");
                Console.WriteLine($"MAC: {d.MacAddress}");
                Console.WriteLine($"IP: {d.EnderecoIP}");
                Console.WriteLine($"Fabricante: {d.Fabricante}");
                Console.WriteLine($"Consumo: {d.ConsumoBanda} Mbps");
                Console.WriteLine($"Conectado em: {d.DataConexao}");
                Console.WriteLine("----------------------");
            }

            Console.ReadKey();
            Console.Clear();
        }
    }
}
