using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(150)]
        public string Venue { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Required]
        [StringLength(100)]
        public string Organiser { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TicketPrice { get; set; }

        [Required]
        [Range(1, 100000)]
        public int Capacity { get; set; }

        [StringLength(500)]
        public string? ImagePath { get; set; }

        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}