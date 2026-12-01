using System.ComponentModel.Design.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace Geometria.Models;
using Geometria.Utils;
internal class Triangulo : Forma
{
    public Triangulo(double l1, double l2, double l3)
    {
        if (l1 <= 0 || l2 <= 0 || l3 <= 0)
        {
            throw new ArgumentException("n pode valor negativo");
        }
        if (l1 + l2 < l3 || l2 + l3 < l1 || l1 + l3 < l2) 
        {
            throw new ArgumentException("Valores inválidos para um triângulo");
        }
        if (l1 + l2 == l3 || l2 + l3 == l1 || l1 + l3 == l2)
        {
            throw new ArgumentException("Triângulo degenerado, insira valores decentes");
        }
        if (l1 == l2 && l2 == l3)
        {
            Tipo = "Equilátero";
        } 
        else if (l1 == l2 || l2 == l3 || l1 == l3)
        {
            Tipo = "Isósceles";
        } else {
            var l = new [] { l1, l2, l3};
            Array.Sort(l);
            Tipo = l[2] * l[2] == l[0] * l[0] + l[1] * l[1] ? "Retângulo" : "Escaleno";
        }
        
        L1 = l1;
        L2 = l2;
        L3 = l3;

        
    }
    public string FormaG = "Triângulo";
    public double L1 { get; }
    public double L2 { get; }
    public double L3 { get; }
    
    
  
    public string Tipo { get; }
    public override double CalcularArea()
    {
        double s = (L1 + L2 +L3) / 2;
        return Math.Pow((s*(s-L1)*(s-L2)*(s-L3)), 0.5);
    }

    public override double CalcularPerimetro()
    {
        return L1 + L2 + L3;
    }

    public override void Apresentar()
    {
        double a = CalcularArea();
        double p = CalcularPerimetro();
        Console.WriteLine($"{FormaG} {Tipo}");
        Console.WriteLine($"Área: {a}, Perímetro: {p}");
        Utils.Sublinhar();
    }
}