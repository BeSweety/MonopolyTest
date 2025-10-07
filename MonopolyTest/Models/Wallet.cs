using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonopolyTest.Models
{
    public class Wallet
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Currency { get; set; }

        //В случае с денежными операциями целессобразнее создать отдельный класс Money,
        //в котором для валют следует описать число знаков после запятой
        //(для некоторых валют число знаков > 2), но поскольку это тестовое задание обойдёмся decimal...
        private decimal _initialBalance;
        public decimal InitialBalance
        {
            get { return _initialBalance; }
            set { _initialBalance = Math.Round(value, 2, MidpointRounding.ToZero); }
        }
        private List<Transaction> transactions = new List<Transaction>();
        public IReadOnlyList<Transaction> Transactions => transactions.AsReadOnly();

        public Wallet(string name, string currency, decimal initialBalance)
        {
            Name = name;
            Currency = currency;
            if (initialBalance < 0)
                InitialBalance = 0;
            InitialBalance = initialBalance;
        }

        public decimal CurrentBalance 
        {
            get 
            { 
                var sumIncome = transactions.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount);
                var sumExpense = transactions.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount);
                return Math.Round(InitialBalance + sumIncome - sumExpense, 2, MidpointRounding.ToZero);
            }
        }

        public bool AddTransaction(Transaction transaction)
        {
            if (transaction.Type == TransactionType.Expense && transaction.Amount > CurrentBalance)
            {
                Console.WriteLine("Нельзя добавить транзакцию, нехватка баланса кошелька");
                return false;
            }

            transactions.Add(transaction);
            return true;
        }

        public decimal MonthlyIncome(int year, int month)
        {
            return transactions.Where(x => x.Date.Year == year && x.Date.Month == month).Sum(x => x.Amount);
        }
    }
}
