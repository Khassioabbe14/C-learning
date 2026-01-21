using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Collections.Generic;

public static class Registro
{
    public static string ReadCnpj()
    {
        Console.Write("Digite o seu CNPJ pessoal: ");
        return Console.ReadLine() ?? "";
    }

    public static string ReadNomeFantasia()
    {
        Console.Write("Digite o nome fantasia: ");
        return Console.ReadLine() ?? "";
    }

    public static string ReadEmail()
    {
        while (true)
        {
            Console.Write("Digite o e-mail (obrigatório): ");
            string email = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("E-mail é obrigatório.");
                continue;
            }
            try
            {
                var addr = new MailAddress(email);
                return email;
            }
            catch
            {
                Console.WriteLine("E-mail inválido. Tente novamente.");
            }
        }
    }

    public static string ReadPhone()
    {
        while (true)
        {
            Console.Write("Digite o telefone (obrigatório, com DDD): ");
            string phone = Console.ReadLine() ?? "";
            string digits = Regex.Replace(phone ?? "", @"\D", "");
            if (string.IsNullOrWhiteSpace(digits))
            {
                Console.WriteLine("Telefone é obrigatório.");
                continue;
            }
            // Accept 10 (sem 9) or 11 digits (com 9) typical in BR
            if (digits.Length == 10 || digits.Length == 11)
                return digits;
            Console.WriteLine("Telefone inválido. Insira o DDD e o número (10 ou 11 dígitos). Tente novamente.");
        }
    }

    public static string ReadOptionalPhone()
    {
        while (true)
        {
            Console.Write("Digite outro telefone (opcional, Enter para pular): ");
            string phone = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(phone)) return "";
            string digits = Regex.Replace(phone ?? "", @"\D", "");
            if (digits.Length == 10 || digits.Length == 11)
                return digits;
            Console.WriteLine("Telefone inválido. Insira o DDD e o número (10 ou 11 dígitos), ou pressione Enter para pular.");
        }
    }

    public static string ReadContactName(string prompt, bool required)
    {
        while (true)
        {
            Console.Write(prompt);
            string name = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(name))
            {
                if (!required) return "";
                Console.WriteLine("Nome de contato é obrigatório.");
                continue;
            }
            // Valida: apenas letras, espaços, hífen, apóstrofo e ponto, entre 2 e 100 caracteres
            if (Regex.IsMatch(name, @"^[\p{L}\s'\-\.]{2,100}$"))
                return name;
            Console.WriteLine("Nome de contato inválido. Use pelo menos 2 caracteres alfabéticos e evite números.");
        }
    }

    public static string ReadAddress(string prompt, bool required)
    {
        while (true)
        {
            Console.Write(prompt);
            string addr = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(addr))
            {
                if (!required) return "";
                Console.WriteLine("Endereço é obrigatório.");
                continue;
            }
            if (addr.Length < 5)
            {
                Console.WriteLine("Endereço muito curto. Insira pelo menos 5 caracteres.");
                continue;
            }
            if (addr.Length > 200)
            {
                Console.WriteLine("Endereço muito longo. Máximo 200 caracteres.");
                continue;
            }
            // Permite letras, números, espaços, vírgulas, pontos, hífens, barras, # e símbolos comuns de endereço
            if (Regex.IsMatch(addr, @"^[\p{L}0-9\s,\.\-/#º°]{5,200}$"))
                return addr;
            Console.WriteLine("Endereço contém caracteres inválidos.");
        }
    }

    public static List<string> ReadAddresses()
    {
        var list = new List<string>();
        string addr = ReadAddress("Endereço de entrega (obrigatório): ", true);
        list.Add(addr);
        while (true)
        {
            Console.Write("Deseja adicionar outro endereço? (s/N): ");
            string resp = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(resp) || resp.Trim().ToLower() != "s") break;
            string other = ReadAddress("Outro endereço (obrigatório): ", true);
            list.Add(other);
        }
        return list;
    }

    public static bool IsValidCnpj(string cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj)) return false;
        string d = Regex.Replace(cnpj, @"\D", "");
        if (d.Length != 14) return false;
        if (d.All(ch => ch == d[0])) return false;

        int[] m1 = {5,4,3,2,9,8,7,6,5,4,3,2};
        int[] m2 = {6,5,4,3,2,9,8,7,6,5,4,3,2};

        int sum = 0;
        for (int i = 0; i < 12; i++) sum += (d[i] - '0') * m1[i];
        int r = sum % 11;
        int calcD1 = (r < 2) ? 0 : 11 - r;
        if (calcD1 != d[12] - '0') return false;

        sum = 0;
        for (int i = 0; i < 12; i++) sum += (d[i] - '0') * m2[i];
        sum += calcD1 * m2[12];
        r = sum % 11;
        int calcD2 = (r < 2) ? 0 : 11 - r;
        return calcD2 == d[13] - '0';
    }

    public static string FormatCnpj(string raw)
    {
        string d = Regex.Replace(raw ?? "", @"\D", "");
        if (d.Length != 14) return raw ?? "";
        return $"{d.Substring(0,2)}.{d.Substring(2,3)}.{d.Substring(5,3)}/{d.Substring(8,4)}-{d.Substring(12,2)}";
    }

    public static string FormatPhone(string digits)
    {
        if (string.IsNullOrWhiteSpace(digits)) return "";
        if (digits.Length == 10)
            return $"({digits.Substring(0,2)}) {digits.Substring(2,4)}-{digits.Substring(6,4)}";
        if (digits.Length == 11)
            return $"({digits.Substring(0,2)}) {digits.Substring(2,5)}-{digits.Substring(7,4)}";
        return digits;
    }

    public static void PrintSummary(string razao, string nomeFantasia, string email, string phone, string phoneContact, string phoneAlt, string phoneAltContact, List<string> addresses, string cnpjStatus)
    {
        Console.WriteLine();
        Console.WriteLine("=== Resumo das entradas ===");
        Console.WriteLine($"Razão social: {razao}");
        Console.WriteLine($"Nome fantasia: {nomeFantasia}");
        Console.WriteLine($"E-mail: {email}");
        Console.WriteLine($"Telefone principal: {FormatPhone(phone)} ({phoneContact})");
        if (!string.IsNullOrEmpty(phoneAlt))
            Console.WriteLine($"Outro telefone: {FormatPhone(phoneAlt)} ({phoneAltContact})");
        Console.WriteLine("Endereço(s):");
        for (int i = 0; i < addresses.Count; i++)
            Console.WriteLine($"  {i + 1}. {addresses[i]}");
        Console.WriteLine($"CNPJ: {cnpjStatus}");
        Console.WriteLine("===========================");
    }
}

