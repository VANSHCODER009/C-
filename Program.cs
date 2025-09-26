// See https://aka.ms/new-console-template for more information

using static System.Console;
using static System.Convert;
WriteLine("CALCULATOR");
WriteLine("Enter the first number : ");
int a = ToInt32(ReadLine());
WriteLine("Enter the Second number : ");
int b = ToInt32(ReadLine());
Write("Choose operation (+,-,*,/: )");
char operation = ReadKey().KeyChar;


double result = 0;

switch (operation)
{
    case '+':
        result = a + b;
        break;

    case '-':
        result = a - b;
        break;
    case '*':
        result = a * b;
        break;

    case '/':
        result = a / b;
        break;

    default:
        WriteLine("Error");
        return 0;
}
WriteLine($"Result: {result}");
