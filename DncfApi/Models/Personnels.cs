using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Personnels
    {
        [Key]
        public int IdPersonnel { get; set; }
        [MaxLength(20)]
        public string? NomPersonnel { get; set; }
        [MaxLength(25)]
        public string? PrenomPersonnel { get; set; }
        [MaxLength(1)]
        public string? Sexe { get; set; }
        public int TypePersonnel { get; set; }
        public DateTime?  DateDebut { get; set; }
        public DateTime?  DateFin { get; set; }      
        public int DirectionId { get; set; }
        public virtual Directions?  Direction { get; set; } 
        public int FiliereId { get; set; }
        public int UtilisateurId { get; set; }
        public virtual Utilisateurs? Utilisateur { get; set; }
        public virtual Filieres? Filiere { get; set; }
        public virtual List<Manipuler>? ListeManipuler { get; set; }



    }
}
