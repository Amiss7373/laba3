using System.Diagnostics;
using System.Timers;
using static System.Net.Mime.MediaTypeNames;

namespace laboratornaya3_Csharp
{
    internal class Program
    {
        static void Main()
        {
            // Вариант 5
            bool isExit = false;
            Console.WriteLine("Лабораторная работа #3");
            while (!isExit)
            {
                Console.WriteLine("\n-------------- ГЛАВНОЕ МЕНЮ --------------\n");
                Console.WriteLine("  1: Отгадай ответ\n  2: Простой математический тест\n  3: Об авторе\n  4: Сортировка массивов\n  Esc: Выход\nВыберите действие...");
                ConsoleKeyInfo keyPressed = Console.ReadKey(intercept: true);
                switch (keyPressed.Key)
                {
                    case ConsoleKey.D1:
                        GuessTheAnswer();
                        PressToContinue();  
                        break;
                    case ConsoleKey.D2:
                        MathTest();
                        PressToContinue();
                        break;
                    case ConsoleKey.D3:
                        AuthorInfo();
                        PressToContinue();
                        break;
                    case ConsoleKey.D4:
                        ArraySorting();
                        PressToContinue();
                        break;
                    case ConsoleKey.Escape:
                        isExit = TryEscProgram();
                        break;
                    default:
                        Console.WriteLine("НЕВЕРНОЕ ЗНАЧЕНИЕ");
                        break;
                }
            }
        }
        public static double NumberToInput(string stringForNum)
        {
            double inputNumber;
            while (true)
            {
                Console.Write(stringForNum);
                if (double.TryParse(Console.ReadLine(), out inputNumber))
                {
                    return inputNumber;
                }
                else
                {
                    Console.WriteLine("!! Ошибка: введено не число! Повторите ввод.");
                }
            }
        }
        public static void PressToContinue()
        {
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey(intercept: true);
            return;
        }

