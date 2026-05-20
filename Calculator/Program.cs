Console.WriteLine("Please , Enter the First number : ");
string number1;
number1 = Console.ReadLine();
int num1=Convert.ToInt32(number1);

Console.WriteLine("Please , Enter the Second number : ");
string number2;
number2 = Console.ReadLine();
int num2 = Convert.ToInt32(number2);

Console.WriteLine("The First Number is : " + num1);
Console.WriteLine("The Second Number is : " + num2);

int add = num1 + num2;
Console.WriteLine("Adition is " + add);


int sub = num1 - num2;
Console.WriteLine("Substraction is " + sub);


int mul = num1 + num2;
Console.WriteLine("Multiplication is " + mul);


int div = num1 / num2;
Console.WriteLine("Division is " + div);


Console.ReadLine();
