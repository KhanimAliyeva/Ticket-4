using Ticket4.Models.Common;

namespace Ticket4.Models;

public class Employee:BaseEntity
{
    public string Name { get; set; }

    public string ImageUrl { get; set; }

    public Branch Branch { get; set; }

    public int BranchId { get; set; }
}
