using System.Runtime.Intrinsics.X86;
using ScreenSound.Models;
using ScreenSound.Menus;
using ScreenSound.Utils;



Dictionary<string, Banda> bandasRegistradas = new();
Banda queen = new("Queen");
queen.AdicionarNota(new Avaliacao(4));
queen.AdicionarNota(new Avaliacao(9));
queen.AdicionarNota(new Avaliacao(6));
Banda beatles = new("Beatles");
beatles.AdicionarNota(new Avaliacao(6));
beatles.AdicionarNota(new Avaliacao(3));
beatles.AdicionarNota(new Avaliacao(2));
bandasRegistradas.Add("Queen", queen);
bandasRegistradas.Add("Beatles", beatles);
Album album1 = new("Músicas boas");
queen.AdicionarAlbum(album1);
album1.AdicionarNota(new Avaliacao(4));
album1.AdicionarNota(new Avaliacao(9));
album1.AdicionarNota(new Avaliacao(7));
album1.AdicionarNota(new Avaliacao(8));
Album album2 = new("Músicas ruins");
queen.AdicionarAlbum(album2);
album2.AdicionarNota(new Avaliacao(2));
album2.AdicionarNota(new Avaliacao(3));
album2.AdicionarNota(new Avaliacao(5));
album2.AdicionarNota(new Avaliacao(1));

Dictionary<int, Menu> opcoes = new();
opcoes.Add(1, new MenuRegistrarBanda());
opcoes.Add(2, new MenuRegistrarAlbum());
opcoes.Add(3, new MenuMostrarBandas());
opcoes.Add(4, new MenuAvaliarBanda());
opcoes.Add(5, new MenuAvaliarAlbum());
opcoes.Add(6, new MenuExibirDetalhesBanda());
opcoes.Add(7, new MenuExibirDetalhesAlbum());
opcoes.Add(8, new MenuCriarDescricaoBanda());
opcoes.Add(-1, new MenuSair());

void ExibirLogo()
{
    Console.WriteLine(@"

░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    Console.WriteLine("Boas vindas ao Screen Sound 2.0!");
}

void ExibirOpcoesDoMenu()
{
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para registrar o álbum de uma banda");
    Console.WriteLine("Digite 3 para mostrar todas as bandas");
    Console.WriteLine("Digite 4 para avaliar uma banda");
    Console.WriteLine("Digite 5 para avaliar um álbum");
    Console.WriteLine("Digite 6 para exibir os detalhes de uma banda");
    Console.WriteLine("Digite 7 para exibir os detalhes de um álbum");
    Console.WriteLine("Digite 8 para criar a descrição de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
    if (!opcoes.ContainsKey(opcaoEscolhidaNumerica))
    {
        Console.WriteLine("Opcao inválida");
    }
    else
    {
        Menu menuEscolhido = opcoes[opcaoEscolhidaNumerica];
        menuEscolhido.Executar(bandasRegistradas);
        if (opcaoEscolhidaNumerica > 0) ExibirOpcoesDoMenu(); //fazer o menu aparecer dnv




    }
}
;

ExibirOpcoesDoMenu();