// ===== MODELOS CERVEJARIA =====
public class ItemPedidoCervejaria
{
    public string CodigoProduto { get; set; }
    public int Quantidade { get; set; }

    public ItemPedidoCervejaria(string codigoProduto, int quantidade)
    {
        CodigoProduto = codigoProduto;
        Quantidade = quantidade;
    }
}

public class PedidoCervejaria
{
    public string CnpjRevenda { get; set; }
    public string NomeRevenda { get; set; }
    public string IdPedidoRevenda { get; set; }
    public List<ItemPedidoCervejaria> Itens { get; set; }
    public int TotalUnidades => Itens.Sum(i => i.Quantidade);
    public DateTime DataPedido { get; set; }

    public PedidoCervejaria(string cnpjRevenda, string nomeRevenda, string idPedidoRevenda, List<ItemPedidoCervejaria> itens)
    {
        CnpjRevenda = cnpjRevenda;
        NomeRevenda = nomeRevenda;
        IdPedidoRevenda = idPedidoRevenda;
        Itens = itens;
        DataPedido = DateTime.Now;
    }
}

public class RespostaCervejaria
{
    public bool Sucesso { get; set; }
    public string IdPedidoCervejaria { get; set; }
    public string IdPedidoRevenda { get; set; }
    public string Mensagem { get; set; }
    public DateTime DataProcessamento { get; set; }

    public RespostaCervejaria(bool sucesso, string idPedidoCervejaria, string idPedidoRevenda, string mensagem)
    {
        Sucesso = sucesso;
        IdPedidoCervejaria = idPedidoCervejaria;
        IdPedidoRevenda = idPedidoRevenda;
        Mensagem = mensagem;
        DataProcessamento = DateTime.Now;
    }
}

// ===== SERVIÇO CERVEJARIA (MOCKADO) =====
public class ServicoCervejariaMock
{
    private Random _random = new Random();
    private int _taxaSucesso = 70; // 70% de chance de sucesso

