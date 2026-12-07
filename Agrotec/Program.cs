using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

class Program
{
    // =====================================================================
    // 🟨 CAMADA DE DADOS
    // Structs (modelos) e listas que guardam os dados na memória.
    // =====================================================================
    private static Random IDaleatorio = new Random();

    static List<Sementes> sementes = new List<Sementes>();
    static List<Implementos> implementos = new List<Implementos>();
    static Stack<Venda> vendasRealizadas = new Stack<Venda>();
    
    

    struct Sementes
    {
        public int ID;
        public string nome;
        public double preco;
        public int quantidadeEmEstoque;
        public string unidadeMedida;
    }

    struct Implementos
    {
        public int ID;
        public string nome;
        public double preco;
        public int quantidadeEmEstoque;
    }

    struct Venda
    {
        public int ID;
        public string nome;
        public int quantidadeVendida;
        public double precoUnitario;
        public double valorVenda;
        public DateTime dataHoraVenda;
        public string categoria;   // "Semente" ou "Implemento"
    }

    // =====================================================================
    // 🟩 CAMADA DE PERSISTÊNCIA
    // Salvar e carregar os dados em arquivos .txt (separados por ;).
    // =====================================================================
    static void SalvarSementes()
    {
        List<string> linhas = new List<string>();

        foreach (Sementes semente in sementes)
        {
            string linha = semente.ID + ";" + semente.nome + ";" + semente.preco + ";" + semente.quantidadeEmEstoque + ";" + semente.unidadeMedida;

            linhas.Add(linha);
        }

        File.WriteAllLines("sementes.txt", linhas);
    }
    
    static void SalvarImplementos()
    {
        List<string> linhas = new List<string>();

        foreach (Implementos implemento in implementos)
        {
            string linha = implemento.ID + ";" + implemento.nome + ";" + implemento.preco + ";" + implemento.quantidadeEmEstoque;

            linhas.Add(linha);
        }

        File.WriteAllLines("implementos.txt", linhas);
    }
    
    static void SalvarVendasRealizadas()
    {
        List<string> linhas = new List<string>();

        foreach (Venda venda in vendasRealizadas)
        {
            string linha = venda.ID + ";" + venda.nome + ";" + venda.quantidadeVendida +  ";" + venda.precoUnitario + ";" + venda.valorVenda + ";" + venda.dataHoraVenda + ";" + venda.categoria;

            linhas.Add(linha);
        }

        File.WriteAllLines("vendasRealizadas.txt", linhas);
    }

    static void CarregarSementes()
    {
        if (!File.Exists(@"sementes.txt"))
        {
            return;
        }
        
        string[] linhas = File.ReadAllLines(@"sementes.txt");
        
        foreach (string linha in linhas)
        {
            linha.Split(';');
            string [] pedacos =  linha.Split(';');
            
            Sementes semente = new Sementes();
            
            semente.ID = int.Parse(pedacos[0]);
            semente.nome = pedacos[1];
            semente.preco = double.Parse(pedacos[2]);
            semente.quantidadeEmEstoque = int.Parse(pedacos[3]);
            semente.unidadeMedida = pedacos[4];
            
            sementes.Add(semente);
        }

        
    }

    static void CarregarImplementos()
    {
        if (!File.Exists(@"implementos.txt"))
        {
            return;
        }
        
        string[] linhas = File.ReadAllLines(@"implementos.txt");
        
        foreach (string linha in linhas)
        {
            linha.Split(';');
            string[] pedacos = linha.Split(';');
            
            Implementos implemento = new Implementos();
            
            implemento.ID = int.Parse(pedacos[0]);
            implemento.nome = pedacos[1];
            implemento.preco = double.Parse(pedacos[2]);
            implemento.quantidadeEmEstoque = int.Parse(pedacos[3]);
            
            implementos.Add(implemento);
        }
    }

    static void CarregarVendasRealizadas()
    {
        if (!File.Exists(@"vendasRealizadas.txt"))
        {
            return;
        }
        string[] linhas = File.ReadAllLines(@"vendasRealizadas.txt");

        foreach (string linha in linhas)
        {
            linha.Split();
            string [] pedacos = linha.Split(';');
            
            Venda venda = new Venda();
            venda.ID = int.Parse(pedacos[0]);
            venda.nome = pedacos[1];
            venda.quantidadeVendida = int.Parse(pedacos[2]);
            venda.precoUnitario = double.Parse(pedacos[3]);
            venda.valorVenda = double.Parse(pedacos[4]);
            venda.dataHoraVenda = DateTime.Now;

            // vendas salvas antes deste campo existir têm só 6 pedaços
            if (pedacos.Length > 6)
            {
                venda.categoria = pedacos[6];
            }
            else
            {
                venda.categoria = "Sem categoria";
            }
            
            vendasRealizadas.Push(venda);
        }
    }
    
    
    // =====================================================================
    // 🟪 CAMADA DE LÓGICA DE NEGÓCIO
    // Regras do sistema, SEM Console: só recebem dados e devolvem resultado.
    // =====================================================================

