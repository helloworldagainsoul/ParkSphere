using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace NationalParkWebApp_JGD.Models
{
    public class NationalPark
    
        {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("name")]
        [Required]
        public string Name { get; set; }

        [Required]
        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("pictureUrl")]
        public string PictureUrl { get; set; }

        [JsonProperty("created")]
        public DateTime Created { get; set; }

        [JsonProperty("established")]
        public DateTime Established { get; set; }
    }
}

