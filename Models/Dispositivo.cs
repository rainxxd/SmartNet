using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNet.Models
{
    public class Dispositivo
    {
        public string MacAddress { get; set; } // Ex: "AA:BB:CC:11:22"
        public string EnderecoIP { get; set; } // Ex: "192.168.0.10"
        public string Nome { get; set; }       // Ex: "PC-Contabilidade"
        public string Fabricante { get; set; } // Ex: "Dell", "Apple", "Samsung"
        public double ConsumoBanda { get; set; } // Em Mbps
        public DateTime DataConexao { get; set; }
    }
}
