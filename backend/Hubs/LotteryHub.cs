using Microsoft.AspNetCore.SignalR;

namespace VLottery.Api.Hubs;

public class LotteryHub : Hub
{
    public async Task StartDrawing()
    {
        await Clients.All.SendAsync("ReceiveStartCommand");
    }
}
