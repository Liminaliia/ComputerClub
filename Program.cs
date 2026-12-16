namespace ComputerClub
{
    class Program
    {
        static List<string?> seats = new() { null, null, null, null, null };
        static int completedSessions = 0;
        static int totalRevenue = 0;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== Компьютерный клуб ===");
                Console.WriteLine("1. Показать зал");
                Console.WriteLine("2. Начать сеанс");
                Console.WriteLine("3. Завершить сеанс");
                Console.WriteLine("4. Отчёт за смену");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ShowHall(); break;
                    case "2": StartSession(); break;
                    case "3": FinishSession(); break;
                    case "4": ShowReport(); break;
                    case "0": return;
                    default: Console.WriteLine("Неизвестный пункт."); break;
                }
            }
        }

        static void ShowHall() { Console.WriteLine("Зал пока не реализован."); }
        static void StartSession() { Console.WriteLine("Начало сеанса пока не реализовано."); }
        static void FinishSession() { Console.WriteLine("Завершение сеанса пока не реализовано."); }
        static void ShowReport() { Console.WriteLine("Отчёт пока не реализован."); }
    }
}