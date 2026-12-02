using ScreenSound.Menus;
using ScreenSound.Models;
using ScreenSound.Utils;


internal class MenuCriarDescricaoBanda : Menu
{
    public override void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        Console.Write("Digite o nome da banda a receber descrição: ");
        string nomeDaBanda = Console.ReadLine()!;
        if (bandasRegistradas.ContainsKey(nomeDaBanda))
        {
            Banda banda = bandasRegistradas[nomeDaBanda];
            banda.AdicionarDescricao().Wait(); // o .Wait() funciona como um 'await', mas fica parado até o programa responder
            Console.WriteLine("Descrição adicionada com sucesso!");
            Console.WriteLine(banda.Descricao);
            Util.LimparConsoleVoltar();
        }
        else
        {
            Console.WriteLine("\nBanda não encontrada.");
            Util.LimparConsoleVoltar();
        }
    }
}