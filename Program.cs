//1
//1)Ничего
//2)void ShowWelcomeMessage()
//3)Метод вызовет ошибку компиляции
//4)void PrintNumber(int number)
//5)PrintMessage('Hello, World!')


//2
static void GreetUser(string name)
 {
   Console.WriteLine($"Привет,{name}! Добро пожаловать в программу!");
 }
GreetUser("Андрей");
Console.WriteLine();

//3
static int AddNumbers(int a, int b)
{
    return a + b;
}
Console.WriteLine(AddNumbers(4,8));
Console.WriteLine();

//4
static bool IsEven(int number)
{
    return number % 2 == 0;
}
Console.WriteLine(IsEven(10));
Console.WriteLine(IsEven(7));
Console.WriteLine();

//5
static int FindMax(int[] numbers)
{
    int max = numbers[0];
    foreach (int number in numbers)
    {
        if (number > max) max = number;
    }
    return max;
}
int[] a = [4, 5, 7, 2, 54, 24, 67];
Console.WriteLine(FindMax(a));
Console.WriteLine();

//6
static int ConvertCelsiusToFahrenheit(int celsius)
{
    int a1= celsius*9;
    int a2= a1/5;
    int a3= a2+32;
    return a3;
}
Console.WriteLine(ConvertCelsiusToFahrenheit(30));
Console.WriteLine();

//7
static int CountVowels(string text)
{
    int count = 0;
    string glasn = "aeiou";
    foreach (char c in text)
    {
        if (glasn.Contains(c))
            count++;
    }
    return count;
}
Console.WriteLine(CountVowels("hi my name is daria"));
Console.WriteLine();

//8
static string GeneratePassword(int length)
{
    string par = "qwertyuioplkjhgfdsazxcvbnm1234567890";
    Random rand = new Random();
    string pass = "";
    for (int i = 0; i < length; i++)
    {
        pass += par[rand.Next(par.Length)];
    }
    return pass;
}
Console.WriteLine(GeneratePassword(7));
Console.WriteLine();

//9
static bool IsPalindrome(string text)
{
    int left = 0;
    int right = text.Length-1;
    while (left < right)
    {
        if (text[left] !=text[right]) return false;
        left++;
        right--;
    }
    return true;
}
Console.WriteLine(IsPalindrome("hello"));
Console.WriteLine();

//10
static int[] ReverseArray(int[] arr)
{
    int[] result = new int[arr.Length];
    for (int i = 0; i < arr.Length; i++)
    {
        result[i] = arr[arr.Length - 1 - i];
    }
    return result;
}
Console.WriteLine();

//11
static int Sl(int a, int b) => a + b;
static int Vch(int a, int b) => a - b;
static int Unm(int a, int b) => a * b;
static double Del(int a, int b) => (double)a / b;
Console.WriteLine(Sl(4,2));
Console.WriteLine(Vch(4, 2));
Console.WriteLine(Unm(4, 2));
Console.WriteLine(Del(4, 2));
Console.WriteLine();

//12
static bool IsPrime(int n)
{
    if (n < 2) return false; 

    for (int i = 2; i < n; i++) 
    {
        if (n % i == 0) 
        {
            return false;
        }
    }
    return true; 
}

static void PrintPrimesUpTo(int n)
{
    for (int i = 2; i <= n; i++)
    {
        if (IsPrime(i))
        {
            Console.WriteLine(i);
        }
    }
}
PrintPrimesUpTo(10);

