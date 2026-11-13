using System;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

//task1_void
PrintBookLabel("Cinayət və cəza", "Dostoyevski");
void PrintBookLabel(string bookName, string bookWriter)
{
    Console.WriteLine($"Kitab adı: {bookName}");
    Console.WriteLine($"Kitab müəllifi: {bookWriter}");
}
//task1_return
Console.WriteLine(CreateBookLabel("Cinayət və cəza", "Dostoyevski"));
string CreateBookLabel(string bookName, string bookWriter)
{
    return $"Kitab adı:{bookName} \nKitab müəllifi:{bookWriter}";
}

//task2_void
PrintOrderTotal(2.5m, 4);
void PrintOrderTotal(decimal price, int count)
{
    Console.WriteLine($"Ümumi məbləğ: {price * count} AZN");
}

//task2_return
Console.WriteLine($"Ümumi məbləğ: {CalculateTotal(2.5m, 4)} AZN");
decimal CalculateTotal(decimal price, int count)
{
    return price * count;
}

//task3_void
PrintSavingsPlan(5, 10m);
void PrintSavingsPlan(int days, decimal dailyAmount)
{
    decimal total = 0;
    for (int i = 1; i <= days; i++)
    {
        total += dailyAmount;
        Console.WriteLine($"Gün {i}: {total} AZN");
    }
}

//task3_return
Console.WriteLine(CreateSavingsPlan(5, 10m));
string CreateSavingsPlan(int days, decimal dailyAmount)
{
    decimal total = 0;
    string plan = "";
    for (int i = 1; i <= days; i++)
    {
        total += dailyAmount;
        plan += $"Gün {i}: {total} AZN\n";
    }
    return plan;
}

//task4_void
PrintPasswordResult("Salam2026");
PrintPasswordResult("Salam");
void PrintPasswordResult(string password)
{
    bool hasDigit = false;
    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {
            hasDigit = true;
        }
    }

    if (password.Length >= 8 && hasDigit)
    {
        Console.WriteLine("Şifrə uyğundur.");
    }
    else
    {
        Console.WriteLine("Şifrə uyğun deyil.");
    }
}

//task4_return
Console.WriteLine(IsValidPassword("Salam2026"));
Console.WriteLine(IsValidPassword("Salam"));
bool IsValidPassword(string password)
{
    if (password.Length < 8)
    {
        return false;
    }

    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {
            return true;
        }
    }

    return false;
}


//task5_void
PrintReceipt(new int[] { 10, 30, 70 });
void PrintReceipt(int[] ages)
{
    decimal total = 0;
    foreach (int age in ages)
    {
        if (age < 12)
        {
            total += 4;
        }
        else if (age <= 64)
        {
            total += 8;
        }
        else
        {
            total += 6;
        }
    }
    Console.WriteLine($"Bilet sayı: {ages.Length}");
    Console.WriteLine($"Ümumi məbləğ: {total} AZN");
}

//task5_return
Console.WriteLine($"Ümumi məbləğ: {CalculateGroupTotal(new int[] { 10, 30, 70 })} AZN");
decimal GetTicketPrice(int age)
{
    if (age < 12)
    {
        return 4;
    }
    else if (age <= 64)
    {
        return 8;
    }
    else
    {
        return 6;
    }
}

decimal CalculateGroupTotal(int[] ages)
{
    decimal total = 0;
    foreach (int age in ages)
    {
        total += GetTicketPrice(age);
    }
    return total;
}

//task6_void
PrintAverage(new int[] { 2, 3 });
void PrintAverage(int[] numbers)
{
    double sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    double average = sum / numbers.Length;
    Console.WriteLine($"Ədədi orta: {average}");
}

//task6_return
Console.WriteLine($"Ədədi orta: {CalculateAverage(new int[] { 2, 3 })}");
double CalculateAverage(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return (double)sum / numbers.Length;
}

//task7_void
PrintWithNegativesReplaced(new int[] { -3, 5, -1, 2 });
void PrintWithNegativesReplaced(int[] numbers)
{
    foreach (int number in numbers)
    {
        if (number < 0)
        {
            Console.Write("0 ");
        }
        else
        {
            Console.Write(number + " ");
        }
    }
    Console.WriteLine();
}

//task7_return
int[] original = { -3, 5, -1, 2 };
int[] result = ReplaceNegativesWithZero(original);
foreach (int number in result)
{
    Console.Write(number + " ");
}
Console.WriteLine();

int[] ReplaceNegativesWithZero(int[] numbers)
{
    int[] newArray = new int[numbers.Length];
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] < 0)
        {
            newArray[i] = 0;
        }
        else
        {
            newArray[i] = numbers[i];
        }
    }
    return newArray;
}

//task8_void
PrintTemperatureChanges(new int[] { 18, 21, 19, 19 });
void PrintTemperatureChanges(int[] temps)
{
    for (int i = 1; i < temps.Length; i++)
    {
        Console.Write((temps[i] - temps[i - 1]) + " ");
    }
    Console.WriteLine();
}

//task8_return
int[] changes = GetTemperatureChanges(new int[] { 18, 21, 19, 19 });
foreach (int change in changes)
{
    Console.Write(change + " ");
}
Console.WriteLine();

int[] GetTemperatureChanges(int[] temps)
{
    int[] diffs = new int[temps.Length - 1];
    for (int i = 1; i < temps.Length; i++)
    {
        diffs[i - 1] = temps[i] - temps[i - 1];
    }
    return diffs;
}
