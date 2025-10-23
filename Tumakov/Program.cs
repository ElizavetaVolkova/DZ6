using BankAccount;
using System;

namespace Tumakov
{
    public class BankAccount
    {
        // Закрытые поля
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;
        private static int accountCounter = 0;//статическая переменная для генерации уникального номера счета
        public BankAccount(string accountNumber, decimal balance, AccountType accountType)// Конструктор из упражнения 7.1
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
            this.accountType = accountType;
        }
        //новый конструктор для автогенерации номера счета
        public BankAccount(decimal balance, AccountType accountType)
        {
            this.accountNumber = GenerateAccountNumber();
            this.balance = balance;
            this.accountType = accountType;
        }
        //статический метод для увеличения счетчика
        public static void IncreaseCounter()
        {
            accountCounter++;
        }
        //метод для генерации уникального номера счета
        private string GenerateAccountNumber()
        {
            accountCounter++;
            return $"{accountCounter:0000000000}"; // 10-значный номер
        }
        //метод для снятия средств
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Со счета снято {amount} \nНовый баланс: {balance}");
                return true;
            }
            else
            {
                Console.WriteLine($"Недостаточно средств на счете для снятия \nТекущий баланс: {balance}");
                return false;
            }
        }
        //метод для пополнения
        public void AddMoney(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"На счет внесено {amount} \nНовый баланс: {balance}");
            }
            else
            {
                Console.WriteLine("Сумма пополнения должна быть положительной");
            }
        }
        //методы для доступа к данным - чтение
        public string GetAccountNumber()
        {
            return accountNumber;
        }
        public decimal GetBalance()
        {
            return balance;
        }
        public AccountType GetAccountType()
        {
            return accountType;
        }
        //методы для доступа к данным - заполнение
        public void SetAccountNumber(string accountNumber)
        {
            this.accountNumber = accountNumber;
        }
        public void SetBalance(decimal balance)
        {
            this.balance = balance;
        }
        public void SetAccountType(AccountType accountType)
        {
            this.accountType = accountType;
        }
        public void PrintAccountInfo() //метод для вывода информации
        {
            Console.WriteLine("\n===ИНФОРМАЦИЯ О БАНКОВСКОМ СЧЁТЕ===");
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance}");
            Console.WriteLine($"Тип счета: {accountType}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========Упражнение 7.1==========");
            BankAccount account = new BankAccount("5625528452", 15000.50m, AccountType.Текущий); // Создание объекта класса BankAccount
            account.PrintAccountInfo();

            Console.WriteLine("\n==========Упражнение 7.2==========");
            BankAccount autoAccount1 = new BankAccount(25000.50m, AccountType.Текущий);// Создание счетов с автогенерацией номеров
            autoAccount1.PrintAccountInfo();

            Console.WriteLine("\n==========Упражнение 7.3==========");//тесты
            BankAccount testAccount = new BankAccount("1234567890", 10000m, AccountType.Текущий);
            testAccount.PrintAccountInfo();
            //тест снятия
            Console.WriteLine("---Операция снятия---");
            testAccount.Withdraw(3000m); //успешно
            testAccount.Withdraw(1400000m); //неудачно (недостаточно средств)
            testAccount.Withdraw(-500m); //неудачно (отрицательная сумма)
            //тест пополнения
            Console.WriteLine("---Операция пополнения---");
            testAccount.AddMoney(5000m);  //успешно
            testAccount.AddMoney(-134598m); //неудачно (отрицательная сумма)
            //итог
            Console.WriteLine("---Финальное состояние счета---");
            testAccount.PrintAccountInfo();
        }
    }
}