using Ticket4.Models.Common;

namespace Ticket4.Models
{
    public class Branch: BaseEntity
    {
        public string Name { get; set; }

        public List<Employee> Employees { get; set; }
    }
}