    public RespostaCervejaria EnviarPedido(PedidoCervejaria pedido)
    {
        // Simula latência da API
        System.Threading.Thread.Sleep(_random.Next(500, 2000));

        // Simula falha aleatória
        if (_random.Next(100) > _taxaSucesso)
        {
            throw new Exception("Serviço CERVEJARIA indisponível. Tente novamente mais tarde.");
        }

        // Validar pedido mínimo
        if (pedido.TotalUnidades < 1000)
        {
            return new RespostaCervejaria(false, "", pedido.IdPedidoRevenda,
                $"Pedido mínimo é 1000 unidades. Recebido: {pedido.TotalUnidades}");
        }

        // Simular processamento bem-sucedido
        string idCervejaria = $"CERVEJARIA-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
        return new RespostaCervejaria(true, idCervejaria, pedido.IdPedidoRevenda,
            $"Pedido recebido e processado com sucesso pela CERVEJARIA.");
    }
}

// ===== ESTRATÉGIA DE RESILIÊNCIA =====
public class GerenciadorResiliencia
{
    private int _maxRetries = 3;
    private int _delayMs = 1000;
    private ServicoCervejariaMock _servicoCervejaria;

    public GerenciadorResiliencia()
    {
        _servicoCervejaria = new ServicoCervejariaMock();
    }

    public RespostaCervejaria EnviarComRetry(PedidoCervejaria pedido)
    {
        int tentativa = 0;

        while (tentativa < _maxRetries)
        {
            try
            {
                tentativa++;
                Console.WriteLine($"[Tentativa {tentativa}/{_maxRetries}] Enviando pedido para CERVEJARIA...");

                var resposta = _servicoCervejaria.EnviarPedido(pedido);

                if (resposta.Sucesso)
                {
                    Console.WriteLine($"✓ Pedido enviado com sucesso! ID CERVEJARIA: {resposta.IdPedidoCervejaria}");
                    return resposta;
                }
                else
                {
                    Console.WriteLine($"✗ CERVEJARIA rejeitou: {resposta.Mensagem}");
                    return resposta; // Não faz retry para erro de validação
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Erro na tentativa {tentativa}: {ex.Message}");

                if (tentativa < _maxRetries)
                {
                    int proximoDelay = _delayMs * (int)Math.Pow(2, tentativa - 1); // Backoff exponencial
                    Console.WriteLine($"  Aguardando {proximoDelay}ms antes de tentar novamente...\n");
                    System.Threading.Thread.Sleep(proximoDelay);
                }
            }
        }

        // Fallback: retornar resposta de erro após todas as tentativas falharem
        Console.WriteLine($"\n⚠ Todas as {_maxRetries} tentativas falharam. Pedido será reprocessado depois.");
        return new RespostaCervejaria(false, "", pedido.IdPedidoRevenda,
            "Falha ao contatar CERVEJARIA após múltiplas tentativas. Pedido será enfileirado para reprocessamento.");
    }
}

// ===== MODELOS DE PEDIDO =====
public class Produto
{
    public string Codigo { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    public Produto(string codigo, string nome, decimal preco)
    {
        Codigo = codigo;
        Nome = nome;
        Preco = preco;
    }
}

public class ItemPedido
{
    public string CodigoProduto { get; set; }
    public string NomeProduto { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Total => Quantidade * PrecoUnitario;

    public ItemPedido(string codigoProduto, string nomeProduto, int quantidade, decimal precoUnitario)
    {
        CodigoProduto = codigoProduto;
        NomeProduto = nomeProduto;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }
}

public class Pedido
{
    public string IdPedido { get; set; }
    public string IdCliente { get; set; }
    public string NomeCliente { get; set; }
    public DateTime DataPedido { get; set; }
    public List<ItemPedido> Itens { get; set; }
    public decimal ValorTotal => Itens.Sum(i => i.Total);

    public Pedido(string idCliente, string nomeCliente)
    {
        IdCliente = idCliente;
        NomeCliente = nomeCliente;
        IdPedido = GerarIdPedido();
        DataPedido = DateTime.Now;
        Itens = new List<ItemPedido>();
    }

