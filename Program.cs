using SmartNet.Models;
using SmartNet.Services;
using System;

class Program
{
    static DhcpService dhcp;
    static AutenticacaoService auth;
    static FirewallService firewall;
    static AuditoriaService auditoria;
    static RelatorioService relatorio;

    static Dictionary<string, (string descricao, Action acao)> menu;

    static void Main()
    {
        Inicializar();
        InicializarMenu();

        while (true)
        {
            ExibirMenu();
            var opcao = Console.ReadLine();

            if (opcao == "0")
                break;

            Console.Clear();

            if (menu.TryGetValue(opcao, out var item))
            {
                item.acao();
            }
            else
            {
                MostrarMensagem("Opção inválida!");
            }
        }
    }

    static void Inicializar()
    {
        dhcp = new DhcpService();
        auth = new AutenticacaoService();
        firewall = new FirewallService();
        auditoria = new AuditoriaService();
        relatorio = new RelatorioService();
    }

    static void InicializarMenu()
    {
        menu = new Dictionary<string, (string, Action)>
        {
            { "1", ("Cadastrar IP", CadastrarIp) },
            { "2", ("Adicionar à fila", AdicionarFila) },
            { "3", ("Processar fila", ProcessarFila) },
            { "4", ("Dashboard", ExibirDashboard) },
            { "5", ("Relatório Ativos", RelatorioAtivos) },
            { "6", ("Firewall", AplicarFirewall) },
            { "7", ("Desfazer", Desfazer) }
        };
    }

    static void ExibirMenu()
    {
        Console.WriteLine("===== SMARTNET =====");

        foreach (var item in menu)
        {
            Console.WriteLine($"{item.Key} - {item.Value.descricao}");
        }

        Console.WriteLine("0 - Sair");
    }

    static void MostrarMensagem(string msg)
    {
        Console.WriteLine(msg);
        Console.ReadKey();
        Console.Clear();
    }

    // ===== FUNÇÕES =====

    static void CadastrarIp()
    {
        Console.Write("MAC: ");
        var mac = Console.ReadLine();

        Console.Write("IP: ");
        var ip = Console.ReadLine();

        if (!dhcp.Cadastrar(mac, ip))
            MostrarMensagem("MAC já existe!");
        else
            MostrarMensagem("IP cadastrado!");
    }

    static void AdicionarFila()
    {
        var d = new Dispositivo();

        Console.Write("MAC: ");
        d.MacAddress = Console.ReadLine();

        Console.Write("Nome: ");
        d.Nome = Console.ReadLine();

        Console.Write("Fabricante: ");
        d.Fabricante = Console.ReadLine();

        Console.Write("Consumo: ");
        if (!double.TryParse(Console.ReadLine(), out double consumo))
        {
            MostrarMensagem("Valor inválido!");
            return;
        }

        d.ConsumoBanda = consumo;

        auth.AdicionarNaFila(d);

        MostrarMensagem("Adicionado à fila!");
    }

    static void ProcessarFila()
    {
        var d = auth.ProcessarFila(dhcp);

        if (d == null)
            MostrarMensagem("Fila vazia!");
        else
        {
            auditoria.Registrar($"Autenticado: {d.Nome}");
            MostrarMensagem("Autenticado!");
        }
    }

    static void ExibirDashboard()
    {
        var ativos = auth.Ativos;

        if (!ativos.Any())
        {
            MostrarMensagem("Nenhum ativo.");
            return;
        }

        Console.WriteLine($"Total banda: {ativos.Sum(x => x.ConsumoBanda)}");

        Console.WriteLine("\nTop 3:");
        foreach (var t in ativos.OrderByDescending(x => x.ConsumoBanda).Take(3))
            Console.WriteLine($"{t.Nome} - {t.ConsumoBanda}");

        Console.WriteLine("\nFabricantes:");
        foreach (var g in ativos.GroupBy(x => x.Fabricante))
            Console.WriteLine($"{g.Key}: {g.Count()}");

        foreach (var a in ativos.Where(x => x.ConsumoBanda > 500))
            Console.WriteLine($"{a.Nome} consumo alto!");

        Console.ReadKey();
        Console.Clear();
    }

    static void RelatorioAtivos()
    {
        relatorio.ImprimirRelatorio(auth.Ativos);
    }

    static void AplicarFirewall()
    {
        Console.WriteLine("1 - Bloquear Apple");
        Console.WriteLine("2 - Bloquear >100 Mbps");

        var op = Console.ReadLine();

        Func<Dispositivo, bool> regra = op switch
        {
            "1" => d => d.Fabricante == "Apple",
            "2" => d => d.ConsumoBanda > 100,
            _ => null
        };

        if (regra == null)
        {
            MostrarMensagem("Opção inválida!");
            return;
        }

        var removidos = firewall.Aplicar(auth.Ativos, regra);

        foreach (var r in removidos)
            auditoria.Registrar($"Firewall removeu: {r.Nome}");

        MostrarMensagem("Firewall aplicado!");
    }

    static void Desfazer()
    {
        MostrarMensagem(auditoria.Desfazer());
    }
}