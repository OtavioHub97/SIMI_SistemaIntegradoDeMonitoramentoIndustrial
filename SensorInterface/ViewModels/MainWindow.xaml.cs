using Shared;
using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows; 
using System.Collections.Generic;

namespace SensorInterface
{
    public class MainViewModel
    {
        public ObservableCollection<SensorData> Sensores { get; set; }

        private readonly HttpClient _httpClient;

        public MainViewModel()
        {
            Sensores = new ObservableCollection<SensorData>();
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7205/") };
        }

        public async void AtualizarDados()
        {
            try
            {
                var dados = await _httpClient.GetFromJsonAsync<List<SensorData>>("api/v1/sensores");

                if (dados != null)
                {
                    Sensores.Clear();
                    foreach (var item in dados)
                    {
                        Sensores.Add(item);
                    }
                }
            }
            catch (HttpRequestException)
            {
        
                MessageBox.Show("Não foi possível conectar à API. Verifique se ela está rodando!",
                                "Erro de Conexão", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro inesperado: " + ex.Message,
                                "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}