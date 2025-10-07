using MonopolyTest.DataGetter.Interface;
using MonopolyTest.Models;

namespace MonopolyTest.DataGetter
{
    public class GenerateDataSource : IDataSource
    {
        public List<Wallet> GetWallets()
        {
            var wallets = new List<Wallet>
            {
                new Wallet("Основной кошелек", "RUB", 1500m),
                new Wallet("Доллары США", "USD", 300m),
                new Wallet("Евро", "EUR", 500m),
                new Wallet("Криптовалюта BTC", "BTC", 0.05m),
                new Wallet("Тревел кошелек", "CNY", 2000m)
            };

            wallets[0].AddTransaction(new Transaction(DateTime.Now.AddDays(-10), 1000.00m, TransactionType.Income, "Зарплата"));
            wallets[0].AddTransaction(new Transaction(DateTime.Now.AddDays(-9), 50.75m, TransactionType.Expense, "Покупка продуктов"));
            wallets[0].AddTransaction(new Transaction(DateTime.Now.AddDays(-7), 120.00m, TransactionType.Expense, "Оплата интернета"));
            wallets[0].AddTransaction(new Transaction(DateTime.Now.AddDays(-5), 200.00m, TransactionType.Income, "Фриланс проект"));
            wallets[0].AddTransaction(new Transaction(DateTime.Now.AddDays(-2), 70.00m, TransactionType.Expense, "Поход в кафе"));

            wallets[1].AddTransaction(new Transaction(DateTime.Now.AddDays(-20), 500.00m, TransactionType.Income, "Подарок"));
            wallets[1].AddTransaction(new Transaction(DateTime.Now.AddDays(-18), 100.00m, TransactionType.Expense, "Покупка техники"));
            wallets[1].AddTransaction(new Transaction(DateTime.Now.AddDays(-15), 50.00m, TransactionType.Expense, "Покупка книг"));
            wallets[1].AddTransaction(new Transaction(DateTime.Now.AddDays(-10), 200.00m, TransactionType.Income, "Продажа акций"));

            wallets[2].AddTransaction(new Transaction(DateTime.Now.AddDays(-30), 800.00m, TransactionType.Income, "Оплата аренды"));
            wallets[2].AddTransaction(new Transaction(DateTime.Now.AddDays(-25), 100.00m, TransactionType.Expense, "Ремонт квартиры"));
            wallets[2].AddTransaction(new Transaction(DateTime.Now.AddDays(-20), 150.00m, TransactionType.Expense, "Путешествие"));
            wallets[2].AddTransaction(new Transaction(DateTime.Now.AddDays(-15), 300.00m, TransactionType.Income, "Продажа мебели"));

            wallets[3].AddTransaction(new Transaction(DateTime.Now.AddDays(-40), 0.01m, TransactionType.Income, "Купля BTC"));
            wallets[3].AddTransaction(new Transaction(DateTime.Now.AddDays(-35), 0.002m, TransactionType.Expense, "Перевод на кошелек"));
            wallets[3].AddTransaction(new Transaction(DateTime.Now.AddDays(-30), 0.005m, TransactionType.Income, "Вознаграждение майнинга"));
            wallets[3].AddTransaction(new Transaction(DateTime.Now.AddDays(-10), 0.003m, TransactionType.Expense, "Покупка товаров"));

            wallets[4].AddTransaction(new Transaction(DateTime.Now.AddDays(-50), 1500.00m, TransactionType.Income, "Перевод с основного счета"));
            wallets[4].AddTransaction(new Transaction(DateTime.Now.AddDays(-45), 300.00m, TransactionType.Expense, "Отель"));
            wallets[4].AddTransaction(new Transaction(DateTime.Now.AddDays(-40), 120.00m, TransactionType.Expense, "Экскурсия"));
            wallets[4].AddTransaction(new Transaction(DateTime.Now.AddDays(-35), 100.00m, TransactionType.Income, "Возврат средств"));
            wallets[4].AddTransaction(new Transaction(DateTime.Now.AddDays(-20), 200.00m, TransactionType.Expense, "Транспорт"));

            return wallets;
        }
    }
}
