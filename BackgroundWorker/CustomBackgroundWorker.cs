using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace CustomLibrary
{
    public class CustomBackgroundWorker : BackgroundWorker
    {
        public CustomBackgroundWorker()
        {
            WorkerReportsProgress = true;
            WorkerSupportsCancellation = true;
        }

        protected override void OnDoWork(DoWorkEventArgs e)
        {
            base.OnDoWork(e);
            if (e.Argument is Action<object> userFunction)
            {
                userFunction.Invoke(e.Argument);
            }
        }
    }
}

