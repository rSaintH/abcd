namespace Animais.Models;

internal class Imundo
{   
    public string Nome { get; }
    public Imundo(string nome)
    {
        Nome = nome;
    }
    public virtual void EmitirSom()
    {
        Console.WriteLine("Eu sou um animal!");
    }
}