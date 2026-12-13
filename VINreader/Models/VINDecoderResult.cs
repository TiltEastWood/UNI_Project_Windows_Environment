using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace VINreader.Models
{
    public class VINDecoderResult
    {
        [JsonPropertyName("vin")]
        public string VIN {  get; set; }
        [JsonPropertyName("make")]
        public string Make { get; set; }
        [JsonPropertyName("model")]
        public string Model { get; set; }
        [JsonPropertyName("year")]
        public int? Year { get; set; }
        [JsonPropertyName("trim")]
        public string Trim { get; set; }
        [JsonPropertyName("body")]
        public string Body { get; set; }
        [JsonPropertyName("transmission")]
        public string Transmission {  get; set; }
        [JsonPropertyName("drivetrain")]
        public string Drivetrain {  get; set; }
    }
}
