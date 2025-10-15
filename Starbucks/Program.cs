// Щепин Кирилл Геннадьевич, БПИ-2410, Вариант 16
// Анекдот: Садится еврей в такси и говорит: давай газу.
using System;
namespace Starbucks
{
    internal class Program
    {
        private static void Main()
        {
            ConsoleKeyInfo inputKey;
            Menu menu = new Menu();
            Review[] reviewData = [];
            do
            {
                menu.ShowMenu(reviewData);
                inputKey = Console.ReadKey(true);
                menu.Act(inputKey, ref reviewData);
            }
            while (inputKey.Key != ConsoleKey.D5);
        }
    }
}
