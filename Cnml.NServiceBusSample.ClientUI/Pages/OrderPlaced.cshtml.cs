using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cnml.NServiceBusSample.ClientUI.Pages;

public class OrderPlacedModel(
    IOrderService orderService)
    : PageModel
{
    [BindProperty(SupportsGet = true)]
    public required Guid Id { get; set; }

    public Order Order { get; private set; } = default!;

    public async Task<ActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();
        if (await orderService
            .GetOrderAsync(Id, cancellationToken)
            .ConfigureAwait(false)
            is not { } order)
        {
            return NotFound();
        }

        Order = order;
        return Page();
    }
}
