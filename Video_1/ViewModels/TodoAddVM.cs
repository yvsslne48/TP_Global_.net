using System.ComponentModel.DataAnnotations;
using Video_1.Enums;

namespace Video_1.ViewModels
{
    public class TodoAddVM //single responsability c'est abligatoire de fait deux classe different 
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Statut { get; set; } //TODO; DOING, DONE;
    }
}
