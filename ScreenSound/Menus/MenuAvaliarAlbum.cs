using ScreenSound.Models;
using ScreenSound.Utils;
namespace ScreenSound.Menus;

internal class MenuAvaliarAlbum : Menu
{
    public override void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        base.Executar(bandasRegistradas);
         ExibirTituloDaOpcao("Avaliar álbum");
    Console.Write("Digite o nome da banda que deseja avaliar um álbum: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Banda banda = bandasRegistradas[nomeDaBanda];
        Console.Write("Digite o nome do álbum que deseja avaliar: ");
        string nomeDoAlbum = Console.ReadLine()!;
        Album? album = banda.Albuns.FirstOrDefault(a => a.Nome == nomeDoAlbum);
        if (album is not null)
            {
                Console.Write($"Qual a nota que o álbum {nomeDoAlbum} merece: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                album.AdicionarNota(nota);
                Console.WriteLine($"\nA nota {nota.Nota} foi registrada com sucesso para o álbum {nomeDoAlbum}");
                Thread.Sleep(2000);
                Console.Clear(); 
            }
            else
            {
                Console.WriteLine($"\nO álbum {nomeDoAlbum} não foi encontrado.");
                Util.LimparConsoleVoltar();
            }
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada!");
        Util.LimparConsoleVoltar();
    }
    }
}