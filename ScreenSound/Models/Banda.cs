using ScreenSound.Menus;
using ScreenSound.Utils;
namespace ScreenSound.Models;
internal class Banda : IAvaliavel // banda implementa a interface IAvaliavel
{
    private List<Album> albuns = new List<Album>();
    public List<Avaliacao> notas = new List<Avaliacao>();

    public Banda(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; }
    private string? _descricao { get; set;}
    public string? Descricao => _descricao;
    public double Media
    {
        get
        {
            if (notas.Count() == 0) return 0;
            else return notas.Average(avaliacao => avaliacao.Nota);
        }
    } // notas é uma LISTA de avaliações, e cada avaliação tem a propriedade Nota
    public IReadOnlyList<Album> Albuns => albuns.AsReadOnly(); 

    public async Task AdicionarDescricao()
    {
        string prompt = $"Crie uma descrição breve e informal para a banda {Nome}. A descrição deve incluir o nome da banda.";
        _descricao = await DeepSeekService.SendAsync(prompt);
    }
    public void AdicionarAlbum(Album album) 
    { 
        albuns.Add(album);
    }

    public void AdicionarNota(Avaliacao nota)
    {
        notas.Add(nota);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia da banda {Nome}");
        foreach (Album album in albuns)
        {
            Console.WriteLine($"Álbum: {album.Nome} ({album.DuracaoTotal})");
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is Banda other)
        {
            return Nome.Equals(other.Nome);
        }
        return false;
    }
    public override int GetHashCode()
    {
        return Nome.GetHashCode();
    }
}