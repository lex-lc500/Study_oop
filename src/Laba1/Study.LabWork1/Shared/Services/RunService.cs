using Study.LabWork1.Features.Task1;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        var v1 = new MyVector(10, 15);
        var v2 = new MyVector(12, 13);
        Console.WriteLine("Векторы:");
        Console.WriteLine(v1);
        Console.WriteLine(v2);
        Console.WriteLine("\nСложение:");
        Console.WriteLine(v1 + v2);
        Console.WriteLine("\nВычитание:");
        Console.WriteLine(v1 - v2);
        Console.WriteLine("\nСкалярное произведение:");
        Console.WriteLine(v1 * v2);
        Console.WriteLine("\nУмножение на число:");
        Console.WriteLine(v1 * 2);
        Console.WriteLine("\nДлина вектора:");
        Console.WriteLine(v1.Length);
    }



    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
