using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace WypozyczalniaGier.Data;
    public class Rental {
        public int Id { get; set; }
        public int GameId { get; set; }
        public Game? Game { get; set; }
        public string UserId { get; set; }
        public IdentityUser? User { get; set; }
        [DataType(DataType.Date)]
        public DateTime RentalDate { get; set; } = DateTime.Now;
        
        [Required(ErrorMessage = "Podaj okres wypożyczenia")]
        [Range(1, 30, ErrorMessage = "Okres musi wynosić od 1 do 30 dni")]
        public int DurationDays { get; set; }
    }
