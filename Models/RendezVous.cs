using System.ComponentModel.DataAnnotations.Schema;

namespace G_cabinetMedical.Models
{
    public class RendezVous
    {
        public int RendezVousId { get; set; }
        public DateTime Date { get; set; }
        // Other properties related to the appointment

        // Foreign key to the patient associated with the appointment
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

    }
}
