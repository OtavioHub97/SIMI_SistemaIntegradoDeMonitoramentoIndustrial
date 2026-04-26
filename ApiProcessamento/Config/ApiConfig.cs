namespace ApiProcessamento.Config
{
    /// <summary>
    /// Classe de configuração para a API, contendo propriedades que podem ser definidas
    /// no arquivo appsettings.json ou em variaves de ambiente. Neste  exemplo, temos a
    /// propriedade MaxTemperatura, que pode ser usada para definir um limite maximo de temperatura para os dados recebidos pela API.
    /// 
    /// </summary>
    public class ApiConfig
    {
        public double MaxTemperatura { get; set; }
    }
}
