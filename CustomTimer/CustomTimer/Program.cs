using System;
using System.Threading;

namespace CustomTimer
{
    public class CustomTimer
    {
        private Timer _timer;
        private int _interval;
        private Action _timeElapsed;
        private Action<Exception> _onError;
        private bool _isRunning;

        public CustomTimer(int interval, Action timeElapsed, Action<Exception> onError)
        {
            _interval = interval;
            _timeElapsed = timeElapsed;
            _onError = onError;
            _isRunning = false;
        }

        public void Start()
        {
            if (_isRunning)
                return;

            _timer = new Timer(TimerCallback, null, 0, _interval);
            _isRunning = true;
        }

        public void Stop()
        {
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _isRunning = false;
        }

        private void TimerCallback(object state)
        {
            try
            {
                _timeElapsed?.Invoke();
            }
            catch (Exception ex)
            {
                _onError?.Invoke(ex);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the timer interval in milliseconds (e.g., 1000 for 1 second):");
            string input = Console.ReadLine();

            int interval;
            while (!int.TryParse(input, out interval) || interval <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive number for the interval:");
                input = Console.ReadLine();
            }

            Action timeElapsed = () => Console.WriteLine("Timer elapsed!");
            Action<Exception> onError = (ex) => Console.WriteLine($"Error: {ex.Message}");

            CustomTimer timer = new CustomTimer(interval, timeElapsed, onError);

            timer.Start();
            Console.WriteLine($"Timer started with an interval of {interval} milliseconds.");

            Thread.Sleep(5000);

            timer.Stop();
            Console.WriteLine("Timer stopped.");
        }
    }
}
