// using -> importa o namespace onde a classe Estacionamento está guardada
using DesafioFundamentos.Models;

// OutputEncoding UTF8 -> libera acentos e o símbolo R$ corretamente no terminal
Console.OutputEncoding = System.Text.Encoding.UTF8;

decimal precoInicial = 0;
decimal precoPorHora = 0;

Console.WriteLine("Seja bem vindo ao sistema de estacionamento!\n" +
                  "Digite o preço inicial:");

// !decimal.TryParse -> Pergunta: NÃO conseguiu converter para decimal? (devolve true ou false)
// out precoInicial -> se conseguiu, já joga o número direto na variável precoInicial
// || precoInicial < 0 -> OU o número é negativo? (enquanto qualquer um for true, repete)
while (!decimal.TryParse(Console.ReadLine(), out precoInicial) || precoInicial < 0)
{
    Console.WriteLine("Valor inválido. Digite um preço inicial válido (ex.: 5,00):");
}

Console.WriteLine("Agora digite o preço por hora:");

while (!decimal.TryParse(Console.ReadLine(), out precoPorHora) || precoPorHora < 0)
{
    Console.WriteLine("Valor inválido. Digite um preço por hora válido (ex.: 2,00):");
}

// new Estacionamento(...) -> cria o objeto 'es' e entrega os 2 valores ao construtor (recepcionista)
Estacionamento es = new Estacionamento(precoInicial, precoPorHora);

string? opcao = string.Empty;
bool exibirMenu = true;

// while (exibirMenu) -> Pergunta: exibirMenu ainda é true? Enquanto sim, repete o menu
while (exibirMenu)
{
    // Console.Clear() -> limpa a tela antes de desenhar o menu de novo
    Console.Clear();
    Console.WriteLine("Digite a sua opção:");
    Console.WriteLine("1. Cadastrar veículo");
    Console.WriteLine("2. Remover veículo");
    Console.WriteLine("3. Listar veículos");
    Console.WriteLine("4. Encerrar");

    opcao = Console.ReadLine();

    // switch (opcao) -> compara o texto digitado e pula para o 'case' igual
    switch (opcao)
    {
        case "1":
            // es.AdicionarVeiculo() -> chama o método public lá da classe Estacionamento
            es.AdicionarVeiculo();
            // break -> termina este case e sai do switch
            break;

        case "2":
            es.RemoverVeiculo();
            break;

        case "3":
            es.ListarVeiculos();
            break;

        case "4":
            // exibirMenu = false -> faz o while parar na próxima volta
            exibirMenu = false;
            break;

        // default -> roda se digitar qualquer coisa fora de 1, 2, 3 ou 4
        default:
            Console.WriteLine("Opção inválida");
            break;
    }

    // if (exibirMenu) -> só pausa se o usuário NÃO escolheu encerrar (opção 4)
    if (exibirMenu)
    {
        Console.WriteLine("Pressione Enter para continuar");
        // Console.ReadLine() -> segura a tela até apertar Enter (senão o Clear apaga tudo na hora)
        Console.ReadLine();
    }
}

Console.WriteLine("O programa se encerrou");