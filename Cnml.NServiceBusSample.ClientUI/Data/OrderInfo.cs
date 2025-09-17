using System.ComponentModel.DataAnnotations;

namespace Cnml.NServiceBusSample.ClientUI.Data;

public class OrderInfo
{
    [Display(Name = "First name"), Required] public required string FirstName { get; set; }
    [Display(Name = "Last name"), Required] public required string LastName { get; set; }
    [Display(Name = "Item"), Required] public required string Item { get; set; }
}
