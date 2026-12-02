namespace Geometria.Models;

internal interface IForma
{
    public double CalcularArea();
    public double CalcularPerimetro(); // poderiam ser métodos abstratos na propria classe abstract 'Forma'
}