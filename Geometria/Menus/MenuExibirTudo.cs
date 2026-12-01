namespace Geometria.Menus;
using Geometria.Models;


internal class MenuExibirTudo : Menu
{
    public override void Executar(List<Forma> formasGeometricas)
    {
        base.Executar(formasGeometricas);
        formasGeometricas.ForEach(f => f.Apresentar());
        Console.WriteLine("pressione qualquer botao pra voltar");
        Console.ReadKey();
        Thread.Sleep(1000);
        Console.Clear();
    }
}