using SmartNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Services
{
    public class DashboardService
    {
        public void Exibir(List<Dispositivo> dispositivos)
        {
            Console.WriteLine("\n=== DASHBOARD ===");

            double total = dispositivos.Sum(d => d.ConsumoBanda);
            Console.WriteLine($"Consumo total: {total} Mbps");

            var top3 = dispositivos
                .OrderByDescending(d => d.ConsumoBanda)
                .Take(3);

            Console.WriteLine("\nTop 3 consumo:");

            foreach (var d in top3)
                Console.WriteLine($"{d.Nome} - {d.ConsumoBanda}");

            var fabricantes = dispositivos
                .GroupBy(d => d.Fabricante)
                .Select(g => new { Fabricante = g.Key, Quantidade = g.Count() });

            Console.WriteLine("\nFabricantes conectados:");

            foreach (var f in fabricantes)
                Console.WriteLine($"{f.Fabricante}: {f.Quantidade}");

            var anomalias = dispositivos
                .Where(d => d.ConsumoBanda > 500);

            foreach (var a in anomalias)
                Console.WriteLine($"ALERTA: {a.Nome} consumindo {a.ConsumoBanda} Mbps");
        }
    }
}
