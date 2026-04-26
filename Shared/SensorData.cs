using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Shared
{
    public class SensorData
    {
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Id { get; set; }

        public double Temperatura { get; set; }
        public DateTime Timestamp { get; set; }

        // Propriedades adicionadas 
        public double Pressao { get; set; }
        public double Umidade { get; set; }

        // Sinal industrial escolhido
        public double Vibracao { get; set; }
    }
}