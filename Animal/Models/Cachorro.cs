namespace Animais.Models;

internal class Cachorro : Imundo
{
    public Cachorro(String nome) : base(nome){}
    public override void EmitirSom()
    {
        base.EmitirSom();
        Console.WriteLine("auau");
    }
}