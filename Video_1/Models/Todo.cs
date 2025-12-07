//
using System.ComponentModel.DataAnnotations;
using Video_1.Enums;
using Video_1.ViewModels;

namespace Video_1.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }



    }
}
