
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;


namespace SignalRChat.Hubs
{
    public class ChatHub : Hub
    {
        private IHubContext<ChatHub> _context;

        public ChatHub(IHubContext<ChatHub> hubContext)
        {
            _context = hubContext;
        }

        public async Task SendMessage(string message)
        {
            await _context.Clients.All.SendAsync("ReceiveMessage", message);
            //await Clients.All.SendAsync("ReceiveMessage",  message);
        }

        /*public void SendMessage(string message)
        {
            IConnectionManager connectionManager = AspNetHost.DependencyResolver.Resolve<IConnectionManager>();
            dynamic clients = connectionManager.GetClients<MyHub>();
            clients.addMessage(message);
        }*/
    }
}