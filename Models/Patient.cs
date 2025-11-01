namespace G_cabinetMedical.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public virtual ICollection<RendezVous>? RendezVous { get; set; }
        public virtual ICollection<TransactionFinanciere>? TransactionFinancieres { get; set; }
        public virtual ICollection<DossierMedical>? DossierMedicals { get; set; }
    }
}