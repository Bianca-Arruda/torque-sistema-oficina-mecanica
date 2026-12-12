using System.Text;
using System.Text.Json;
using Backend.Services.Interfaces;

namespace Backend.Services
{
     public class WhatsappService : IWhatsappService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public WhatsappService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;

        }
/*
        public async Task EnviarMensagemAsync(string telefone, string mensagem)
        {
            telefone = new string(telefone.Where(char.IsDigit).ToArray());

            var payload = new
            {
                number = $"{telefone}@s.whatsapp.net",
                text = mensagem
            };

        var url = $"/message/sendText/{_config["EvolutionApi:Instance"]}";

            Console.WriteLine("URL: " + url);
            Console.WriteLine("Payload: " + JsonSerializer.Serialize(payload));

            var request = new HttpRequestMessage(
                HttpMethod.Post, url
            );

            

            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

        Console.WriteLine(body);
        Console.WriteLine($"STATUS: {response.StatusCode}");
        Console.WriteLine($"BODY: {body}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Erro Evolution API: {body}");
            }
        }*/

        public async Task EnviarMensagemAsync(string telefone, string mensagem)
{
    telefone = new string(telefone.Where(char.IsDigit).ToArray());
    if (!telefone.StartsWith("55"))
{
    telefone = "55" + telefone;
}

    var payload = new
    {
        number = $"{telefone}@s.whatsapp.net",
        text = mensagem
    };

    var url = $"/message/sendText/{_config["EvolutionApi:Instance"]}";

    var request = new HttpRequestMessage(HttpMethod.Post, url);

    request.Headers.Add("apikey", _config["EvolutionApi:ApiKey"]);

    request.Content = new StringContent(
        JsonSerializer.Serialize(payload),
        Encoding.UTF8,
        "application/json"
    );

    var response = await _http.SendAsync(request);
    var body = await response.Content.ReadAsStringAsync();

    Console.WriteLine(body);

    if (!response.IsSuccessStatusCode)
        throw new Exception($"Erro Evolution API: {body}");
}
    }
}
