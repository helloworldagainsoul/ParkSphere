using System.ComponentModel.DataAnnotations;

namespace NationalParkAPIjgd.Models
{

    public class NationalParkDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string State { get; set; }
        public byte[]? Picture { get; set; }
        public string? PictureUrl { get; set; }
        public DateTime Created { get; set; }
        public DateTime Established { get; set; }
    }
}