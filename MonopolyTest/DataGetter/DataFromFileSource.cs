using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MonopolyTest.DataGetter.Interface;
using MonopolyTest.Models;

namespace MonopolyTest.DataGetter
{
    public class DataFromFileSource : IDataSource
    {
        private readonly string filePath;

        public DataFromFileSource(string filePath)
        {
            this.filePath = filePath;
        }

        public List<Wallet> GetWallets()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл не найден: {filePath}");
                return new List<Wallet>();
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var wallets = JsonSerializer.Deserialize<List<WalletDTO>>(json, options);

                var result = new List<Wallet>();
                foreach (var w in wallets)
                {
                    var wallet = new Wallet(w.Name, w.Currency, w.InitialBalance);
                    foreach (var t in w.Transactions)
                    {
                        var transaction = new Transaction(t.Date, t.Amount, (TransactionType)t.Type, t.Description);
                        wallet.AddTransaction(transaction);
                    }
                    result.Add(wallet);
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
                return new List<Wallet>();
            }
        }

        private class WalletDTO
        {
            public string Name { get; set; }
            public string Currency { get; set; }
            public decimal InitialBalance { get; set; }
            public List<TransactionDTO> Transactions { get; set; }
        }

        private class TransactionDTO
        {
            public DateTime Date { get; set; }
            public decimal Amount { get; set; }
            public int Type { get; set; }
            public string Description { get; set; }
        }
    }
}
