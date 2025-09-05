namespace ConsoleApp76
{
    using System.Timers;
    internal class Program
    {
        private static Timer _timer;
        public static void TimerMethod(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine("Метод вызван!");
        }


        static void Main(string[] args)
        {
            _timer = new Timer(5000);
            _timer.Elapsed += TimerMethod;
            _timer.AutoReset = true;
            _timer.Enabled = true;


            Console.WriteLine("Таймер запущен. Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
