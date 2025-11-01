using System.ComponentModel.DataAnnotations.Schema;

namespace G_cabinetMedical.Models
{
    public class TransactionFinanciere
    {
        public int TransactionFinanciereId { get; set; }
        public decimal Montant { get; set; }
        // Other properties related to the financial transaction

        // Foreign key to the patient associated with the transaction
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }
    }
}