        static void GuessTheAnswer()
        {
            // Отгадай ответ
            Console.WriteLine("\n----- 1. ОТГАДАЙ ОТВЕТ -----\n\nВыражение: f = sin^2( log(5)(b) / sqrt(cos(2a)) )");
            double funcMath = MathFunction();
            for (int tries = 3; tries >= 1; tries--)
            {
                Console.WriteLine("\nВведите предполагаемый ответ (с двумя знаками после запятой)\nПопыток осталось: {0}", tries);
                double funcUserValue = NumberToInput("");
                if (funcUserValue == funcMath)
                {
                    Console.WriteLine("Вы отгадали!");
                    tries = -1;
                }
                else Console.WriteLine("Неверно!");
            }
            Console.WriteLine("Правильный ответ: {0}", funcMath);
            return;
        }
        private static double MathFunction()
        {
            double funcMath;
            double a = 0;
            double aRad = 0;
            double b = 0;
            double resultLog;
            double resultSqrt = 0;
            while (true)
            {
                try
                {
                    a = NumberToInput("Введите число A (в градусах): ");
                    aRad = a * (Math.PI / 180);
                    if (Math.Cos(aRad * 2) < 0)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    resultSqrt = Math.Sqrt(Math.Cos(aRad * 2));
                    if (resultSqrt == 0)
                    {
                        throw new DivideByZeroException();
                    }

                    b = NumberToInput("Введите число B: ");
                    if (b <= 0)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    resultLog = Math.Log(b, 5);
                    funcMath = Math.Round(Math.Pow(Math.Sin(resultLog / resultSqrt), 2), 2);
                    return funcMath;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("!! Ошибка: обнаружено чрезвычайно большое / малое число! Повторите ввод.");
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("!! Ошибка: обнаружена попытка выхода за пределы ОДЗ! Повторите ввод.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("!! Ошибка: обнаружена попытка деления на 0! Повторите ввод.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("!! Ошибка: {0}", ex.Message);
                }
                finally
                {
                    Console.WriteLine();
                }
            }
        }

        static void MathTest()
        {
            Console.WriteLine("\n----- 2. ПРОСТОЙ МАТЕМАТИЧЕСКИЙ ТЕСТ -----");
            Random rand = new Random();
            int[] randNumbers = new int[2];
            int[] mathOperations = new int[3];
            int[] mathAnswers = new int[3];
            double[] mathUserAnswers = new double[3];
            string questionToAsk = "";
            int questionNumber;
            int rightAnswersCount = 0;
            for (int countMath = 0; countMath < mathOperations.Length; countMath++)
            {
                for (int rng = 0; rng < randNumbers.Length; rng++)
                {
                    randNumbers[rng] = rand.Next(10);
                    mathOperations[countMath] = rand.Next(1, 4);
                }
                questionNumber = countMath + 1;
                switch (mathOperations[countMath])
                {
                    case 1:
                        mathAnswers[countMath] = randNumbers[0] + randNumbers[1];
                        questionToAsk = ("Вопрос #" + questionNumber + ": Сколько будет " + randNumbers[0] + " + " + randNumbers[1] + "?    ");
                        break;
                    case 2:
                        mathAnswers[countMath] = randNumbers[0] - randNumbers[1];
                        questionToAsk = ("Вопрос #" + questionNumber + ": Сколько будет " + randNumbers[0] + " - " + randNumbers[1] + "?    ");
                        break;
                    case 3:
                        mathAnswers[countMath] = randNumbers[0] * randNumbers[1];
                        questionToAsk = ("Вопрос #" + questionNumber + ": Сколько будет " + randNumbers[0] + " * " + randNumbers[1] + "?    ");
                        break;
                }
                mathUserAnswers[countMath] = NumberToInput(questionToAsk);
                if (mathUserAnswers[countMath] == mathAnswers[countMath]) rightAnswersCount++;
            }
            Console.WriteLine("Ваши ответы:       {0}, {1}, {2}", mathUserAnswers[0], mathUserAnswers[1], mathUserAnswers[2]);
            Console.WriteLine("Правильные ответы: {0}, {1}, {2}", mathAnswers[0], mathAnswers[1], mathAnswers[2]);
            Console.WriteLine("Правильных ответов на вопросы: {0}/3", rightAnswersCount);
            return;
        }

        static void AuthorInfo()
        {
            Console.WriteLine("\n----- 3. ОБ АВТОРЕ -----\n\nФИО: Бачинский Антон Николаевич\nГруппа: 6101-090301D\nЛабораторная работа #3");
            return;
        }

        private static int SetArrayLength()
        {
            double arrSize;
            do
            {
                arrSize = NumberToInput("Введите значение размера массива: ");
                if (arrSize % 1 != 0 || arrSize <= 0)
                {
                    Console.WriteLine("НЕКОРРЕКТНОЕ ЗНАЧЕНИЕ РАЗМЕРА МАССИВА");
                }
            }
            while (arrSize % 1 != 0 || arrSize <= 0);
            return (int)arrSize;
        }
        private static int[] CreateAnArray(int arrSize)
        {
            Random randNum = new Random();
            int[] arrayGnome = new int[arrSize];
            for (int i = 0; i < arrSize; i++)
            {
                arrayGnome[i] = randNum.Next(100);
            }
            return arrayGnome;
        }
        private static int[] CloneAnArray(int[] arrayGnome, int arrSize)
        {
            int[] arrayPaste = new int[arrSize];
            arrayPaste = (int[])arrayGnome.Clone();
            return arrayPaste;
        }
        private static bool ArrayDisplay(int arrSize, int[] arrayGnome)
        {
            bool canBeWritten;
            if (arrSize <= 10)
            {
                canBeWritten = true;
                Console.WriteLine("\nНачальный массив:");
                Console.Write("[");
                for (int i = 0; i < arrSize - 1; i++) Console.Write("{0}, ", arrayGnome[i]);
                Console.Write("{0}]", arrayGnome[arrSize - 1]);
            }
            else
            {
                canBeWritten = false;
                Console.WriteLine("Длина массива слишком большая, чтобы вывести на экран");
            }
            return canBeWritten;
        }
        private static int[] GnomeSort(int arrSize, int[] arrayGnome)
        {
            int arrayTemp;
            bool isSorted1;
            Console.WriteLine("\nСпособ #1: Гномья сортировка");
            do
            {
                isSorted1 = true;
                for (int sort1 = 1; sort1 < arrSize; sort1++)
                {
                    if (sort1 == 0) continue;
                    if (arrayGnome[sort1] >= arrayGnome[sort1 - 1]) continue;
                    else
                    {
                        isSorted1 = false;
                        arrayTemp = arrayGnome[sort1];
                        arrayGnome[sort1] = arrayGnome[sort1 - 1];
                        arrayGnome[sort1 - 1] = arrayTemp;
                    }
                }
            }
            while (!isSorted1);
            Console.Write("Гномья сортировка завершена!   ");
            return arrayGnome;
        }
        private static int[] PasteSort(int arrSize, int[] arrayPaste)
        {
            int arrayTemp;
            bool isSorted2;
            Console.WriteLine("\nСпособ #2: Сортировка вставками");
            do
            {
                isSorted2 = true;
                for (int sort2 = 1; sort2 < arrSize; sort2++)
                {
                    if (sort2 == 0) continue;
                    if (arrayPaste[sort2] >= arrayPaste[sort2 - 1]) continue;
                    else
                    {
                        isSorted2 = false;
                        for (int sort2temp = sort2; sort2temp > 0; sort2temp--)
                        {
                            if (arrayPaste[sort2temp] >= arrayPaste[sort2temp - 1]) break;
                            else
                            {
                                arrayTemp = arrayPaste[sort2temp - 1];
                                arrayPaste[sort2temp - 1] = arrayPaste[sort2temp];
                                arrayPaste[sort2temp] = arrayTemp;
                            }
                        }
                    }
                }
            }
            while (!isSorted2);
            Console.Write("Сортировка вставками завершена! ");
            return arrayPaste;
        }
        private static void SortedArrayDisplay(int arrSize, int[] arrayPaste)
        {
            Console.WriteLine("\nОтсортированный массив:");
            Console.Write("[");
            for (int i = 0; i < arrSize - 1; i++) Console.Write("{0}, ", arrayPaste[i]);
            Console.WriteLine("{0}]", arrayPaste[arrSize - 1]);
            return;
        }
        private static void SortingTimeCompare(double gnomeTime, double pasteTime)
        {
            if (gnomeTime == pasteTime)
            {
                Console.WriteLine("Оба способа сортировки справляются с массивом одинаково быстро");
            }
            else
            {
                Console.Write("Более выстрый способ сортировки: ");
                if (gnomeTime < pasteTime)
                {
                    Console.WriteLine("Гномья сортировка");
                }
                else
                {
                    Console.WriteLine("Сортировка вставками");
                }
            }
        }
        static void ArraySorting()
        {
            Console.WriteLine("\n----- 4. СОРТИРОВКА МАССИВОВ -----\n");
            int arrSize = SetArrayLength();
            int[] arrayGnome = CreateAnArray(arrSize);
            int[] arrayPaste = CloneAnArray(arrayGnome, arrSize);
            bool canBeWritten = ArrayDisplay(arrSize, arrayGnome);

            Console.WriteLine("\nСортировка...");

            var timer1 = Stopwatch.StartNew();
            arrayGnome = GnomeSort(arrSize, arrayGnome);
            timer1.Stop();
            double gnomeTime = timer1.Elapsed.TotalMilliseconds;
            Console.WriteLine("Затраченное время: {0} мс", gnomeTime);

            var timer2 = Stopwatch.StartNew();
            arrayPaste = PasteSort(arrSize, arrayPaste);
            timer2.Stop();
            double pasteTime = timer2.Elapsed.TotalMilliseconds;
            Console.WriteLine("Затраченное время: {0} мс", pasteTime);

            if (canBeWritten)
            {
                SortedArrayDisplay(arrSize, arrayPaste);
            }
            SortingTimeCompare(gnomeTime, pasteTime);
            return;
        }

        static bool TryEscProgram()
        {
            Console.WriteLine("\n----- ВЫХОД ИЗ ПРОГРАММЫ -----");
            while (true)
            {
                Console.WriteLine("\nВы действительно хотите выйти?   y/n");
                ConsoleKeyInfo keyExit = Console.ReadKey(intercept: true);
                switch (keyExit.Key)
                {
                    case ConsoleKey.Y:
                        Console.WriteLine("-= Выход... =-");
                        return true;
                    case ConsoleKey.N:
                        Console.WriteLine("-= Выход отменён =-");
                        return false;
                    default:
                        Console.WriteLine("НЕВЕРНОЕ ЗНАЧЕНИЕ");
                        continue;
                }
            }
        }
    }
}