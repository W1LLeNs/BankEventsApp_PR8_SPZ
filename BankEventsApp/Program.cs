using BankEventsApp;
using System;

namespace BankEventsApp
{
    //оголошено тип делегату для подій
    public delegate void AccountHandler(double currentBalance);

    public class BankAccount
    {
        // Приватне поле для збереження балансу
        private double _balance;

        // Події шо спрацьовують при поповненні та знятті коштів
        public event AccountHandler BalanceChangedDeposit;
        public event AccountHandler BalanceChangedWithdraw;

        // Конструктор для ініціалізації початкового балансу
        public BankAccount(double initialBalance)
        {
            _balance = initialBalance;
        }

        // Метод поповнння рахунку
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;

                // Якщо на подію хтось підписаний  викликаємо її та передаємо новий баланс
                if (BalanceChangedDeposit != null)
                {
                    BalanceChangedDeposit(_balance);
                }
            }
        }

        // Метод зняття коштів
        public void Withdraw(double amount)
        {
            if (amount > 0 && _balance >= amount)
            {
                _balance -= amount;

                // Викликаємо подію зняття коштів
                if (BalanceChangedWithdraw != null)
                {
                    BalanceChangedWithdraw(_balance);
                }
            }
            else
            {
                Console.WriteLine("Помилка: Недостатньо коштів або невірна сума!");
            }
        }
    }
}

// клас монітора
public class AccountMonitor
{
    public void OnBalanceChanged(double currentBalance)
    {
        Console.WriteLine($"[МОНІТОР] Баланс рахунку змінився! Поточний стан: {currentBalance} грн.");
    }
}

// Головний клас програми що шукає компілятор
internal class Program
{
    static void Main(string[] args)
    {
        // кодування укр літ
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Старт симуляції банківського рахунку ===\n");

        //  Створюємо рахунок 
        BankAccount account = new BankAccount(1000);
        AccountMonitor monitor = new AccountMonitor();

        // підпис метод монітора на ОБИДВІ події
        account.BalanceChangedDeposit += monitor.OnBalanceChanged;
        account.BalanceChangedWithdraw += monitor.OnBalanceChanged;

        //  Перевірка 1: Поповнення
        Console.WriteLine("Робимо депозит на 500 грн...");
        account.Deposit(500); // Має стати 1500 грн

        //  Перевірка 2: Зняття коштів
        Console.WriteLine("\nЗнімаємо 300 грн...");
        account.Withdraw(300); // 1200 грн

        // Перевірка 3: Спроба зняти більше, ніж є на рахунку
        Console.WriteLine("\nСпроба зняти забагато коштів (2000 грн)...");
        account.Withdraw(2000);//виведеться повідомлення про помилку

        Console.ReadLine();
    }
}