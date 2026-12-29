# Sistema de Estacionamento em C#

Solução desenvolvida para o desafio **Construindo um Sistema para um Estacionamento com C#** (trilha de fundamentos .NET), implementada como aplicação de console.

O sistema permite cadastrar veículos pela placa, listar os veículos estacionados e realizar a remoção com cálculo automático do valor a pagar com base no preço inicial e no tempo de permanência.

## Sobre os comentários no código

Os comentários presentes em `Models/Estacionamento.cs` e `Program.cs` foram mantidos propositalmente como **material de estudo**. Eles registram, em linguagem direta, o raciocínio por trás de cada parte do código — por exemplo, o papel do construtor como "recepcionista", a diferença entre atributos `private` e variáveis locais, o uso do `this.`, e a leitura de métodos de validação (`IsNullOrWhiteSpace`, `Contains`, `TryParse`) como perguntas de `true` ou `false`.

O objetivo é facilitar a revisão, consolidar a base em C# e acompanhar a evolução do código ao longo do aprendizado e aperfeiçoamento contínuo.

## Funcionalidades

- **Cadastrar veículo:** lê a placa, barra entradas nulas, vazias ou só com espaços, padroniza com `Trim().ToUpper()` e impede o cadastro de placas duplicadas.
- **Remover veículo:** verifica se a placa está na lista, solicita e valida a quantidade de horas (inteiro maior ou igual a zero), calcula o total (`precoInicial + precoPorHora * horas`), remove o veículo e exibe o valor formatado em moeda.
- **Listar veículos:** exibe todas as placas estacionadas ou a mensagem `"Não há veículos estacionados"`.
- **Menu interativo:** opções de `1` a `4` em loop com `while` e `switch`, além de validação dos preços iniciais no `Program.cs` para evitar que o programa quebre com texto inválido ou valores negativos.

## Estrutura do projeto

```text
DesafioFundamentos/
├── Models/
│   └── Estacionamento.cs
├── DesafioFundamentos.csproj
├── Program.cs
└── README.md
```

## Como executar

Pré-requisito: ter o SDK do .NET instalado.

Dentro da pasta `DesafioFundamentos`, execute:

```powershell
dotnet run
```

> Em ambientes configurados em `pt-BR`, informe os preços com vírgula (ex.: `5,00` e `2,50`).

## Conceitos praticados

- **Orientação a Objetos:** classe, atributos `private` (encapsulamento), construtor e uso de `this.`.
- **Coleções e repetição:** `List<string>` (`Add`, `Contains`, `Remove`, `Count`), `foreach` e `while`.
- **Validação e fluxo:** `if`/`else`, `switch`, `return;` antecipado, `string.IsNullOrWhiteSpace` e `TryParse` com `out`.
- **Organização:** separação entre `Models` e `Program.cs` usando `namespace` e `using`.