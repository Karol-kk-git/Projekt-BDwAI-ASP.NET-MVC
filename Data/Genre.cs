using System.ComponentModel.DataAnnotations;
namespace WypozyczalniaGier.Data;
using System.Collections.Generic;
    public class Genre {
        public int Id { get; set; }
        [Required(ErrorMessage = "Nazwa gatunku jest wymagana")]
        public string Name { get; set; }
        public List<Game>? Games { get; set; }
    }
