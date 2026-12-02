using ScreenSound.Models;
using ScreenSound.Utils;
namespace ScreenSound.Menus;



internal class MenuExibirDetalhesBanda : Menu
{
   
    public override void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
    base.Executar(bandasRegistradas);
    ExibirTituloDaOpcao("Exibir detalhes da banda");
    Console.Write("Digite o nome da banda que deseja conhecer melhor: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        List<Avaliacao> notasDaBanda = bandasRegistradas[nomeDaBanda].notas; //notas é uma lista de Avaliacao
        Console.WriteLine($"\nA média da banda {nomeDaBanda} é {notasDaBanda.Average(avaliacao => avaliacao.Nota)}.");
        Banda banda = bandasRegistradas[nomeDaBanda];
        if (banda.Descricao is not null) Console.WriteLine(banda.Descricao);
        foreach (var album in banda.Albuns)
            {
                Console.WriteLine($"{album.Nome} - Média: {album.Media}");
            }
        // banda.Albuns.ForEach(a => Console.WriteLine($"{a.Nome} - Média: {a.Media}")); -------- .ForEach() é exclusivo de List<>, e agora Albuns virou IEnumerable<>
        Console.WriteLine("Digite uma tecla para votar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        

    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada!");
        Util.LimparConsoleVoltar();
    }
    }
}
    