double num1,num2,result;//variables number 1, number 2 and result
char op; //operator between the numbers

Console.WriteLine("Enter the first number: ");
num1 = Convert.ToDouble(Console.ReadLine()); //input number 1

Console.WriteLine("Enter the operator(+,-,*,/): ");
op = Convert.ToChar(Console.ReadLine()); //input operator

Console.WriteLine("Enter the second number: ");
num2 = Convert.ToDouble(Console.ReadLine()); //input number 2

switch(op)
{
    case '+':
        result = num1 + num2; //addition
        Console.WriteLine("Result: " + result);
        break;
    case '-':
        result = num1 - num2; //subtraction
        Console.WriteLine("Result: " + result);
        break;
    case '*':
        result = num1 * num2; //multiplication
        Console.WriteLine("Result: " + result);
        break;
    case '/':
        if(num2 != 0)
        {
            result = num1 / num2; //division
            Console.WriteLine("Result: " + result);
        }
        else
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        break;
    default:
        Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
        break;
}