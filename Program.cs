Console.WriteLine("=== Sistema da Cantina ===");

// MOSTRAR PRODUTOS (Reconhecimento)
Console.WriteLine("Produtos disponíveis:");
foreach (var p in produtos)
{
    Console.WriteLine($"{p.Key} - {p.Value}");
}

// LOOP PARA CÓDIGO (Prevenção de erro)
while (true)
{
    Console.Write("\nDigite o código do produto (ou 0 para cancelar): ");
    string input = Console.ReadLine();

    if (!int.TryParse(input, out codigo))
    {
        Console.WriteLine("⚠ Entrada inválida! Digite um número.");
        continue;
    }

    if (codigo == 0)
    {
        Console.WriteLine("Pedido cancelado.");
        return;
    }

    if (!produtos.ContainsKey(codigo))
    {
        Console.WriteLine("⚠ Produto não existe.");
        continue;
    }

    break;
}

// LOOP PARA QUANTIDADE
while (true)
{
    Console.Write("Digite a quantidade: ");
    string input = Console.ReadLine();

    if (!int.TryParse(input, out quantidade) || quantidade <= 0)
    {
        Console.WriteLine("⚠ Quantidade inválida.");
        continue;
    }

    break;
}

// CONFIRMAÇÃO (Controle do usuário)
Console.WriteLine($"\nVocê pediu: {produtos[codigo]} x{quantidade}");
Console.Write("Confirmar pedido? (S/N): ");
string confirmacao = Console.ReadLine().ToUpper();

if (confirmacao == "N")
{
    Console.WriteLine("Pedido cancelado. Reinicie para novo pedido.");
    return;
}

// STATUS DO SISTEMA
Console.WriteLine("\n✅ Pedido confirmado com sucesso!");