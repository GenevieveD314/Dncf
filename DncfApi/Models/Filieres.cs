using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Filieres
    {
        [Key]
        public int IdFiliere { get; set; }
        [MaxLength(100)]
        public string NomFiliere { get; set; }
        public int? NombreAnnee { get; set; }
        [MaxLength (50)]
        public virtual List<Personnels>? ListePersonnel { get; set; }
    }
}
