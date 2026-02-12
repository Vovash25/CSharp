using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace CustomLibrary
{
    public class CustomTimer
    {
        private Timer _timer;
        public event Action OnTick;

        public CustomTimer(double interval)
        {
            _timer = new Timer(interval);
            _timer.Elapsed += (sender, args) => OnTick?.Invoke();
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

    }
}