    private string GerarIdPedido()
    {
        return $"PED-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}

// ===== SERVIÇO DE PEDIDOS =====
public class PedidoService
{
    private List<Pedido> pedidosRegistrados = new List<Pedido>();
    private Dictionary<string, Produto> catalogo = new Dictionary<string, Produto>();
    private GerenciadorResiliencia _gerenciadorResiliencia;
    private string _cnpjRevenda = "";
    private string _nomeRevenda = "";

    public PedidoService()
    {
        InicializarCatalogo();
        _gerenciadorResiliencia = new GerenciadorResiliencia();
    }

    public void DefinirDadosRevenda(string cnpj, string nome)
    {
        _cnpjRevenda = cnpj;
        _nomeRevenda = nome;
    }

    private void InicializarCatalogo()
    {
        // Exemplo de catálogo de produtos
        catalogo.Add("P001", new Produto("P001", "Produto A", 10.50m));
        catalogo.Add("P002", new Produto("P002", "Produto B", 25.00m));
        catalogo.Add("P003", new Produto("P003", "Produto C", 15.75m));
        catalogo.Add("P004", new Produto("P004", "Produto D", 30.00m));
    }

    public Produto? ObterProduto(string codigo)
    {
        return catalogo.ContainsKey(codigo) ? catalogo[codigo] : null;
    }

    public void ExibirCatalogo()
    {
        Console.WriteLine("\n=== CATÁLOGO DE PRODUTOS ===");
        foreach (var prod in catalogo.Values)
        {
            Console.WriteLine($"[{prod.Codigo}] {prod.Nome} - R$ {prod.Preco:F2}");
        }
        Console.WriteLine("=============================\n");
    }

    public Pedido CriarPedido(string idCliente, string nomeCliente, List<(string codigoProduto, int quantidade)> itens)
    {
        if (string.IsNullOrWhiteSpace(idCliente))
            throw new ArgumentException("Identificação do cliente é obrigatória.");

        if (itens == null || itens.Count == 0)
            throw new ArgumentException("Pedido deve conter pelo menos um item.");

        var pedido = new Pedido(idCliente, nomeCliente);

        foreach (var (codigoProduto, quantidade) in itens)
        {
            if (quantidade <= 0)
                throw new ArgumentException($"Quantidade deve ser maior que zero para o produto {codigoProduto}.");

            var produto = ObterProduto(codigoProduto);
            if (produto == null)
                throw new ArgumentException($"Produto {codigoProduto} não encontrado no catálogo.");

            var itemPedido = new ItemPedido(produto.Codigo, produto.Nome, quantidade, produto.Preco);
            pedido.Itens.Add(itemPedido);
        }

        pedidosRegistrados.Add(pedido);

        // Enviar para CERVEJARIA se a quantidade total for >= 1000
        EnviarParaCervejaria(pedido);

        return pedido;
    }

    private void EnviarParaCervejaria(Pedido pedido)
    {
        int totalUnidades = pedido.Itens.Sum(i => i.Quantidade);

        Console.WriteLine($"\n[CERVEJARIA] Total de unidades no pedido: {totalUnidades}");

        if (totalUnidades < 1000)
        {
            Console.WriteLine($"[CERVEJARIA] ⚠ Pedido de {totalUnidades} unidades não atinge o mínimo de 1000. Não será enviado para CERVEJARIA.");
            return;
        }

        // Converter para modelo CERVEJARIA (sem dados do cliente final)
        var itensCervejaria = pedido.Itens.ConvertAll(i => new ItemPedidoCervejaria(i.CodigoProduto, i.Quantidade));
        var pedidoCervejaria = new PedidoCervejaria(_cnpjRevenda, _nomeRevenda, pedido.IdPedido, itensCervejaria);

        Console.WriteLine($"[CERVEJARIA] Enviando pedido para a CERVEJARIA...");
        var resposta = _gerenciadorResiliencia.EnviarComRetry(pedidoCervejaria);

        if (resposta.Sucesso)
        {
            Console.WriteLine($"[CERVEJARIA] ✓ Pedido da revenda confirmado pela CERVEJARIA!");
        }
        else
        {
            Console.WriteLine($"[CERVEJARIA] ⚠ Aviso: {resposta.Mensagem}");
        }
    }

    public void ExibirResumoPedido(Pedido pedido)
    {
        Console.WriteLine("\n===== PEDIDO CONFIRMADO =====");
        Console.WriteLine($"ID do Pedido: {pedido.IdPedido}");
        Console.WriteLine($"Cliente: {pedido.NomeCliente} (ID: {pedido.IdCliente})");
        Console.WriteLine($"Data: {pedido.DataPedido:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine("\n--- Itens ---");
        for (int i = 0; i < pedido.Itens.Count; i++)
        {
            var item = pedido.Itens[i];
            Console.WriteLine($"{i + 1}. [{item.CodigoProduto}] {item.NomeProduto}");
            Console.WriteLine($"   Quantidade: {item.Quantidade} x R$ {item.PrecoUnitario:F2} = R$ {item.Total:F2}");
        }
        Console.WriteLine("\n" + new string('-', 30));
        Console.WriteLine($"VALOR TOTAL: R$ {pedido.ValorTotal:F2}");
        Console.WriteLine("===============================\n");
    }

    public List<Pedido> ListarPedidos()
    {
        return new List<Pedido>(pedidosRegistrados);
    }

    public Pedido? BuscarPedido(string idPedido)
    {
        return pedidosRegistrados.FirstOrDefault(p => p.IdPedido == idPedido);
    }
}

class RegistroService
{
    static void Main()
    {
        Console.Write("Digite a razão social: ");
        string razao = Console.ReadLine() ?? "";
        Console.WriteLine($"Razão social informada: {razao}");

        string nomeFantasia = Registro.ReadNomeFantasia();
        Console.WriteLine($"Nome fantasia informado: {nomeFantasia}");

        string email = Registro.ReadEmail();
        Console.WriteLine($"E-mail informado: {email}");

        string phone = Registro.ReadPhone();
        Console.WriteLine($"Telefone informado: {phone}");

        string phoneContact = Registro.ReadContactName("Nome do contato para o telefone principal: ", true);
        Console.WriteLine($"Contato telefone: {phoneContact}");

        string phoneAlt = Registro.ReadOptionalPhone();
        string phoneAltContact = "";
        if (!string.IsNullOrEmpty(phoneAlt))
        {
            Console.WriteLine($"Outro telefone informado: {phoneAlt}");
            phoneAltContact = Registro.ReadContactName("Nome do contato para o outro telefone: ", true);
            Console.WriteLine($"Contato outro telefone: {phoneAltContact}");
        }

        var addresses = Registro.ReadAddresses();
        Console.WriteLine("Endereço(s) de entrega informados:");
        for (int i = 0; i < addresses.Count; i++)
            Console.WriteLine($"{i + 1}: {addresses[i]}");

        string cnpjInput = Registro.ReadCnpj();
        string digits = Regex.Replace(cnpjInput ?? "", @"\D", "");

        if (!Registro.IsValidCnpj(digits))
            Console.WriteLine("CNPJ inválido.");
        else
            Console.WriteLine($"CNPJ lido: {Registro.FormatCnpj(digits)}");

        string cnpjStatus = Registro.IsValidCnpj(digits) ? Registro.FormatCnpj(digits) : "CNPJ inválido";
        Registro.PrintSummary(razao, nomeFantasia, email, phone, phoneContact, phoneAlt, phoneAltContact, addresses, cnpjStatus);

        // ===== SERVIÇO DE PEDIDOS =====
        Console.WriteLine("\n\n========== SISTEMA DE PEDIDOS ==========\n");

        var pedidoService = new PedidoService();
        // Passar dados da revenda para ser usados ao enviar para CERVEJARIA
        string cnpjFormato = Registro.IsValidCnpj(digits) ? Registro.FormatCnpj(digits) : digits;
        pedidoService.DefinirDadosRevenda(cnpjFormato, nomeFantasia);

        pedidoService.ExibirCatalogo();

        // Exemplo de pedido
        Console.Write("Deseja criar um novo pedido? (s/N): ");
        string respPedido = Console.ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(respPedido) && respPedido.Trim().ToLower() == "s")
        {
            try
            {
                Console.Write("ID do cliente: ");
                string idCliente = Console.ReadLine() ?? "";

                Console.Write("Nome do cliente: ");
                string nomeCliente = Console.ReadLine() ?? "";

                var itensPedido = new List<(string, int)>();
                bool adicionarMais = true;

                while (adicionarMais)
                {
                    Console.Write("Código do produto: ");
                    string codProduto = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(codProduto)) break;

                    Console.Write("Quantidade: ");
                    if (int.TryParse(Console.ReadLine() ?? "0", out int qtd) && qtd > 0)
                    {
                        itensPedido.Add((codProduto, qtd));
                        Console.WriteLine("Item adicionado.");
                    }
                    else
                    {
                        Console.WriteLine("Quantidade inválida.");
                    }

                    Console.Write("Adicionar outro item? (s/N): ");
                    string resp = Console.ReadLine() ?? "";
                    adicionarMais = !string.IsNullOrWhiteSpace(resp) && resp.Trim().ToLower() == "s";
                }

                if (itensPedido.Count > 0)
                {
                    var pedido = pedidoService.CriarPedido(idCliente, nomeCliente, itensPedido);
                    pedidoService.ExibirResumoPedido(pedido);
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro ao criar pedido: {ex.Message}");
            }
        }

        Console.WriteLine("\nPrograma finalizado.");
    }
}
