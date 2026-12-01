namespace Geometria.Models;

internal abstract class Forma // abstract marca que a classe TEM que ser sobrescrita pelas filhas. é implicitamente 'virtual'
{
    public abstract double CalcularArea();
    
    public abstract double CalcularPerimetro();

    public abstract void Apresentar();
}