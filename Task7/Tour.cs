using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task7
{
    public class Tour
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string CountryCode { get; set; } = string.Empty;

        [JsonPropertyName("countryName")]
        public string CountryName { get; set; } = string.Empty;

        [JsonPropertyName("ticketCount")]
        public int TicketCount { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("isActual")]
        public bool IsActual { get; set; }

        [JsonPropertyName("types")]
        public List<string> Types { get; set; } = new();

        [JsonPropertyName("image")]
        public string? ImagePath { get; set; }

        public string StatusText => IsActual ? "Актуален" : "Не актуален";

        public string PriceText => $"{Price:N0} РУБ";

        public string TicketText => $"Билетов: {TicketCount}";

        public string DescriptionForSearch => $"{Name} {CountryName} {string.Join(" ", Types)}";
    }
}
