using NLog;

var logger = LogManager.GetCurrentClassLogger();

var random = new Random();

var intNums = Enumerable.Range(0, 20)
    .Select(_ => random.Next(0, 100))
    .ToList();

logger.Debug($"Generated random integers: {string.Join(" ", intNums)}");

Console.WriteLine("Task1");

//Отримати весь масив цілих;

logger.Info($"Int list: {string.Join(" ", intNums)}");


Console.WriteLine("Task2");
//Отримати парні цілі;
var evenNums = intNums
    .Where(x => x % 2 == 0)
    .ToList();

Console.WriteLine();


logger.Info($"Even integers: {string.Join(" ", evenNums)}");


Console.WriteLine("Task3");
//Отримати непарні цілі;
var oddNums = intNums
    .Where(x => x % 2 != 0)
    .ToList();

Console.WriteLine();


logger.Info($"Odd integers: {string.Join(" ", oddNums)}");


Console.WriteLine("Task4");
//Отримати значення більше заданого;
int setNum = 30;
var listMoreThanValue = intNums
    .Where(x => x > setNum)
    .ToList();

Console.WriteLine();


logger.Info($"Integers greater than {setNum}: {string.Join(" ", listMoreThanValue)}");


Console.WriteLine("Task5");
//Отримати числа в заданому діапазоні;
var rangeMin = 2;
var rangeMax = 30;

var listInRange = intNums
    .Where(x => x >= rangeMin && x <= rangeMax)
    .ToList();

Console.WriteLine();


logger.Info($"Integers in range from {rangeMin} to {rangeMax} are: {string.Join(" ", listInRange)}");


Console.WriteLine("Task6");
//Отримати числа кратні семи. Результат відсортувати за зростанням;
var numsDivisible7asc = intNums
    .Where(x => x % 7 == 0)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine();


logger.Info($"Integers divisible by 7 ascending are: {string.Join(" ", numsDivisible7asc)}");


Console.WriteLine("Task7");

//Отримати числа кратні восьми. Результат відсортувати за спаданням.
var numsDivisible8des = intNums
    .Where(x => x % 8 == 0)
    .OrderByDescending(x => x)
    .ToList();

Console.WriteLine();


logger.Info($"Integers divisible by 8 descending are: {string.Join(" ", numsDivisible8des)}");



