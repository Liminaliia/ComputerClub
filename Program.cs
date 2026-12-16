namespace ComputerClub
{
    class Program
    {
        static List<string?> seats = new() { null, null, null, null, null };
        static List<DateTime?> sessionStarts = new() { null, null, null, null, null }; // ← ИСПРАВЛЕНО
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
            sessionStarts[seatNum - 1] = DateTime.Now;
            Console.WriteLine($"Игрок '{nick}' занял место {seatNum}.");
        }

        static void FinishSession()
        {
            Console.Write("Номер места (1-5): ");
            if (!int.TryParse(Console.ReadLine(), out int seatNum) || seatNum < 1 || seatNum > 5)
            {
                Console.WriteLine("Неверный номер места.");
                return;
            }

            if (seats[seatNum - 1] == null)
            {
                Console.WriteLine("Место свободно, сеанс не начат.");
                return;
            }

            Console.Write("Длительность в минутах: ");
            if (!int.TryParse(Console.ReadLine(), out int minutes) || minutes <= 0)
            {
                Console.WriteLine("Длительность должна быть целым числом больше нуля. Сеанс остаётся открытым.");
                return;
            }

            // Было: int payment = minutes * 2;
            // Стало:
            int payment = (int)Math.Ceiling(minutes / 15.0) * 30;
            Console.WriteLine($"Сумма к оплате: {payment} ₽");

            totalRevenue += payment;
            completedSessions++;
            seats[seatNum - 1] = null;
            sessionStarts[seatNum - 1] = null;
            Console.WriteLine($"Место {seatNum} освобождено.");
        }

        static void ShowReport()
        {
            static void ShowReport()
            {
                int free = seats.Count(s => s == null);
                int occupied = seats.Count - free;
                Console.WriteLine("\n--- Отчёт за смену ---");
                Console.WriteLine($"Свободных мест: {free}");
                Console.WriteLine($"Занятых мест: {occupied}");
                Console.WriteLine($"Завершённых сеансов: {completedSessions}");
                Console.WriteLine($"Выручка: {totalRevenue} ₽");
            }
        }
    }
}