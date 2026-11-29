
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

class Program
{
    private static Random IDaleatorio = new Random();

    static List<Produto> produtos = new List<Produto>();
    static Stack<Venda> vendasRealizadas = new Stack<Venda>();

    struct Produto
    {
        public int ID;
        public string nome;
        public double preco;
        public int quantidadeEmEstoque;
        public string unidadeMedida;
    }

    struct Venda
    {
        public int ID;
        public string nome;
        public int quantidadeVendida;
        public double precoUnitario;
        public double valorVenda;
        public DateTime dataHoraVenda;
    }

    static void CadastrarProdutos()
    {
        Console.WriteLine("Digite o nome do produto: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite o valor do produto: ");

        double preco;

        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out preco))
                break;

            Console.WriteLine("Preço inválido! Digite um número:");
        }

        Console.WriteLine("Digite a quantidade do produto: ");

        int quantidade;

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out quantidade))
                break;

            Console.WriteLine("Quantidade inválida! Digite um número inteiro:");
        }

        Console.WriteLine("Digite a unidade do produto: ");
        string unidadeMedida = Console.ReadLine();

        produtos.Add(new Produto
        {
            ID = IDaleatorio.Next(1, 9999),
            nome = nome,
            preco = preco,
            quantidadeEmEstoque = quantidade,
            unidadeMedida = unidadeMedida
        });
    }

    static void RealizarVenda()
    {
        Console.Clear();

        Console.WriteLine("Digite o nome do produto: ");
        string nome = Console.ReadLine();

        for (int i = 0; i < produtos.Count; i++)
        {
            if (produtos[i].nome == nome)
            {
                Console.WriteLine("Digite a quantidade: ");

                int quantidade;

                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out quantidade))
                        break;

                    Console.WriteLine("Quantidade inválida! Digite um número inteiro:");
                }

                if (produtos[i].quantidadeEmEstoque < quantidade)
                {
                    Console.WriteLine("Quantidade indisponível. ");
                }
                else
                {
                    Produto produtoAtual = produtos[i];

                    produtoAtual.quantidadeEmEstoque -= quantidade;

                    produtos[i] = produtoAtual;

                    Venda venda = new Venda
                    {
                        ID = produtos[i].ID,
                        nome = produtos[i].nome,
                        quantidadeVendida = quantidade,
                        precoUnitario = produtos[i].preco,
                        valorVenda = (quantidade * produtos[i].preco),
                        dataHoraVenda = DateTime.Now
                    };

                    vendasRealizadas.Push(venda);

                    Console.WriteLine("Venda realizada com sucesso!");

                    Console.WriteLine(
                        "Nome: " + venda.nome + "\n" +
                        "Quantidade vendida: " + venda.quantidadeVendida + "\n" +
                        "Valor da Venda: " + venda.valorVenda + "\n"
                    );

                    break;
                }
            }
        }
    }

    static void ConsultarProdutos()
    {
        Console.Clear();

        foreach (Produto listagemProdutos in produtos)
        {
            Console.WriteLine($"ID: {listagemProdutos.ID}");
            Console.WriteLine($"Nome: {listagemProdutos.nome}");
            Console.WriteLine($"Preço: {listagemProdutos.preco}");
            Console.WriteLine($"Quantidade em Estoque: {listagemProdutos.quantidadeEmEstoque}");
            Console.WriteLine($"Unidade de Medida: {listagemProdutos.unidadeMedida}");
        }

        Console.WriteLine("O que deseja fazer: ");

        {
            string nome;

            while (true)
            {
                Console.WriteLine("===MENU===");
                Console.WriteLine("1 - Editar Produto");
                Console.WriteLine("2 - Excluir Produto");
                Console.WriteLine("3 - Sair");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida! Digite um número.");
                    Console.ReadLine();
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Informe o nome do produto: ");
                        nome = Console.ReadLine();

                        for (int i = 0; i < produtos.Count; i++)
                        {
                            if (produtos[i].nome == nome)
                            {
                                Console.WriteLine(
                                    "O que deseja alterar: \n" +
                                    "1 - Nome \n" +
                                    "2 - Preço \n" +
                                    "3 - Quantidade \n" +
                                    "4 - Unidade de Medida \n" +
                                    "5 - Sair \n"
                                );

                                string resposta = Console.ReadLine();

                                Produto produtoAtual = produtos[i];

                                switch (resposta)
                                {
                                    case "1":
                                        Console.WriteLine("Informe o novo nome: ");
                                        string novoNome = Console.ReadLine();

                                        produtoAtual.nome = novoNome;
                                        produtos[i] = produtoAtual;
                                        break;

                                    case "2":
                                        Console.WriteLine("Informe o novo preço: ");

                                        double novoPreco;

                                        while (true)
                                        {
                                            if (double.TryParse(Console.ReadLine(), out novoPreco))
                                                break;

                                            Console.WriteLine("Preço inválido! Digite um número:");
                                        }

                                        produtoAtual.preco = novoPreco;
                                        produtos[i] = produtoAtual;
                                        break;

                                    case "3":
                                        Console.WriteLine("Informe a nova quantidade: ");

                                        int quantidade;

                                        while (true)
                                        {
                                            if (int.TryParse(Console.ReadLine(), out quantidade))
                                                break;

                                            Console.WriteLine("Quantidade inválida! Digite um número inteiro:");
                                        }

                                        produtoAtual.quantidadeEmEstoque = quantidade;
                                        produtos[i] = produtoAtual;
                                        break;

                                    case "4":
                                        Console.WriteLine("Informe a nova unidade de medida: ");
                                        string unidadeMedida = Console.ReadLine();

                                        produtoAtual.unidadeMedida = unidadeMedida;
                                        produtos[i] = produtoAtual;
                                        break;

                                    case "5":
                                        Console.WriteLine("Saindo...");
                                        break;

                                    default:
                                        Console.WriteLine("Número inválido");
                                        break;
                                }
                            }
                        }

                        break;

                    case 2:
                        Console.WriteLine("Informe o nome do produto: ");
                        nome = Console.ReadLine();

                        for (int i = 0; i < produtos.Count; i++)
                        {
                            if (produtos[i].nome == nome)
                            {
                                Console.WriteLine("Deseja excluir o produto:  " + produtos[i].nome);

                                char resposta = char.ToUpper(char.Parse(Console.ReadLine()));

                                if (resposta == 'S')
                                {
                                    produtos.RemoveAt(i);
                                    Console.WriteLine("Produto removido com Sucesso!");
                                }
                                else if (resposta == 'N')
                                {
                                    Console.WriteLine("Retornando...");
                                    return;
                                }
                                else
                                {
                                    Console.WriteLine("Opcao invalida");
                                }

                                break;
                            }
                        }

                        break;

                    case 3:
                        Console.WriteLine("Saindo...");
                        return;

                    default:
                        Console.WriteLine("Opcao invalida");
                        break;
                }
            }
        }
    }

    static void ImprimirEstoque()
    {
        Console.Clear();

        foreach (Produto estoque in produtos)
        {
            Console.WriteLine("ID: " + estoque.ID);
            Console.WriteLine("Nome: " + estoque.nome);
            Console.WriteLine("Preço: " + estoque.preco);
            Console.WriteLine("Unidade de Medida: " + estoque.unidadeMedida);
            Console.WriteLine("Quantidade em Estoque: " + estoque.quantidadeEmEstoque);
        }

        Console.WriteLine("\nPressione ENTER para voltar ao menu.");
        Console.ReadLine();
    }

    static void ImprimirVendas()
    {
        Console.Clear();

        foreach (Venda imprimeVendas in vendasRealizadas)
        {
            Console.WriteLine("ID: " + imprimeVendas.ID);
            Console.WriteLine("Nome: " + imprimeVendas.nome);
            Console.WriteLine("Valor da Venda: " + imprimeVendas.valorVenda);
            Console.WriteLine("Hora da venda: " + imprimeVendas.dataHoraVenda);
            Console.WriteLine("============================");
            Console.WriteLine();
        }

        Console.WriteLine("\nPressione ENTER para voltar ao menu.");
        Console.ReadLine();
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("===MENU===");
            Console.WriteLine("1 - Cadastrar Produto: ");
            Console.WriteLine("2 - Realizar Venda: ");
            Console.WriteLine("3 - Consultar/Excluir Produto: ");
            Console.WriteLine("4 - Imprimir Estoque:");
            Console.WriteLine("5 - Imprimir relatório de vendas: ");
            Console.WriteLine("0 - Sair");

            if (!int.TryParse(Console.ReadLine(), out int opcao))
            {
                Console.WriteLine("Opção inválida! Digite um número.");
                Console.ReadLine();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CadastrarProdutos();
                    break;

                case 2:
                    RealizarVenda();
                    break;

                case 3:
                    ConsultarProdutos();
                    break;

                case 4:
                    ImprimirEstoque();
                    break;

                case 5:
                    ImprimirVendas();
                    break;

                default:
                    Console.WriteLine("Digite outra opção.");
                    break;
            }
        }
    }
}
