namespace Geometria.Models;
using Geometria.Utils;
internal class Quadrado : Forma
{
    public Quadrado(double lado)
    {
        if (lado <= 0){
            throw new ArgumentException("valor inválido")
;        }
        Lado = lado;
    }

    public double Lado { get; }
    public string FormaG = "Quadrado";

    public override double CalcularArea()
    {
        return Lado * Lado;
    }

    public override double CalcularPerimetro()
    {
        return Lado * 4;
    }

    public override void Apresentar()
    {
        double a = CalcularArea();
        double p = CalcularPerimetro();
        Console.WriteLine($"{FormaG}");
        Console.WriteLine($"Área: {a}, Perímetro: {p}");
        Utils.Sublinhar();
    }
}