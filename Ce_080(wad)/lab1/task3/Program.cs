// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter choice you want to do\n");
Console.WriteLine($"1. Addition\n2. Substraction\n3. Multiplication\n4. division\n5. Modulo");
int choice=int.Parse( Console.ReadLine() );
Console.WriteLine("enter num1:");
int num1 =int.Parse(Console.ReadLine());
Console.WriteLine("enter num2:");
int num2 = int.Parse(Console.ReadLine());
switch (choice)
{
    case 1: Console.WriteLine("result is " + (num1+num2));
        break;
    case 2:Console.WriteLine("result is " + (num1-num2));
        break;

    case 3:
        Console.WriteLine("result is " + (num1*num2));
        break;
    case 4:
        Console.WriteLine("result is " + (num1/num2));
        break;
    case 5:
        Console.WriteLine("result is " + (num1%num2));
        break;
    default:
        Console.WriteLine("no option selected");
        break;
}

