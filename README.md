O sistema da cantina foi aprimorado com base em algumas Heurísticas de Nielsen, com o objetivo de tornar a interação mais simples, clara e segura para o usuário.

Inicialmente, foi aplicada a heurística de visibilidade do status do sistema, pois o programa informa constantemente em qual etapa o usuário está e apresenta mensagens claras sobre suas ações, como erros de entrada ou confirmação do pedido.

Além disso, foi implementado o controle e liberdade do usuário, permitindo que ele possa cancelar a operação a qualquer momento ou retornar etapas para corrigir informações, evitando decisões irreversíveis.

Também foi utilizada a prevenção de erros, uma vez que o sistema valida os dados inseridos, impedindo entradas inválidas, como letras no lugar de números ou valores fora do esperado.

Outra heurística aplicada foi o reconhecimento em vez de memorização, já que o sistema apresenta a lista de produtos disponíveis diretamente na tela, facilitando a escolha sem exigir que o usuário memorize códigos.

Dessa forma, o sistema se torna mais intuitivo, reduz a ocorrência de erros e proporciona uma experiência mais eficiente e agradável ao usuário.

CODIGO:
    int codigo = 0;
    int quantidade = 0;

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
}
