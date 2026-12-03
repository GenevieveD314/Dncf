using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Manipuler
    {
        [Key] 
        public int IdManipuler { get; set; }
        public DateTime DateTransmission { get; set; }
        public int ActionEffectuee { get; set; }
        public int Statut { get; set; }

        [MaxLength(100)]
        public string? Commentaire { get; set; }
        public int CourrierId { get; set; }
        public virtual Courriers? Courrier { get; set; }
        public int PersonnelId { get; set; }
        public virtual Personnels? Personnel { get; set; }

    }
}
