using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MovieArchiveApp.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı boş bırakılamaz.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Film türü seçilmelidir.")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Yönetmen alanı zorunludur.")]
        public string Director { get; set; }

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Puan zorunludur.")]
        public double Rating { get; set; }

        public string? PosterUrl { get; set; }

        [NotMapped]
        public IFormFile? PosterFile { get; set; }
    }
}