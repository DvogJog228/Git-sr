// version 1.0.0
using System;

class App {
    static void Main() {
        Console.WriteLine("Калькулятор v2.0-FINAL");

        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Выберите операцию (+, -, *): ");
        string op = Console.ReadLine();

        switch (op) {
            case "+":
                Console.WriteLine($"Сумма: {Add(a, b)}");
                break;
            case "-":
                Console.WriteLine($"Разность: {Subtract(a, b)}");
                break;
            case "*":
                Console.WriteLine($"Произведение: {Multiply(a, b)}");
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }

    static int Add(int a, int b) {
        return a + b;
    }

    static int Subtract(int a, int b) {
        return a - b;
    }

    static int Multiply(int a, int b) {
        return a * b;
    }
}