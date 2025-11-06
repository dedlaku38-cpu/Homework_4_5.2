using System;
using System.Text;

namespace ConsoleAppProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Актуальні курси (можна змінити тут)
            decimal usd = 42.0671m;
            decimal eur = 48.3351m;

            // Створення конвертера
            Converter converter = new Converter(usd, eur);

            Console.WriteLine($"Курси встановлено: 1 USD = {usd} UAH, 1 EUR = {eur} UAH");

            // Головний цикл
            while (true)
            {
                Console.WriteLine("\nОберіть операцію:");
                Console.WriteLine("1. Конвертувати UAH в USD");
                Console.WriteLine("2. Конвертувати UAH в EUR");
                Console.WriteLine("3. Конвертувати USD в UAH");
                Console.WriteLine("4. Конвертувати EUR в UAH");
                Console.WriteLine("5. Конвертувати USD в EUR");
                Console.WriteLine("6. Конвертувати EUR в USD");
                Console.WriteLine("7. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                decimal amount;
                decimal result;

                switch (choice)
                {
                    case "1":
                        amount = GetDecimalInput("Введіть суму в UAH: ");
                        result = converter.ConvertUahToUsd(amount);
                        Console.WriteLine($"Результат: {result:F2} USD");
                        break;
                    case "2":
                        amount = GetDecimalInput("Введіть суму в UAH: ");
                        result = converter.ConvertUahToEur(amount);
                        Console.WriteLine($"Результат: {result:F2} EUR");
                        break;
                    case "3":
                        amount = GetDecimalInput("Введіть суму в USD: ");
                        result = converter.ConvertUsdToUah(amount);
                        Console.WriteLine($"Результат: {result:F2} UAH");
                        break;
                    case "4":
                        amount = GetDecimalInput("Введіть суму в EUR: ");
                        result = converter.ConvertEurToUah(amount);
                        Console.WriteLine($"Результат: {result:F2} UAH");
                        break;
                    case "5":
                        amount = GetDecimalInput("Введіть суму в USD: ");
                        result = converter.ConvertUsdToEur(amount);
                        Console.WriteLine($"Результат: {result:F2} EUR");
                        break;
                    case "6":
                        amount = GetDecimalInput("Введіть суму в EUR: ");
                        result = converter.ConvertEurToUsd(amount);
                        Console.WriteLine($"Результат: {result:F2} USD");
                        break;
                    case "7":
                        return; // Вихід з програми
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        // Допоміжна функція для отримання числа від користувача
        private static decimal GetDecimalInput(string prompt)
        {
            decimal value;
            Console.Write(prompt);

            // Перевірка вводу
            while (!decimal.TryParse(Console.ReadLine(), out value) || value <= 0)
            {
                Console.WriteLine("Невірний ввід. Введіть додатне число (напр. 39,5).");
                Console.Write(prompt);
            }
            return value;
        }
    }
}