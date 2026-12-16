using System;// version 1.0.0

class App {
    static void Main() {
        Console.WriteLine("Калькулятор v2.0");
        Console.WriteLine("Калькулятор v2.0-GITHUB");
        Console.WriteLine($"Разность: {Subtract(30, 12)}");
    }

    static int Subtract(int a, int b) {
        return a - b;
    }
}
