using ScreenSound.Models;
using ScreenSound.Utils;

namespace ScreenSound.Menus;

internal class MenuExibirDetalhesAlbum : Menu
{
    public override void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        base.Executar(bandasRegistradas);
        ExibirTituloDaOpcao("Exibir detalhes do Álbum");
        Console.Write("Digite o nome da banda que deseja ver um álbum: ");
        string nomeDaBanda = Console.ReadLine()!;
        if (bandasRegistradas.ContainsKey(nomeDaBanda))
        {
            Banda banda = bandasRegistradas[nomeDaBanda];
            Console.Write("Digite o nome do álbum que deseja visualizar: ");
            string nomeDoAlbum = Console.ReadLine()!;
            Album? album = banda.Albuns.FirstOrDefault(a => a.Nome == nomeDoAlbum);
            
            if (album is not null)
            {
                Console.WriteLine($"A média do álbum é {album.Media}");
                Util.LimparConsoleVoltar();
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


