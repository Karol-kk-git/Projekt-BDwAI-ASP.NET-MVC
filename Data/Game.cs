using System.ComponentModel.DataAnnotations;
namespace WypozyczalniaGier.Data;
    public class Game {
        public int Id { get; set; }
        [Required(ErrorMessage = "Tytuł jest wymagany")]
        public string Title { get; set; }
        [Range(1, 20, ErrorMessage = "Liczba graczy: 1-20")]
        public int MaxPlayers { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
        public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    }

