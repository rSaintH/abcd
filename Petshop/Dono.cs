class Dono
{
    public Dono(string nome, int idade)
    {
        
    }

    List<Pet> pets = [];

    public string Nome { get; }
    public int Idade { get; }

    public void AdicionarPet(Pet pet)
    {
        pets.Add(pet);
        Console.WriteLine($"{pet.Nome} foi adicionado a {Nome}");
    }

    public void ListarPets()
    {
        pets.ForEach(p => Console.WriteLine($"{p.Nome} - {p.Especie} ({p.Idade} anos)"));
    }

    

}