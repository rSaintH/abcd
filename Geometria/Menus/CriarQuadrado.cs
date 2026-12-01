namespace Geometria.Menus;
using Geometria.Models;

internal class MenuCriarQuadrado : Menu
{
    public override void Executar(List<Forma> formasGeometricas)
    {
        base.Executar(formasGeometricas);
        Console.Write("Digite o valor do lado do seu quadrado: ");
        double lado = double.Parse(Console.ReadLine()!);
        formasGeometricas.Add(new Quadrado(lado));
        Console.WriteLine("Quadrado criado com sucesso!");  
    }
}