using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Courriers
    {
        [Key]
        public int IdCourrier { get; set; }
        [MaxLength(150)]
        public string References { get; set; }
        [MaxLength(200)]
        public string Objet { get; set; }
        [MaxLength(80)]
        public string TypeCourrier { get; set; }
        public DateTime DateReception { get; set; }
        [MaxLength(50)]
        public string Expediteur { get; set; }
        [MaxLength(50)]
        public string Destinateur { get; set; }
        [MaxLength(500)]
        public string CheminDocument { get; set; }
        public int DirectionId { get; set; }
        public virtual Directions? Direction { get; set; }

        public virtual List<Manipuler>? ListeManipuler { get; set; }

    }
}
