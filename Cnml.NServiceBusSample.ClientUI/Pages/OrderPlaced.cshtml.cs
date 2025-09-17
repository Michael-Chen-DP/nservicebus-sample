using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cnml.NServiceBusSample.ClientUI.Pages;

public class OrderPlacedModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public required Guid Id { get; set; }
}