    // Procura uma semente pelo nome. Devolve a posição na lista, ou -1 se não achar.
    static int BuscarSemente(string nome)
    {
        for (int i = 0; i < sementes.Count; i++)
        {
            if (sementes[i].nome == nome)
            {
                return i;
            }
        }

        return -1;
    }

    // Procura um implemento pelo nome. Devolve a posição na lista, ou -1 se não achar.
    static int BuscarImplemento(string nome)
    {
        for (int i = 0; i < implementos.Count; i++)
        {
            if (implementos[i].nome == nome)
            {
                return i;
            }
        }

        return -1;
    }

    // true se tem estoque suficiente para vender essa quantidade
    static bool SementeTemEstoque(int posicao, int quantidade)
    {
        return sementes[posicao].quantidadeEmEstoque >= quantidade;
    }

    static bool ImplementoTemEstoque(int posicao, int quantidade)
    {
        return implementos[posicao].quantidadeEmEstoque >= quantidade;
    }

    // Desconta o estoque, registra a venda, salva e devolve a venda criada
    static Venda VenderSemente(int posicao, int quantidade)
    {
        Sementes sementeAtual = sementes[posicao];

        sementeAtual.quantidadeEmEstoque -= quantidade;

        sementes[posicao] = sementeAtual;

        Venda venda = new Venda
        {
            ID = sementes[posicao].ID,
            nome = sementes[posicao].nome,
            quantidadeVendida = quantidade,
            precoUnitario = sementes[posicao].preco,
            valorVenda = (quantidade * sementes[posicao].preco),
            dataHoraVenda = DateTime.Now,
            categoria = "Semente"
        };

        vendasRealizadas.Push(venda);
        SalvarSementes();
        SalvarVendasRealizadas();

        return venda;
    }

    static Venda VenderImplemento(int posicao, int quantidade)
    {
        Implementos implementoAtual = implementos[posicao];

        implementoAtual.quantidadeEmEstoque -= quantidade;

        implementos[posicao] = implementoAtual;

        Venda venda = new Venda
        {
            ID = implementos[posicao].ID,
            nome = implementos[posicao].nome,
            quantidadeVendida = quantidade,
            precoUnitario = implementos[posicao].preco,
            valorVenda = (quantidade * implementos[posicao].preco),
            dataHoraVenda = DateTime.Now,
            categoria = "Implemento"
        };

        vendasRealizadas.Push(venda);
        SalvarImplementos();
        SalvarVendasRealizadas();

        return venda;
    }

    // Soma o valor de todas as vendas de uma categoria ("Semente" ou "Implemento")
    static double TotalVendasPorCategoria(string categoria)
    {
        double total = 0;

        foreach (Venda venda in vendasRealizadas)
        {
            if (venda.categoria == categoria)
            {
                total += venda.valorVenda;
            }
        }

        return total;
    }

    // Soma o valor de todas as vendas
    static double TotalGeralVendas()
    {
        double total = 0;

        foreach (Venda venda in vendasRealizadas)
        {
            total += venda.valorVenda;
        }

        return total;
    }

