using System;
using System.Collections.Generic;
using MonopolyTest.DataGetter.Interface;
using MonopolyTest.Models;

namespace MonopolyTest.DataGetter
{
    public class ManualDataSource : IDataSource
    {
        public List<Wallet> GetWallets()
        {
            List<Wallet> wallets = new List<Wallet>();
            Wallet currentWallet = null;

            Console.WriteLine("Введите команды (wallet - создать кошелек, transaction - добавить транзакцию, exit - выход):");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Пожалуйста, введите команду.");
                    continue;
                }

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Выход из режима ручного ввода.");
                    break;
                }
                else if (input.Equals("wallet", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Создаем новый кошелек:");

                    Console.Write("Имя кошелька: ");
                    string name = Console.ReadLine();

                    Console.Write("Код валюты (например, RUB, USD): ");
                    string currency = Console.ReadLine();

                    Console.Write("Начальный баланс: ");
                    decimal initialBalance;
                    while (!decimal.TryParse(Console.ReadLine(), out initialBalance))
                    {
                        Console.Write("Некорректное число. Введите баланс еще раз: ");
                    }

                    currentWallet = new Wallet(name, currency, initialBalance);
                    wallets.Add(currentWallet);
                    Console.WriteLine($"Кошелек '{name}' создан. Теперь можно добавлять транзакции командой 'transaction'.");
                }
                else if (input.Equals("transaction", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentWallet == null)
                    {
                        Console.WriteLine("Сначала создайте кошелек командой 'wallet'.");
                        continue;
                    }

                    Console.WriteLine($"Добавляем транзакцию к кошельку '{currentWallet.Name}':");

                    DateTime date;
                    Console.Write("Дата (yyyy-MM-dd): ");
                    while (!DateTime.TryParse(Console.ReadLine(), out date))
                    {
                        Console.Write("Некорректная дата. Введите снова (yyyy-MM-dd): ");
                    }

                    Console.Write("Сумма: ");
                    decimal amount;
                    while (!decimal.TryParse(Console.ReadLine(), out amount))
                    {
                        Console.Write("Некорректное число. Введите сумму еще раз: ");
                    }

                    Console.Write("Тип (Income/Expense): ");
                    TransactionType type;
                    while (true)
                    {
                        string tStr = Console.ReadLine().Trim().ToLower();
                        if (tStr == "income")
                        {
                            type = TransactionType.Income;
                            break;
                        }
                        else if (tStr == "expense")
                        {
                            type = TransactionType.Expense;
                            break;
                        }
                        else
                        {
                            Console.Write("Некорректный тип. Введите 'Income' или 'Expense': ");
                        }
                    }

                    Console.Write("Описание: ");
                    string desc = Console.ReadLine();

                    Transaction transaction = new Transaction(date, amount, type, desc);
                    if (currentWallet.AddTransaction(transaction) == true)
                        Console.WriteLine("Транзакция добавлена.");
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Используйте 'wallet', 'transaction' или 'exit'.");
                }
            }

            return wallets;
        }
    }
}
