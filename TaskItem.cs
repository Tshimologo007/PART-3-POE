using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyber_security_GUI
{
    internal class TaskItem
    {
        public string Title {  get; set; }
        public string Description { get; set; }
        public string ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsNotified { get; set; }
    }

}
