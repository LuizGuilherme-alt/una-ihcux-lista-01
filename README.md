O sistema da cantina foi aprimorado com base em algumas Heurísticas de Nielsen, com o objetivo de tornar a interação mais simples, clara e segura para o usuário.

Inicialmente, foi aplicada a heurística de visibilidade do status do sistema, pois o programa informa constantemente em qual etapa o usuário está e apresenta mensagens claras sobre suas ações, como erros de entrada ou confirmação do pedido.

Além disso, foi implementado o controle e liberdade do usuário, permitindo que ele possa cancelar a operação a qualquer momento ou retornar etapas para corrigir informações, evitando decisões irreversíveis.

Também foi utilizada a prevenção de erros, uma vez que o sistema valida os dados inseridos, impedindo entradas inválidas, como letras no lugar de números ou valores fora do esperado.

Outra heurística aplicada foi o reconhecimento em vez de memorização, já que o sistema apresenta a lista de produtos disponíveis diretamente na tela, facilitando a escolha sem exigir que o usuário memorize códigos.

Dessa forma, o sistema se torna mais intuitivo, reduz a ocorrência de erros e proporciona uma experiência mais eficiente e agradável ao usuário.

CODIGO:
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> produtos = new Dictionary<int, string>()
        {
            {1, "Coxinha"},
            {2, "Pastel"},
            {3, "Suco"},
            {4, "Refrigerante"}
        };

        // restante do código aqui...
    }
}
