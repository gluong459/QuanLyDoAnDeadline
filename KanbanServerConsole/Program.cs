using KanbanServerConsole;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5000");
builder.Services.AddSignalR();
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => { policy.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowCredentials(); });
});
var app = builder.Build();
app.UseCors();
app.MapHub<KanbanHub>("/kanbanhub");
Task.Run(async () => {
    using var udpClient = new UdpClient();
    udpClient.EnableBroadcast = true;
    var endpoint = new IPEndPoint(IPAddress.Broadcast, 8888);
    var message = Encoding.UTF8.GetBytes("KANBAN_SERVER_HERE");

    while (true)
    {
        try { await udpClient.SendAsync(message, message.Length, endpoint); } catch { }
        await Task.Delay(2000);
    }
});
System.Console.WriteLine("============= MAY CHU KANBAN ĐANG HOAT DONG =============");
System.Console.WriteLine("- Server SignalR chay tai cong 5000");
System.Console.WriteLine("- He thong do tim (Auto-Discovery) dang phat o cong 8888...");
System.Console.WriteLine("=========================================================");
app.Run();