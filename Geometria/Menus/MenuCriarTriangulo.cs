namespace Geometria.Menus;
using Geometria.Models;


internal class MenuCriarTriangulo : Menu
{
    public override void Executar(List<Forma> formasGeometricas)
    {
        base.Executar(formasGeometricas);
        Console.Write("Digite o valor do lado 1 do seu triângulo: ");
        double lado1 = double.Parse(Console.ReadLine()!);
        Console.Write("\nDigite o valor do lado 2 do seu triângulo: ");
        double lado2 = double.Parse(Console.ReadLine()!);
        Console.Write("\nDigite o valor do lado 3 do seu triângulo: ");
        double lado3 = double.Parse(Console.ReadLine()!);
        formasGeometricas.Add(new Triangulo(lado1, lado2, lado3));
        Console.WriteLine("Triângulo criado com sucesso!");
    }
}