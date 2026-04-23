namespace appli_de_sinistre.Models
{
    public class Courtier
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty;
        public string Role { get; set; } = "Courtier";
        public DateTime DateCreation  { get; set; } = DateTime.Now;

        //le sinistres gerer par le courtier
        public List<Sinistre> Sinistres { get; set; } = new List<Sinistre>();
    }
}
