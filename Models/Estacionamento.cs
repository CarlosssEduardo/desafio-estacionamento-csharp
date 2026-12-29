namespace DesafioFundamentos.Models;

public class Estacionamento
{
    // "private" = área restrita: só a própria classe Estacionamento pode mexer nestes atributos.
    // "decimal" = tipo ideal para dinheiro (nasce com 0 até o construtor preencher o valor real).
    private decimal precoInicial = 0;
    private decimal precoPorHora = 0;

    // List<string> = tipo da gaveta (uma lista que só aceita textos, ou seja, as placas).
    // new = cria o objeto de verdade na memória (sem "new", a variável fica null e quebra ao usar .Add).
    // List<string>() = chama o construtor da própria classe List. Parênteses vazios porque ela nasce com 0 carros.
    private List<string> veiculos = new List<string>();

    // CONSTRUTOR = "recepcionista" da classe (tem o mesmo nome da classe e não tem retorno como void/int).
    // Roda automaticamente quando o Program.cs faz: new Estacionamento(valorInicial, valorPorHora).
    // Os parâmetros dentro dos ( ) são caixas temporárias: chegam de fora e somem quando a chave } fecha.
    public Estacionamento(decimal precoInicial, decimal precoPorHora)
    {
        // O "=" sempre copia da DIREITA para a ESQUERDA (destino <-- origem).
        // "this." aponta para o ATRIBUTO oficial (gaveta fixa da classe).
        // Sem "this.", é o PARÂMETRO temporário que acabou de chegar nos parênteses.
        this.precoInicial = precoInicial;
        this.precoPorHora = precoPorHora;

        // Repare que "veiculos" não entra nos parênteses porque todo estacionamento nasce vazio.
    }

    public void AdicionarVeiculo()
    {
        Console.Write("Digite a placa do veiculo para estacionar: ");
        string? placa = Console.ReadLine(); // O "?" avisa que ReadLine() pode vir nulo (ex.: entrada encerrada).

        
         // IsNullOrWhiteSpace -> Pergunta: está nulo, vazio ou só com espaços? (devolve true ou false)
        // "return;" encerra o método na hora (sai antes de chegar no veiculos.Add).
        if(string.IsNullOrWhiteSpace (placa))
        {
            Console.WriteLine("Placa inválida. Nenhum veiculo foi adicionado.");
            return;
        }

         // Trim() remove espaços nas pontas; ToUpper() padroniza tudo em MAIÚSCULAS.
        // Assim " abc-1234 " e "ABC-1234" viram exatamente a mesma placa.
        string placaFormatada = placa.Trim().ToUpper();

        if(veiculos.Contains(placaFormatada))
        {
            Console.WriteLine($"O veiculo {placaFormatada} já esta estacionado.");
            return;
        }

        // Add() coloca a placa no final da lista veiculos.
        veiculos.Add(placaFormatada);
        Console.WriteLine($"Veiculo {placaFormatada} cadastrado com sucesso!");
    }


    public void RemoverVeiculo()
    {
        Console.WriteLine("Digite a placa do veiculo para remover: ");
        string? placa = Console.ReadLine();

        if(String.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("Placa Inválida.");
            return;
        }

        string placaFormatada = placa.Trim().ToUpper();

        if(veiculos.Contains(placaFormatada))
        {
            Console.WriteLine("Digite a quantidade de horas que o veiculo permaneceu estacionado--> ");
            int horas = 0;

             // O "!" significa NÃO. Leia assim:
            // "Enquanto NÃO conseguir converter para int OU horas for negativo, peça de novo."

            while(!int.TryParse(Console.ReadLine(), out horas) || horas < 0)
            {
                Console.WriteLine("Quantidade inválida. Digite um número inteiro maior ou igual a zero:");
            }

            decimal valorTotal = precoInicial + precoPorHora * horas;
            
            // Remove() procura e apaga a placa da lista.
            veiculos.Remove(placaFormatada);
            // ":C" formata o decimal como moeda do sistema (no Windows pt-BR sai em R$).
            Console.WriteLine($"O veículo {placaFormatada} foi removido e o preço total foi de: {valorTotal:C}");
        }
    }


    public void ListarVeiculos()
    {
    // Count diz quantos itens existem dentro da lista agora.
    if (veiculos.Count > 0)
    {
        Console.WriteLine("Os veículos estacionados são:");

        // foreach = "para cada item dentro da lista".
        // A cada volta do loop, a variável "veiculo" recebe a próxima placa guardada.
        foreach (string veiculo in veiculos)
        {
            Console.WriteLine(veiculo);
        }
    }
    else
    {
        Console.WriteLine("Não há veículos estacionados");
    }
    }
}