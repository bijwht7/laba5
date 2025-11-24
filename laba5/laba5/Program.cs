//void SayHello()
//{
//    Console.WriteLine("Hello");
//}

//void SayHello() => Console.WriteLine("Hello");

//void SayHello() => Console.WriteLine("Hello");
//SayHello();

//void Game()
//{
//    string myGame = "GTA V";
//    Console.WriteLine(myGame);
//}
//Game();

//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Console.Write("Введите ваш язык (русский, немецкий, английский): ");
//string language  = Console.ReadLine()!.ToLower();
//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
//switch (language)
//{
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден!"); ; break;

//}

//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Print("Привет");
//Console.WriteLine("Как тебя зовут?");
//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Print($"Твое имя: {name}");

//void Sum(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine($"{x} + {y} = {result}");
//}
//Sum(10, 20);

//Console.Write("Введите переменную х: ");
//int x = Convert.ToInt32(Console.ReadLine());
//Console.Write("Введите переменную у: ");
//int y = Convert.ToInt32(Console.ReadLine());
//Sum(x y);

//void PrintPerson(string name, int age)
//{
//    Console.WriteLine($"Имя: {name}, возраст: {age}");
//}
//PrintPerson("арина", 18);

//void Person(string name, int age = 18, string vuz = "ВФ ВолГУ") => Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}");
//Person("Александр");
//Person("Иван", 30);
//Person("Дмитрий", 20, "МГУ");
//Person(age: 30, name: "Иван");
//Person(vuz: "МГУ", age: 20, name: "Дмитрий");

//string GetMessage()
//{
//    return "Hеllo";
//}
//Console.WriteLine(GetMessage());
//int Sum(int a, int b)
//{
//    return a + b;
//}
//Sum(10, 20);

//int number = Convert.ToInt32(Console.ReadLine());
//void CheckValue(int number)
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Отрицательное число");
//        return;
//    }
//    Console.WriteLine("Положительное число");
//}
//CheckValue(number);

//string GetMessage()
//{
//    return "Hello";
//}
//string message = GetMessage();
//Console.WriteLine(message);

//string GetMessage()
//{
//    return "Hello";
//}
//void PrintMessage(string message)
//{
//    Console.WriteLine(message);
//}
//PrintMessage(GetMessage());

//string GetMessage()
//{
//    string GetMessage() => "hello";
//    return "hello";
//}
//int Sum(int x, int y)
//{
//    int Sum(int x, int y) => x + y;
//    return x + y;
//}

//string GetHello()
//{
//    return "Hello";
//    Console.WriteLine("After return");
//}

//void PrintPerson(string name, int age)
//{
//    if (age > 120 || age < 1)
//    {
//        Console.WriteLine("Недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"Имя {name} Возраст: {age}");
//}
//PrintPerson("Алексей", 32);
//PrintPerson("Dunkan", 1234);

//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"Случайное число: {number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"Случайное число: {randomDouble}");


//void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды"!);
//void ShowGoodbyeMessage() => Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
//string GetWeather()
//{
//    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза", ""];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//ShowWelcomeMessage();
//string currentWeathers = GetWeather();
//Console.WriteLine($"Погода на сегодня: {currentWeathers}");
//ShowGoodbyeMessage();

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(4);
//int factorial2 = Factorial(5);
//int factorial3 = Factorial(6);
//Console.WriteLine($"Факториал числа 4 = {factorial}");
//Console.WriteLine($"Факториал числа 5 = {factorial2}");
//Console.WriteLine($"Факториал числа 6 = {factorial3}");

//void Compare(int[] numbers1, int[] numbers2)
//{
//    int numbers1Sum = 0;
//    int numbers2Sum = 0;
//    foreach (int number in numbers1)
//        numbers1Sum += number;
//    foreach (int number in numbers2)
//        numbers2Sum += number;
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else
//        Console.WriteLine("суммы чисел обоих массивов равны");
//}
//int[] numbers1 = [1, 2, 3];
//int[] numbers2 = [3, 4, 5, 6, 7];
//Compare(numbers1, numbers2);
//int numbers1Sum = 0;

//foreach(int number in numbers1)
//    numbers1Sum += number;

//void Compare(int[] numbers1, int[] numbers2)
//{
//    int numbers1Sum = 0;
//    int numbers2Sum = 0;
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else
//        Console.WriteLine("суммы чисел обоих массивов равны");
//    int Sum(int[] numbers)
//    {
//        int result = 0;
//        foreach (int number in numbers)
//            result += number;
//        return result;
//    }
//}

//int Sum(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;
//    foreach (int number in numbers)
//    {
//        if (IsPassed(number)) result += number;
//    }
//    return result;
//    bool IsPassed(int number)
//    {
//        return number > limit;
//    }
//}
//int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
//int[] numbers2 = [3, -4, 5, -6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sum(numbers2));
//static bool IsPassed(int number, int lim)
//{
//    return number > lim;
//}
//foreach (int number in numbers)
//{
//    if (IsPassed(number, limit)) result += number;
//}

//Самостоятельные задания

//задание 1
//1 Ничего

//2 void ShowWelcomeMessage()

//3 Метод вызовет ошибку компиляции

//4 void PrintNumber(int number)

//5 PrintMessage('Hello, World!')


//задание 2
//void GreetUser(string userName)
//{
//    Console.WriteLine($"Привет, {userName}! Добро пожаловать в программу!");
//}
//Console.Write("Введите ваше имя: ");
//string name = Console.ReadLine();
//GreetUser(name);


//задание 3
//int AddNumbers(int a, int b)
//{
//    return a + b;
//}
//Console.Write("первое число: ");
//int a = int.Parse(Console.ReadLine());
//Console.Write("второе число: ");
//int b = int.Parse(Console.ReadLine());
//int sum = AddNumbers(a, b);
//Console.WriteLine($"Сумма: {sum}");

