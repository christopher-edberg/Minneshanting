using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3
{
    internal class LogList
    {
        private List<string> _logMessages;

        public List<string> LogMessages
        {
            get { return _logMessages; }
        }
        public LogList()
        {
            _logMessages = new List<string>();
        }


        // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
        
    }
}
