using System.ComponentModel.DataAnnotations;

namespace assignment_3.Models
{
    public class GuestbookEntry
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string Title { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 20)]
        public string Message { get; set; }
    }
}