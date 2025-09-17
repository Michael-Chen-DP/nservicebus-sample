using Microsoft.AspNetCore.SignalR;

namespace Cnml.NServiceBusSample.ClientUI.SignalR;

public class OrderHub : Hub<IOrderClient>;
