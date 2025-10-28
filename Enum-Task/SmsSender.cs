using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum_Task
{
    internal class SmsSender:EmailSender
    {
        public override void SendMessage()
        {
            Console.WriteLine("Sms ile gonderildi");
        }
    }
}
