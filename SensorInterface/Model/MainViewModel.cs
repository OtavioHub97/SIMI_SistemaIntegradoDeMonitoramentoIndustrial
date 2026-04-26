using SensorInterface.Command;
using SensorInterface.ViewModels;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Input;

namespace SensorInterface.Model
{
    public class MainViewModel : BaseViewModel
    {
        private ObservableCollection<SensorData> _sensores;

        /// <summary>
        /// Lista completa com todos os sinais industriais para exibir na tela
        /// </summary>
        public ObservableCollection<SensorData> Sensores
        {
            get => _sensores;
            set
            {
                _sensores = value;
                OnPropertyChanged(nameof(Sensores)); 
            }
        }

        /// <summary>
        /// Comandos
        /// </summary>
        public ICommand CarregarSensoresCommand { get; }

        public MainViewModel()
        {
            // Inicializa a lista vazia
            Sensores = new ObservableCollection<SensorData>();

            // Comandos
            CarregarSensoresCommand = new RelayCommand(CarregarSensores);
        }

        private async void CarregarSensores()
        {
            try
            {
                var http = new HttpClient();

                // Faz a requisição GET para a API
                var dados = await http.GetFromJsonAsync<List<SensorData>>(
                    "https://localhost:7205/api/v1/sensores");

                // Limpa a lista antiga antes de carregar a nova
                Sensores.Clear();

                if (dados != null)
                {
                    // Adiciona os objetos completos (agora com Pressão, Umidade e Vibração!)
                    foreach (var sensor in dados)
                    {
                        Sensores.Add(sensor);
                    }
                }
            }
            catch (Exception ex)
            {
                // Registra o erro no console de depuração se a API estiver offline
                System.Diagnostics.Debug.WriteLine($"[FALHA NA INTERFACE]" +
                    $" Erro ao buscar dados da API: {ex.Message}");
            }
        }
    }
}