//задание 4
//bool IsEven(int num)
//{
//    return num % 2 == 0;
//}
//Console.Write("Введите число: ");
//int num = int.Parse(Console.ReadLine());
//bool result = IsEven(num);
//Console.WriteLine($"{num} {result}");

//задание 5
//int FindMax(int[] num)
//{
//    int max = num[0];
//    for (int i = 1; i < num.Length; i++)
//    {
//        if (num[i] > max)
//        {
//            max = num[i];
//        }
//    }
//    return max;
//}
//Console.Write("Сколько чисел в массиве? ");
//int count = int.Parse(Console.ReadLine());
//int[] a = new int[count];
//for (int i = 0; i < count; i++)
//{
//    a[i] = int.Parse(Console.ReadLine());
//}
//int m = FindMax(a);
//Console.WriteLine($"Наибольшее число: {m}");

//задание 6
//double ConvertCelsiusToFahrenheit(double cel)
//{
//    return cel * 9 / 5 + 32;
//}
//Console.Write("Tемпературa в градусах Цельсия: ");
//double temC = double.Parse(Console.ReadLine());
//double temF = ConvertCelsiusToFahrenheit(temC);
//Console.WriteLine($"{temC}°C = {temF}°F");

//задание 7
//int CountVowels(string text)
//{
//    int с = 0;
//    string v = "aeiouаеёиоуыэюя";
//    foreach (char c in text.ToLower())
//    {
//        if (v.Contains(c))
//        {
//            с++;
//        }
//    }
//    return с;
//}
//string input = Console.ReadLine();
//int vowelCount = CountVowels(input);
//Console.WriteLine($"{vowelCount}");

//задание 8
//string GeneratePassword(int leng)
//{
//    string ch = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
//    Random random = new Random();
//    string password = "";
//    for (int i = 0; i < leng; i++)
//    {
//        int index = random.Next(ch.Length);
//        password += ch[index];
//    }
//    return password;
//}
//Console.Write("Длина пароля: ");
//int len = int.Parse(Console.ReadLine());
//string newPas = GeneratePassword(len);
//Console.WriteLine($"{newPas}");

//задание 9
//bool IsPalindrome(string text)
//{
//    string cl = text.ToLower();
//    for (int i = 0; i < cl.Length / 2; i++)
//    {
//        if (cl[i] != cl[cl.Length - 1 - i])
//        {
//            return false;
//        }
//    }
//    return true;
//}
//string i = Console.ReadLine();
//bool result = IsPalindrome(i);
//Console.WriteLine($"{result}");

//задание 10
//int[] ReverseArray(int[] a)
//{
//    int[] rev = new int[a.Length];
//    for (int i = 0; i < a.Length; i++)
//    {
//        rev[i] = a[a.Length - 1 - i];
//    }
//    return rev;
//}
//Console.Write("Сколько чисел в массиве? ");
//int c = int.Parse(Console.ReadLine());
//int[] us = new int[c];
//for (int i = 0; i < c; i++)
//{
//    us[i] = int.Parse(Console.ReadLine());
//}
//int[] Rev = ReverseArray(us);
//Console.WriteLine(string.Join(", ", us));
//Console.WriteLine(string.Join(", ", Rev));

//задание 11
//void Menu()
//{
//    Console.WriteLine("1. Сложение");
//    Console.WriteLine("2. Вычитание");
//    Console.WriteLine("3. Умножение");
//    Console.WriteLine("4. Деление");
//    Console.WriteLine("0. Выход");
//    Console.Write("Выберите операцию: ");
//}
//double Add(double a, double b)
//{
//    return a + b;
//}
//double Sub(double a, double b)
//{
//    return a - b;
//}
//double Mul(double a, double b)
//{
//    return a * b;
//}
//double Div(double a, double b)
//{
//    return a / b;
//}
//while (true)
//{
//    Menu();
//    int c = int.Parse(Console.ReadLine());
//    if (c == 0)
//    {
//        Console.WriteLine("До свидания!");
//        break;
//    }
//    Console.Write("первое число: ");
//    double a = double.Parse(Console.ReadLine());
//    Console.Write("второе число: ");
//    double b = double.Parse(Console.ReadLine());
//    double result = 0;
//    switch (c)
//    {
//        case 1:
//            result = Add(a, b);
//            Console.WriteLine($"{a} + {b} = {result}");
//            break;
//        case 2:
//            result = Sub(a, b);
//            Console.WriteLine($"{a} - {b} = {result}");
//            break;
//        case 3:
//            result = Mul(a, b);
//            Console.WriteLine($"{a} * {b} = {result}");
//            break;
//        case 4:
//            result = Div(a, b);
//            if (b != 0)
//                Console.WriteLine($"{a} / {b} = {result}");
//            break;
//    }

//    Console.WriteLine();
//}

//задание 12
bool IsPrime(int num)
{
    if (num < 2) return false;
    if (num == 2) return true;
    if (num % 2 == 0) return false;
    for (int i = 3; i * i <= num; i += 2)
    {
        if (num % i == 0)
            return false;
    }
    return true;
}
void PrintPrimesUpTo(int n)
{
    for (int i = 2; i <= n; i++)
    {
        if (IsPrime(i))
        {
            Console.Write(i + " ");
        }
    }
    Console.WriteLine();
}
int num = int.Parse(Console.ReadLine());
Console.WriteLine($"{num} {IsPrime(num)}");
Console.Write("Введите до какого числа выводить простые числа: ");
int limit = int.Parse(Console.ReadLine());
PrintPrimesUpTo(limit);