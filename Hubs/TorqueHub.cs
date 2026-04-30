using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;


namespace GRAFTECH.Hubs
{
    public class TorqueHub : Hub
    {
        public void SendTorque(double value)
        {
            Clients.All.receiveTorque(value);
        }
    }
}