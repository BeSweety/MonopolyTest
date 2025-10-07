using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonopolyTest.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public class Transaction
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        private DateTime _date;
        public DateTime Date 
        { 
            get { return _date; } 
            set { _date = value.Date; } 
        }

        //В случае с денежными операциями целессобразнее создать отдельный класс Money,
        //в котором для валют следует описать число знаков после запятой
        //(для некоторых валют число знаков > 2), но поскольку это тестовое задание обойдёмся decimal...
        private decimal _amount;
        public decimal Amount
        { 
            get { return _amount; }
            set { _amount = Math.Round(value, 2, MidpointRounding.ToZero); }
        }
        public TransactionType Type { get; set; }
        public string Description { get; set; }

        public Transaction(DateTime date, decimal amount, TransactionType type, string description)
        {
            Date = date.Date;
            Amount = amount;
            Type = type;
            Description = description;
        }
    }
}
