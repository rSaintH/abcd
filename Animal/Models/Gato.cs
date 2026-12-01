namespace Animais.Models;

internal class Gato : Imundo
{
    public Gato(string nome) : base(nome){}
    public override void EmitirSom()
    {
        Console.WriteLine("miau");
    }
}