    // =====================================================================
    // 🟦 CAMADA DE INTERFACE (CONSOLE)
    // Menus, perguntas ao usuário e mensagens na tela.
    // =====================================================================
    static void CadastrarProdutos()
    {
        Console.WriteLine("Qual o tipo do produto: ");
        Console.WriteLine("1 - Semente");
        Console.WriteLine("2 - Implemento");

        int tipo;

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out tipo))
                break;

            Console.WriteLine("Tipo inválido! Digite um número:");
        }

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

        if (tipo == 1)
        {
            Console.WriteLine("Digite a unidade do produto: ");
            string unidadeMedida = Console.ReadLine();

            sementes.Add(new Sementes
            {
                ID = IDaleatorio.Next(1, 9999),
                nome = nome,
                preco = preco,
                quantidadeEmEstoque = quantidade,
                unidadeMedida = unidadeMedida
            });
        }
        else
        {
            implementos.Add(new Implementos
            {
                ID = IDaleatorio.Next(1, 9999),
                nome = nome,
                preco = preco,
                quantidadeEmEstoque = quantidade
            });
        }
        
        SalvarSementes();
        SalvarImplementos();
    }

    static void RealizarVenda()
    {
        Console.Clear();

        Console.WriteLine("Digite o nome do produto: ");
        string nome = Console.ReadLine();

        int posicaoSemente = BuscarSemente(nome);

        if (posicaoSemente != -1)
        {
            Console.WriteLine("Digite a quantidade: ");

            int quantidade;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out quantidade))
                    break;

                Console.WriteLine("Quantidade inválida! Digite um número inteiro:");
            }

            if (!SementeTemEstoque(posicaoSemente, quantidade))
            {
                Console.WriteLine("Quantidade indisponível. ");
            }
            else
            {
                Venda venda = VenderSemente(posicaoSemente, quantidade);

                Console.WriteLine("Venda realizada com sucesso!");

                Console.WriteLine(
                    "Nome: " + venda.nome + "\n" +
                    "Quantidade vendida: " + venda.quantidadeVendida + "\n" +
                    "Valor da Venda: " + venda.valorVenda + "\n"
                );
            }
        }

        int posicaoImplemento = BuscarImplemento(nome);

        if (posicaoImplemento != -1)
        {
            Console.WriteLine("Digite a quantidade: ");

            int quantidade;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out quantidade))
                    break;

                Console.WriteLine("Quantidade inválida! Digite um número inteiro:");
            }

            if (!ImplementoTemEstoque(posicaoImplemento, quantidade))
            {
                Console.WriteLine("Quantidade indisponível. ");
            }
            else
            {
                Venda venda = VenderImplemento(posicaoImplemento, quantidade);

                Console.WriteLine("Venda realizada com sucesso!");

                Console.WriteLine(
                    "Nome: " + venda.nome + "\n" +
                    "Quantidade vendida: " + venda.quantidadeVendida + "\n" +
                    "Valor da Venda: " + venda.valorVenda + "\n"
                );
            }
        }
    }

    static void ConsultarProdutos()
    {
        Console.Clear();

        foreach (Sementes listagemSementes in sementes)
        {
            Console.WriteLine($"ID: {listagemSementes.ID}");
            Console.WriteLine($"Nome: {listagemSementes.nome}");
            Console.WriteLine($"Preço: {listagemSementes.preco}");
            Console.WriteLine($"Quantidade em Estoque: {listagemSementes.quantidadeEmEstoque}");
            Console.WriteLine($"Unidade de Medida: {listagemSementes.unidadeMedida}\n");
        }

        foreach (Implementos listagemImplementos in implementos)
        {
            Console.WriteLine($"ID: {listagemImplementos.ID}");
            Console.WriteLine($"Nome: {listagemImplementos.nome}");
            Console.WriteLine($"Preço: {listagemImplementos.preco}");
            Console.WriteLine($"Quantidade em Estoque: {listagemImplementos.quantidadeEmEstoque}\n");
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

                        {
                            int i = BuscarSemente(nome);

                            if (i != -1)
                            {
                                Console.WriteLine($"ID: {sementes[i].ID}");
                                Console.WriteLine($"Nome: {sementes[i].nome}");
                                Console.WriteLine($"Preço: {sementes[i].preco}");
                                Console.WriteLine($"Quantidade em Estoque: {sementes[i].quantidadeEmEstoque}");
                                Console.WriteLine($"Unidade de medida: {sementes[i].unidadeMedida}\n");
                                
                                Console.WriteLine(
                                    "O que deseja alterar: \n" +
                                    "1 - Nome \n" +
                                    "2 - Preço \n" +
                                    "3 - Quantidade \n" +
                                    "4 - Unidade de Medida \n" +
                                    "5 - Sair \n"
                                );

                                string resposta = Console.ReadLine();

                                Sementes sementeAtual = sementes[i];

                                switch (resposta)
                                {
                                    case "1":
                                        Console.WriteLine("Informe o novo nome: ");
                                        string novoNome = Console.ReadLine();

                                        sementeAtual.nome = novoNome;
                                        sementes[i] = sementeAtual;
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

                                        sementeAtual.preco = novoPreco;
                                        sementes[i] = sementeAtual;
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

                                        sementeAtual.quantidadeEmEstoque = quantidade;
                                        sementes[i] = sementeAtual;
                                        break;

                                    case "4":
                                        Console.WriteLine("Informe a nova unidade de medida: ");
                                        string unidadeMedida = Console.ReadLine();

                                        sementeAtual.unidadeMedida = unidadeMedida;
                                        sementes[i] = sementeAtual;
                                        break;

                                    case "5":
                                        Console.WriteLine("Saindo...");
                                        break;

                                    default:
                                        Console.WriteLine("Número inválido");
                                        break;
                                }

                                SalvarSementes();
                            }
                        }

                        {
                            int i = BuscarImplemento(nome);

                            if (i != -1)
                            {
                                Console.WriteLine($"ID: {implementos[i].ID}");
                                Console.WriteLine($"Nome: {implementos[i].nome}");
                                Console.WriteLine($"Preço: {implementos[i].preco}");
                                Console.WriteLine($"Quantidade em Estoque: {implementos[i].quantidadeEmEstoque}\n");
                                
                                Console.WriteLine(
                                    "O que deseja alterar: \n" +
                                    "1 - Nome \n" +
                                    "2 - Preço \n" +
                                    "3 - Quantidade \n" +
                                    "4 - Sair \n"
                                );

                                string resposta = Console.ReadLine();

                                Implementos implementoAtual = implementos[i];

                                switch (resposta)
                                {
                                    case "1":
                                        Console.WriteLine("Informe o novo nome: ");
                                        string novoNome = Console.ReadLine();

                                        implementoAtual.nome = novoNome;
                                        implementos[i] = implementoAtual;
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

                                        implementoAtual.preco = novoPreco;
                                        implementos[i] = implementoAtual;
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

                                        implementoAtual.quantidadeEmEstoque = quantidade;
                                        implementos[i] = implementoAtual;
                                        break;

                                    case "4":
                                        Console.WriteLine("Saindo...");
                                        break;

                                    default:
                                        Console.WriteLine("Número inválido");
                                        break;
                                }

                                SalvarImplementos();
                            }
                        }

                        break;

                    case 2:
                        Console.WriteLine("Informe o nome do produto: ");
                        nome = Console.ReadLine();

                        {
                            int i = BuscarSemente(nome);

                            if (i != -1)
                            {
                                Console.WriteLine("Deseja excluir o produto:  " + sementes[i].nome);

                                char resposta = char.ToUpper(char.Parse(Console.ReadLine()));

                                if (resposta == 'S')
                                {
                                    sementes.RemoveAt(i);
                                    SalvarSementes();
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
                            }
                        }

                        {
                            int i = BuscarImplemento(nome);

                            if (i != -1)
                            {
                                Console.WriteLine("Deseja excluir o produto:  " + implementos[i].nome);

                                char resposta = char.ToUpper(char.Parse(Console.ReadLine()));

                                if (resposta == 'S')
                                {
                                    implementos.RemoveAt(i);
                                    SalvarImplementos();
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

        foreach (Sementes estoque in sementes)
        {
            Console.WriteLine("ID: " + estoque.ID);
            Console.WriteLine("Nome: " + estoque.nome);
            Console.WriteLine("Preço: " + estoque.preco);
            Console.WriteLine("Unidade de Medida: " + estoque.unidadeMedida);
            Console.WriteLine("Quantidade em Estoque: " + estoque.quantidadeEmEstoque);
        }

        foreach (Implementos estoque in implementos)
        {
            Console.WriteLine("ID: " + estoque.ID);
            Console.WriteLine("Nome: " + estoque.nome);
            Console.WriteLine("Preço: " + estoque.preco);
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
            Console.WriteLine("Categoria: " + imprimeVendas.categoria);
            Console.WriteLine("Nome: " + imprimeVendas.nome);
            Console.WriteLine("Valor da Venda: " + imprimeVendas.valorVenda);
            Console.WriteLine("Hora da venda: " + imprimeVendas.dataHoraVenda);
            Console.WriteLine("============================");
            Console.WriteLine();
        }

        Console.WriteLine("===== TOTAIS =====");
        Console.WriteLine("Total Sementes: " + TotalVendasPorCategoria("Semente"));
        Console.WriteLine("Total Implementos: " + TotalVendasPorCategoria("Implemento"));
        Console.WriteLine("Total Geral: " + TotalGeralVendas());

        Console.WriteLine("\nPressione ENTER para voltar ao menu.");
        Console.ReadLine();
    }

    static void Main(string[] args)
    {
        CarregarSementes();
        CarregarImplementos();
        CarregarVendasRealizadas();
        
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