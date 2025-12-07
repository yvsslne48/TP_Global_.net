using System;
using System.ComponentModel.DataAnnotations;
using Video_1.Enums;

namespace Video_1.ViewModels
{
    public class TodoEditVM
    {
        [Required]
        public string Libelle { get; set; }

        [Required]
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }

        [Required]
        public State Statut { get; set; }
    }
}
