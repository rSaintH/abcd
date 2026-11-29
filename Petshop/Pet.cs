class Pet
{
    public Pet(string especie, string nome, int idade, Dono dono)
    {
        Especie = especie;
        Nome = nome;
        Idade = idade;
        Dono = dono;
    }

    public string Especie { get; }

    public string Nome { get; }
    public int Idade { get; }

    public Dono Dono { get; }
}