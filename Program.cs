using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args) {
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");
        
        string url = "https://api.github.com/user/1";

        HttpResponseMessage response = await client.GetAsync(url);
        // CONDICAO
        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync(); 
            // Converte
            var usuario = JsonSerializer.Deserialize<UsuarioGitHub>(json);

            Console.WriteLine($"Nome: {usuario.name}");
            Console.WriteLine($"Empresa: {usuario.company}");
            Console.WriteLine($"Localizacao: {usuario.location}");
            Console.WriteLine($"Login: {usuario.login}");
        } else
        {
            Console.WriteLine("Erro a usar API");
        }
    }
}

// MAPEAR O JSON

public class UsuarioGitHub
{
    public string login {get; set;}
    public string name {get; set;}
    public string company {get; set;}
    public string location {get; set;}
}
    