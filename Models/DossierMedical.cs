using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations.Schema;

namespace G_cabinetMedical.Models
{
    [Authorize]
    public class DossierMedical
    {
        public int DossierMedicalId { get; set; }
        // Other properties related to the medical record

        // Foreign key to the patient associated with the medical record
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }
        [NotMapped] // This attribute is used to indicate that this property is not mapped to a database column
        public IFormFile? UploadedFile { get; set; }
        public string? FilePath { get; set; }
    }
}
