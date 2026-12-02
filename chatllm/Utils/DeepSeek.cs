using OpenAI.Responses;
using OpenAI;
using System.ClientModel;
namespace ChatLLM.Utils;
#pragma warning disable OPENAI001


internal static class DeepSeekService{

    public static async Task<string> SendAsync(string prompt){
        var options = new ResponsesClientOptions
        {
            Endpoint = new Uri("https://api.deepseek.com")
        };
        DotNetEnv.Env.TraversePath().Load(); // procura o .env subindo as pastas e carrega as variáveis
        string key = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY")
            ?? throw new InvalidOperationException("DEEPSEEK_API_KEY não encontrada no .env");
        ResponsesClient client = new(
            credential: new ApiKeyCredential(key),
            options: options
            );


        ResponseResult response = await client.CreateResponseAsync(
            "deepseek-flash",
            prompt
        );

        return $"{response.GetOutputText()}";
    }
}