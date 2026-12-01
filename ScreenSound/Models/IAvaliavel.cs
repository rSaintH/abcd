namespace ScreenSound.Models;

internal interface IAvaliavel
{
    double Media { get; }
    void AdicionarNota(Avaliacao nota);
} // obriga todas as classes que implementarem a interface a terem esses métodos