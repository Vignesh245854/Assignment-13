namespace TemperatureEventApp
{

    public delegate void TemperatureAlert(string message);
    internal class Program
    {

        static void Main(string[] args)
        {
            TemperatureMonitor monitor = new TemperatureMonitor();

            // Subscribe to event
            monitor.CriticalTemperatureReached += ShowAlert;

            Console.WriteLine("Enter temperature values (type -999 to exit)");

            while (true)
            {
                Console.Write("Enter Temperature: ");
                int temp = int.Parse(Console.ReadLine());

                if (temp == -999)
                    break;

                monitor.Temperature = temp;
            }

            Console.ReadLine();
        }

        // Event Handler
        static void ShowAlert(string msg)
        {
            Console.WriteLine(msg);
        }
    }




    class TemperatureMonitor
    {
        public event TemperatureAlert CriticalTemperatureReached;

        private int temperature;

        public int Temperature
        {
            get { return temperature; }
            set
            {
                temperature = value;
                Console.WriteLine("Current Temperature: " + temperature);

                if (temperature > 100 || temperature < 0)
                {
                    // Raise Event
                    CriticalTemperatureReached?.Invoke("⚠ Critical temperature reached!");
                }
            }
        }
    }

}