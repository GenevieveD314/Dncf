using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Directions
    {
        [Key]
        public int IdDirection { get; set; }
        [MaxLength(50)]
        public string NomDirection { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; }
        [MaxLength(50)]
        public virtual List<Personnels>? ListePersonnel { get; set; }
        public virtual List<Courriers>? ListeCourrier { get; set; }



    }
}
