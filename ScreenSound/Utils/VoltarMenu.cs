namespace ScreenSound.Utils;

internal static class Util
{
    public static void LimparConsoleVoltar()
    {
        Console.WriteLine("Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
    }
}

