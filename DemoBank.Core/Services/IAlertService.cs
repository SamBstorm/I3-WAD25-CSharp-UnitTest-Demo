using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBank.Core.Services
{
    public interface IAlertService
    {
        public void NotifySuspiciousActivity(string message);
    }
}
