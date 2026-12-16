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

        static void ShowHall()
        {
            Console.WriteLine("\n--- Зал ---");
            for (int i = 0; i < seats.Count; i++)
            {
                string status = seats[i] ?? "Свободно";
                Console.WriteLine($"Место {i + 1}: {status}");
            }
        }

        static void StartSession()
        {
            Console.Write("Номер места (1-5): ");
            if (!int.TryParse(Console.ReadLine(), out int seatNum) || seatNum < 1 || seatNum > 5)
            {
                Console.WriteLine("Неверный номер места.");
                return;
            }

            if (seats[seatNum - 1] != null)
            {
                Console.WriteLine("Место уже занято.");
                return;
            }

            Console.Write("Ник игрока: ");
            string? nick = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nick))
            {
                Console.WriteLine("Ник не может быть пустым.");
                return;
            }

            for (int i = 0; i < seats.Count; i++)
            {
                if (seats[i]?.Equals(nick, StringComparison.OrdinalIgnoreCase) == true)
                {
                    Console.WriteLine($"Игрок '{nick}' уже занимает место {i + 1}.");
                    return;
                }
            }

            seats[seatNum - 1] = nick;
            Console.WriteLine($"Игрок '{nick}' занял место {seatNum}.");
        }

        static void FinishSession() { Console.WriteLine("Завершение сеанса пока не реализовано."); }
        static void ShowReport() { Console.WriteLine("Отчёт пока не реализован."); }
    }
}