using System;
using System.Text.Json.Serialization;

namespace Calculadora.Models
{
    public class CalculationResponseModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("valorA")]
        public decimal ValueA { get; set; }

        [JsonPropertyName("valorB")]
        public decimal ValueB { get; set; }

        [JsonPropertyName("resultado")]
        public decimal Result { get; set; }

        [JsonPropertyName("operacao")]
        public string Operation { get; set; } = string.Empty;

        [JsonPropertyName("dataCalculo")]
        public DateTime CalculationDate { get; set; }
    }
}
