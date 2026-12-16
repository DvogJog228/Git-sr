using System;

class App {
    static void Main() {
        Console.WriteLine("Калькулятор");
        Console.WriteLine($"Разность: {Subtract(30, 12)}");
    }

    static int Subtract(int a, int b) {
        return a - b;
    }
}