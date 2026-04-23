namespace appli_de_sinistre.Models
{
    public class Sinistre
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateSinistre { get; set; }
        public string Statut { get; set; } = "En attente";
        public DateTime DateCreation { get; set; } = DateTime.Now;

        //le lien avec le client 
        public int ClientId { get; set; }  //A quel client appartient ce sinistre 
        public Client? Client { get; set; }  //le lien direct vers l'objet client
    }
}
