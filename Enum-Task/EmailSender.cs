using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum_Task
{
    internal class EmailSender: MessageSender
    {
        public override void SendMessage()
        {
            Console.WriteLine("Email ile gonderildi");
        }
    }
}
