using Shared;
using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Input;
using SensorInterface.Command; // Certifique-se que sua classe RelayCommand está aqui

namespace SensorInterface
{
    public class MainViewModel
    {
        public ObservableCollection<SensorData> Sensores { get; set; }
        private readonly HttpClient _httpClient;

       
        public ICommand CarregarSensoresCommand { get; }

        public MainViewModel()
        {
            Sensores = new ObservableCollection<SensorData>();
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7205/") };

            
            CarregarSensoresCommand = new RelayCommand(AtualizarDados);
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
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro de Conexão");
            }
        }
    }
}