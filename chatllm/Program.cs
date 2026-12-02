using System.Text;
using OpenAI.Responses;
using ChatLLM.Utils;

Console.WriteLine("Bem vindo ao chat com IA!");


SortedDictionary<int, Interacao> historicoChat = new();
async Task Chat(SortedDictionary<int, Interacao> historicoChat)
{
    
    string _prompt = AskPrompt();
    if (_prompt is "/sair") Sair(); else
    {
        string prompt = $"Essa é a mensagem atual do usuário: {_prompt}. Sua resposta:";
        
        string historico;
        if (historicoChat.Count() > 0)
        {
            historico = getHistorico(historicoChat);
            
        }
        else
        {
            historico = "";
            
        }
        
        string mensagem = historico + prompt;
        

        string resposta = await Enviar(mensagem);
        
        Interacao interacao = new(prompt, resposta);

        
        int proximoId;
        if (historicoChat.Count() > 0){
            proximoId = historicoChat.Keys.Last() + 1;
        }
        else
        {
            proximoId = 1;
        }
        
        historicoChat.Add(proximoId, interacao);
        
        Console.WriteLine("\nDeepSeek: " + resposta);
        
        await Chat(historicoChat);
    }
}
async Task<string> Enviar(string mensagem)
{
    string resposta = await DeepSeekService.SendAsync(mensagem);
    return resposta;
}

string getHistorico(SortedDictionary<int, Interacao> historicoChat)
{   
    string historico = "Esse é o histórico da conversa:\n";
    foreach (var (id, interacao) in historicoChat)
    {
        string _interacao = interacao.getInteracao();
        string _interacaoComId = $"{id}: {_interacao}";
        historico += _interacaoComId;
    }
    return historico;
}

string AskPrompt()
{   
    Console.Write("Escrever: (/sair para sair)");
    string prompt = Console.ReadLine()!;
    return prompt;
}
void Sair()
{
    Console.Clear();
    Console.WriteLine("Você escolheu sair!");
    Thread.Sleep(3000);
}

void SimularCarregamento(string texto)
{
    Console.WriteLine(texto);
    Thread.Sleep(2000);
}
await Chat(historicoChat);