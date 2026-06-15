using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
namespace KanbanServerConsole
{
    public class KanbanHub : Hub
    {
        public async Task SendUpdateSignal(int projectId)
        {
            await Clients.Others.SendAsync("ReceiveUpdateSignal", projectId);
        }
    }
}