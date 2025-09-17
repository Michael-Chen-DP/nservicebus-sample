using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.Orders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cnml.NServiceBusSample.Pages;

public class IndexModel(IOrderService orderService) : PageModel
{

    [BindProperty]
    public required OrderInfo Input { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return Page();
        var order = await orderService.PlaceOrderAsync(Input, cancellationToken);
        return RedirectToPage("/OrderPlaced", new { id = order.Id });
    }
}
