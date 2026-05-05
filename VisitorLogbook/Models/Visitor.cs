using System.ComponentModel.DataAnnotations;

namespace VisitorLogbook.Models
{
    public class Visitor
    {
        // [Required] makes sure the user doesn't submit a blank form!
        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string ReasonForVisit { get; set; } = "";
    }
}