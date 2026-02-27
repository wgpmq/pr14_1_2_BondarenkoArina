try
{
    Console.WriteLine("введите n: ");
    int n = int.Parse(Console.ReadLine());

    if (n <= 0)
    {
        Console.WriteLine("n не может быть 0 или меньше");
        return;
    }

    Stack<int> stack = new Stack<int>();

    for (int i = 1; i <= n; i++)
    {
        stack.Push(i);
    }
    Console.WriteLine("Размерность стека: " + stack.Count);
    Console.WriteLine("Верхний элемент стека: " + stack.Peek());

    Console.WriteLine("содержимое стека = ");
    foreach(int x in stack)
    {
        Console.Write(x + " ");
    }
    Console.WriteLine();
    Console.WriteLine("Извекаем элементы: ");

    while (stack.Count > 0)
    {
        Console.Write(stack.Pop() + " ");
    }
    Console.WriteLine("новый размер: " + stack.Count);
}
catch
{
    Console.WriteLine("ошибка! введите число");
}
Console.ReadLine();