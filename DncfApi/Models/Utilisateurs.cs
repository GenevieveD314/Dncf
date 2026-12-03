using System.ComponentModel.DataAnnotations;

namespace DncfApi.Models
{
    public class Utilisateurs
    {
        [Key]
        public int IdUtilisateur { get; set; }
        [MaxLength(50)]
        public string NomUtilisateur { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        [MaxLength(255)]
        public string Password { get; set; } = string.Empty;
        [MaxLength(50)]
        public string? Role {  get; set; }
        public DateTime DateCreation {  get; set; }
        public int PersonnelId {  get; set; }
        public virtual Personnels? Personnel {  get; set; }
    }
}
