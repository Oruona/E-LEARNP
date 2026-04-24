using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class StudentPhone
    {

        public int Id { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        public string OwnerType { get; set; }  // Father, Mother, Guardian…

        public int StudentId { get; set; }
        public Register_Student Student { get; set; }


    }
}
