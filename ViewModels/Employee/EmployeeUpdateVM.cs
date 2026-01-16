using System.ComponentModel.DataAnnotations;

namespace Ticket4.ViewModels.Employee
{
    public class EmployeeUpdateVM
    {
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string Name { get; set; }


        public IFormFile? ImageFile { get; set; }

        [Required]
        public int BranchId { get; set; }
    }
}
