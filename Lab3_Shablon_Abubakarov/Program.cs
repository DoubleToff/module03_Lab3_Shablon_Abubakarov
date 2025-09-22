using System;
using System.Collections.Generic;

namespace SolidPrinciplesDemo
{
    // SRP 
    public class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }

    public class Invoice
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public double TaxRate { get; set; }
    }

    public class InvoiceCalculator
    {
        public double CalculateTotal(Invoice invoice)
        {
            double subTotal = 0;
            foreach (var item in invoice.Items)
            {
                subTotal += item.Price;
            }
            return subTotal + (subTotal * invoice.TaxRate);
        }
    }

    public class InvoiceRepository
    {
        public void SaveToDatabase(Invoice invoice)
        {
            Console.WriteLine($"Счет {invoice.Id} сохранен в БД.");
        }
    }

    // OCP
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double amount);
    }

    public class RegularDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount;
    }

    public class SilverDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.9;
    }

    public class GoldDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.8;
    }

    public class PlatinumDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.7;
    }

    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _strategy;

        public DiscountCalculator(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public double Calculate(double amount)
        {
            return _strategy.ApplyDiscount(amount);
        }
    }

    // ISP 
    public interface IWork
    {
        void Work();
    }

    public interface IEat
    {
        void Eat();
    }

    public interface ISleep
    {
        void Sleep();
    }

    public class HumanWorker : IWork, IEat, ISleep
    {
        public void Work() => Console.WriteLine("Человек работает.");
        public void Eat() => Console.WriteLine("Человек ест.");
        public void Sleep() => Console.WriteLine("Человек спит.");
    }

    public class RobotWorker : IWork
    {
        public void Work() => Console.WriteLine("Робот работает.");
    }

    // DIP 
    public interface IMessageService
    {
        void SendMessage(string message);
    }

    public class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка Email: {message}");
        }
    }

    public class SmsService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка SMS: {message}");
        }
    }

    public class Notification
    {
        private readonly IMessageService _messageService;

        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Send(string message)
        {
            _messageService.SendMessage(message);
        }
    }

    // Main 
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SRP ===");
            var invoice = new Invoice { Id = 1, TaxRate = 0.2 };
            invoice.Items.Add(new Item { Name = "Товар 1", Price = 100 });
            invoice.Items.Add(new Item { Name = "Товар 2", Price = 200 });

            var calculator = new InvoiceCalculator();
            double total = calculator.CalculateTotal(invoice);
            Console.WriteLine($"Итого с налогом: {total}");

            var repository = new InvoiceRepository();
            repository.SaveToDatabase(invoice);

            Console.WriteLine("\n=== OCP ===");
            var discountCalc = new DiscountCalculator(new GoldDiscount());
            Console.WriteLine($"Gold клиент платит: {discountCalc.Calculate(1000)}");

            discountCalc = new DiscountCalculator(new PlatinumDiscount());
            Console.WriteLine($"Platinum клиент платит: {discountCalc.Calculate(1000)}");

            Console.WriteLine("\n=== ISP ===");
            IWork human = new HumanWorker();
            human.Work();
            ((IEat)human).Eat();
            ((ISleep)human).Sleep();

            IWork robot = new RobotWorker();
            robot.Work();

            Console.WriteLine("\n=== DIP ===");
            Notification notification1 = new Notification(new EmailService());
            notification1.Send("Ваш заказ подтвержден.");

            Notification notification2 = new Notification(new SmsService());
            notification2.Send("Ваш заказ доставлен.");
        }
    }
}
