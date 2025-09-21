using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_API.Model
{
    [Table("EmployeeMaster")]
    public class Employee
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeId {get; set;}
        [Required, MaxLength(50)]
        public string FirstName  {get; set;}
        [Required]
        [MaxLength(50)]
        public string LastName   {get; set;}
        public string? EmailId    {get; set;}
        [Required, MinLength(10), MaxLength(10)]
        public string ContactNo  {get; set;}
        public string? City       {get; set;}
        public string? Address { get; set; }

    }
}
