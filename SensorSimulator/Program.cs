using Shared;
using System;
using System.Net.Http; 
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SensorSimulator
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Instância do HttpClient para fazer as requisições
            HttpClient http = new HttpClient();
            Random random = new Random();

            

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine(" SIMULADOR DE SENSORES INDUSTRIAIS INICIADO");
            Console.WriteLine("-------------------------------------------\n");

            while (true)
            {
                // Gerando os dados do sensor
                // Não envia o Id para que o SQLite use o Auto-Incremento
                SensorData sensor = new SensorData
                {
                    Temperatura = random.Next(20, 100),
                    Pressao = random.NextDouble() * (120 - 80) + 80,
                    Umidade = random.Next(30, 90),
                    Vibracao = random.NextDouble() * 5.0,
                    Timestamp = DateTime.Now
                };

                try
                {
                    HttpResponseMessage response = await http.PostAsJsonAsync("https://localhost:7205/api/v1/sensores", sensor);

                    if (!response.IsSuccessStatusCode)
                    {
                        string erro = await response.Content.ReadAsStringAsync();
                        Console.ForegroundColor = ConsoleColor.Red;
                        
                        Console.WriteLine("[ERRO " + response.StatusCode + "] Temperatura " + sensor.Temperatura + "°C rejeitada: " + erro);
                        Console.ResetColor();
                    }
                    else
                    {
                        SensorData sensorSalvo = await response.Content.ReadFromJsonAsync<SensorData>();

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("[ENVIADO] Id Gerado: " + (sensorSalvo != null ? sensorSalvo.Id.ToString() : "?") +
                                          " | Temp: " + sensor.Temperatura + "°C" +
                                          " | Pressão: " + sensor.Pressao.ToString("F2") +
                                          " | Vibração: " + sensor.Vibracao.ToString("F2"));
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("[FALHA DE CONEXÃO] A API está rodando? Erro: " + ex.Message);
                    Console.ResetColor();
                }

                
                await Task.Delay(2000);
            }
        }
    }
}