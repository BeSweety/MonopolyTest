using MonopolyTest.DataGetter;
using MonopolyTest.DataGetter.Interface;
using MonopolyTest.Models;

namespace MonopolyTest 
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            List<Wallet> wallets = GetData();
            while (!exit)
            {
                Console.WriteLine("Введите месяц, за который требуется отчетность");
                int year = 0;
                while (year > 2025 || year < 1)
                {
                    year = CheckIntInRange("Введите год", 1, 2025, "Некорректный год, введите число в промежутке от 1 до 2025");
                }
                int month = 0;
                while (month > 12 || month < 1)
                {
                    month = CheckIntInRange("Введите месяц", 1, 12, "Некорректный месяц, введите число в промежутке от 1 до 12");
                }

                ShowWalletsDataByMonth(wallets, year, month);

                ShowTop3ExpensesByMonth(wallets, year, month);

                Console.WriteLine("Хотите выбрать другой период? (Y/N)");
                var answer = Console.ReadLine();
                answer = answer?.Trim().ToUpper();
                if (answer == "N")
                    exit = true;
            }
        }

        public static List<Wallet> GetData()
        {
            IDataSource dataSource = new GenerateDataSource();
            Console.WriteLine("Введите источник данных: G - Генерация приложением (по умолчанию), F - выгрузка из файла, E - самостоятельный ввод");
            string choice = Console.ReadLine();
            choice = choice?.Trim().ToUpper();
            switch (choice)
            {
                case "F":
                    string filePath = "DataSource.json";
                    Console.WriteLine("Введите путь к файлу json. По умолчанию используется файл DataSource.json в корне проекта");
                    var userFilePath = Console.ReadLine();

                    if (File.Exists(userFilePath))
                        filePath = userFilePath;
                    else
                        if (filePath != "")
                            Console.WriteLine("Ваш путь был некорректен, поэтому будет использован путь по умолчанию");

                    dataSource = new DataFromFileSource(filePath);
                    break;
                case "E":
                    dataSource = new ManualDataSource();
                    break;
            }

            return dataSource.GetWallets();
        }

        public static void ShowWalletsDataByMonth(List<Wallet> wallets, int year, int month)
        {
            foreach (var wallet in wallets)
            {
                var transactionsForMonth = wallet.Transactions
                    .Where(t => t.Date.Year == year && t.Date.Month == month)
                    .ToList();

                if (transactionsForMonth.Count == 0)
                {
                    Console.WriteLine($"Кошелек {wallet.Name} ({wallet.Currency}) - транзакций за {year}-{month:00} нет.");
                    Console.WriteLine();
                    continue;
                }

                Console.WriteLine($"Кошелек: {wallet.Name} ({wallet.Currency})");

                var groups = transactionsForMonth
                    .GroupBy(t => t.Type)
                    .Select(g => new
                    {
                        Type = g.Key,
                        TotalAmount = g.Sum(t => t.Amount),
                        Transactions = g.OrderBy(t => t.Date).ToList()
                    })
                    .OrderByDescending(g => g.TotalAmount);

                foreach (var group in groups)
                {
                    Console.WriteLine($"  Тип: {group.Type}, Сумма: {group.TotalAmount:F2}");
                    foreach (var transaction in group.Transactions)
                    {
                        Console.WriteLine($"    {transaction.Date:yyyy-MM-dd}  {transaction.Amount:F2}  {transaction.Description}");
                    }
                    Console.WriteLine();
                }
            }
        }

        public static void ShowTop3ExpensesByMonth(List<Wallet> wallets, int year, int month)
        {
            foreach (var wallet in wallets)
            {
                var top3Expenses = wallet.Transactions
                    .Where(t => t.Date.Year == year && t.Date.Month == month && t.Type == TransactionType.Expense)
                    .OrderByDescending(t => t.Amount)
                    .Take(3)
                    .ToList();

                if (top3Expenses.Count == 0)
                {
                    Console.WriteLine($"Кошелек {wallet.Name} ({wallet.Currency}) - трат за {year}-{month:00} нет.");
                    Console.WriteLine();
                    continue;
                }

                Console.WriteLine($"Кошелек: {wallet.Name} ({wallet.Currency}) - 3 самых больших траты за {year}-{month:00}:");
                foreach (var tx in top3Expenses)
                {
                    Console.WriteLine($"  {tx.Date:yyyy-MM-dd}  {tx.Amount:F2}  {tx.Description}");
                }
                Console.WriteLine();
            }
        }



        private static int CheckIntInRange(string prompt, int min, int max, string errMsg)
        {
            int value;
            while (true)
            {
                Console.WriteLine(prompt);
                if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;
                Console.WriteLine(errMsg);
            }
        }
    }
}