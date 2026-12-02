internal class Interacao
{
    public Interacao(string prompt, string resposta)
    {
        Prompt = prompt;
        Resposta = resposta;
    }
    public string Prompt { get; }
    public string Resposta { get; }

    public string getInteracao()
    {
        return $"Usuário: {Prompt}\nDeepSeek: {Resposta};\n";
    }
}