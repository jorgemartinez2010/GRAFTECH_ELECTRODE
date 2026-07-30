using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;


namespace GRAFTECH.Hubs
{
    public class TorqueHub : Hub
    {
        public override async Task OnConnected()
        {
            var linea = Context.QueryString["linea"];

            if (!string.IsNullOrEmpty(linea))
            {
                await Groups.Add(Context.ConnectionId, linea);
            }

            await base.OnConnected();
        }
        public async Task SendTorque(string linea, double value)
        {
            //Clients.All.receiveTorque(value);
            await Clients.Group(linea).receiveTorque(value);
        }

    }
}