class Consulta
{
    public Consulta(Medico medico, Pet pet, DateTime data)
    {
        Medico = medico;
        Pet = pet;
        Data = data;
    }

    public Medico Medico { get; }
    public Pet Pet { get; }

    public DateTime Data { get; }

    public bool Ocorrido { get; set ; }

    public void ExibirDetalhes()
    {
        Console.WriteLine("Consulta Pet Shop");
        Console.WriteLine($"Médico: {Medico.Nome} - Consulta para {Pet.Nome} de {Pet.Dono.Nome} em {Data}");
        if (Ocorrido)
        {
            Console.WriteLine("Consulta já realizada");
        }   else
        {
            Console.WriteLine("Consulta pendente");
        }
    }



}