using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cnml.NServiceBusSample.ClientUI.Pages;

public class OrderPlacedModel(
    IStatusService statusService)
    : PageModel
{
    [BindProperty(SupportsGet = true)]
    public required Guid Id { get; set; }

    public OrderStatus? Status { get; private set; }

    public async Task<ActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();
        Status = await statusService
            .GetOrderStatus(Id, cancellationToken)
            .ConfigureAwait(false);
        return Page();
    }
}
