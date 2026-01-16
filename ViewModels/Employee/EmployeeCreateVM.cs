using System.ComponentModel.DataAnnotations;

namespace Ticket4.ViewModels.Employee
{
  
        public class EmployeeCreateVM
    {
        [Required, MaxLength(256)]
        public string Name { get; set; }


        [Required]
        public IFormFile ImageFile { get; set; }

        [Required]
        public int BranchId { get; set; }
    }

}
