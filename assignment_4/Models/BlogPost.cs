using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;
using System;

namespace assignment_4.Models
{
    public class BlogPost
    {
        [Key] 
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Title { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Summary { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Content { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public DateTime CreatedAt { get; set; }

        public string UserId { get; set; }  // Foreign key
        
        [System.ComponentModel.DataAnnotations.Required]
        public string Nickname { get; set; }

        // Navigation property to the ApplicationUser
        public ApplicationUser User { get; set; }
    }
}