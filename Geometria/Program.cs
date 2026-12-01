using Geometria.Menus;
using Geometria.Models;
List<Forma> formasGeometricas = [];
Forma forma1 = new Quadrado(2);
Forma forma2 = new Triangulo(3,4,5);
formasGeometricas.Add(forma1);
formasGeometricas.Add(forma2);

Dictionary<int, Menu> opcoesValidas = new();
opcoesValidas.Add(1, new MenuCriarQuadrado());
opcoesValidas.Add(2, new MenuCriarTriangulo());
opcoesValidas.Add(3, new MenuExibirTudo());
void Main()
{   
    Thread.Sleep(2000);
    Console.Clear();
    Console.WriteLine("bem vindo a esse lixo");
    Console.WriteLine("Escolhe uma forma pra criar");
    Console.WriteLine("1- quadrado");
    Console.WriteLine("2- triangulo");
    Console.WriteLine("3- exibir formas e descricoes");
    int opcao = int.Parse(Console.ReadLine()!);
    opcoesValidas[opcao].Executar(formasGeometricas);
    if (opcao > 0) Main();
}
Main();