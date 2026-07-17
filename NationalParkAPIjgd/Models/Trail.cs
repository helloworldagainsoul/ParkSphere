using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NationalParkAPIjgd.Models
{
    public class Trail
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Distance { get; set; }

        [Required]
        public string Elevation { get; set; }

        public DateTime DateCreated { get; set; }

        public enum DifficultyType
        {
            Easy,
            Moderate,
            Difficult
        }

        public DifficultyType Difficulty { get; set; }
      

        // 🔥 NEW PART (relationship)

        public int NationalParkId { get; set; }

        [ForeignKey("NationalParkId")]
        public NationalPark NationalPark { get; set; }
    }
}
