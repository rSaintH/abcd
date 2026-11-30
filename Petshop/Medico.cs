class Medico
{
    public Medico(string nome, int idade, List<String> especializacoes) 
    {
        Nome = nome;
        Idade = idade;
        Especializacoes = especializacoes;
    }

    public string Nome { get; }
    public int Idade { get; } 
    List<String> Especializacoes = []; // especializacao poderia ser uma classe mas nao vai

    public void AdicionarEspecializacao(string especializacao)
    {
        Especializacoes.Add(especializacao);

    }

    
}
