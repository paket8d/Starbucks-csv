using System;
namespace Starbucks
{
    /// <summary>
    /// Class, which object is menu
    /// </summary>
    internal class Menu
    {
        /// <summary>
        /// Method showing error in console
        /// </summary>
        /// <param name="error">error text</param>
        private void ShowError(string error)
        {
            Console.WriteLine(error, Console.ForegroundColor = ConsoleColor.Red);
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing message in console
        /// </summary>
        /// <param name="message">message text</param>
        private void ShowMessage(string message)
        {
            Console.WriteLine(message, Console.ForegroundColor=ConsoleColor.Green);
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing reviews with given rating
        /// </summary>
        /// <param name="reviewData">Reviews data</param>
        private void ShowReviewsWithRatingN(Review[] reviewData)
        {
            for (int i = 0; i < reviewData.Length; i++)
            {
                Console.WriteLine(reviewData[i].Name(), Console.ForegroundColor = ConsoleColor.White);
                Console.WriteLine(reviewData[i].Location(), Console.ForegroundColor = ConsoleColor.Gray);
                Console.WriteLine(reviewData[i].Date(), Console.ForegroundColor = ConsoleColor.White);
                Console.WriteLine(reviewData[i].Rating(), Console.ForegroundColor = ConsoleColor.Gray);
                Console.WriteLine(reviewData[i].TextOfReview(), Console.ForegroundColor = ConsoleColor.White);
                Console.WriteLine(reviewData[i].Image(), Console.ForegroundColor = ConsoleColor.Gray);
                Console.WriteLine();
            }
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing number of reviews at every year
        /// </summary>
        /// <param name="numberOfRatedReviewsByYear">Reviews data</param>
        private void ShowNumberOfRatedReviewsByYear(int[][] numberOfRatedReviewsByYear)
        {
            Console.WriteLine("Год\t1\t2\t3\t4\t5", Console.ForegroundColor = ConsoleColor.White);
            Console.WriteLine("__________________________________________");
            for (int i = 0; i < numberOfRatedReviewsByYear.Length; ++i)
            {
                for (int j = 0; j < 5; ++j)
                {
                    Console.Write(numberOfRatedReviewsByYear[i][j].ToString() + '\t');
                }
                Console.WriteLine(numberOfRatedReviewsByYear[i][5].ToString());
            }
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing number of reviews without text at every year
        /// </summary>
        /// <param name="numberOfReviewsByYear">Reviews data</param>
        private void ShowNumberOfReviewsWithoutTextByYear(int[][] numberOfReviewsByYear)
        {
            Console.WriteLine("Год\tКоличество отзывов без текста", Console.ForegroundColor = ConsoleColor.White);
            Console.WriteLine("_____________________________________");
            for (int i = 0; i < numberOfReviewsByYear.Length; ++i)
            {
                Console.Write(numberOfReviewsByYear[i][0].ToString() + '\t');
                Console.WriteLine(numberOfReviewsByYear[i][1].ToString());
            }
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing number of reviews without rating and text at every year
        /// </summary>
        /// <param name="numberOfReviewsByYear">Reviews data</param>
        internal void ShowNumberOfReviewsWithoutRatingAndTextByYear(int[][] numberOfReviewsByYear)
        {
            Console.WriteLine("Год\tКоличество отзывов без оценки и текста", Console.ForegroundColor = ConsoleColor.White);
            Console.WriteLine("______________________________________________");
            for (int i = 0; i < numberOfReviewsByYear.Length; ++i)
            {
                Console.Write(numberOfReviewsByYear[i][0].ToString() + '\t');
                Console.WriteLine(numberOfReviewsByYear[i][1].ToString());
            }
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing number of reviews without rating and images at every year
        /// </summary>
        /// <param name="numberOfReviewsByYear">Reviews data</param>
        internal void ShowNumberOfReviewsWithoutRatingAndImageByYear(int[][] numberOfReviewsByYear)
        {
            Console.WriteLine("Год\tКоличество отзывов без оценки и изображения", Console.ForegroundColor = ConsoleColor.White);
            Console.WriteLine("___________________________________________________");
            for (int i = 0; i < numberOfReviewsByYear.Length; ++i)
            {
                Console.Write(numberOfReviewsByYear[i][0].ToString() + '\t');
                Console.WriteLine(numberOfReviewsByYear[i][1].ToString());
            }
            Console.ResetColor();
        }
        /// <summary>
        /// Method showing Menu
        /// </summary>
        /// <param name="reviewData">Reviews data</param>
        internal void ShowMenu(Review[] reviewData)
        {
            Console.WriteLine("Меню операций:", Console.ForegroundColor = ConsoleColor.Yellow);
            Console.ResetColor();
            if (reviewData.Length == 0)
            {
                Console.WriteLine("Нажмите 1, чтобы ввести адрес файла с исходными данными");
            }
            else
            {
                Console.WriteLine("Нажмите 1, чтобы изменить адрес файла с исходными данными");
            }
            Console.WriteLine("Нажмите 2, чтобы вывести на экран данные об отзывах с конкретным рейтингом");
            Console.WriteLine("Нажмите 3, чтобы сохранить в файл rated-reviews.csv выборку об отзывах с самым высоким и самым низким рейтингами");
            Console.WriteLine("Нажмите 4, чтобы вывести на экран количество отзывов с разным рейтингом, полученных в разные годы");
            Console.WriteLine("Нажмите 5, чтобы вывести на экран процентное отношение отзывов с самым низким рейтингом по отношению к общему числу отзывов в наборе данных");
            Console.WriteLine("Нажмите 6, чтобы вывести на экран распределение по годам количества записей, в которых отсутствует текст отзыва");
            Console.WriteLine("Нажмите 7, чтобы вывести на экран распределение по годам количества записей, в которых отсутствует оценка и текст отзыва");
            Console.WriteLine("Нажмите 8, чтобы вывести на экран распределение по годам количества записей, в которых отсутствует оценка и приложенное изображение");
            Console.WriteLine("Нажмите Escape, чтобы завершить работу программы.");
        }
        private bool WrittenPathToFile(Review[] reviewData)
        {
            if (reviewData.Length == 0)
            {
                ShowError("Сначала введите путь к файлу");
                ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                Console.ReadKey(true);
                return false;
            }
            return true;
        }
        /// <summary>
        /// Method taking info from user and showing him result of programm work
        /// </summary>
        /// <param name="inputKey">Key of action</param>
        /// <param name="reviewData">Reviews data</param>
        internal void Act(ConsoleKeyInfo inputKey, ref Review[] reviewData)
        {
            ProcessData processData = new ProcessData();
            processData.ReviewsData = reviewData;
            ReadFromFile readFromFile = new ReadFromFile();
            WriteIntoFile writeIntoFile = new WriteIntoFile();
            switch (inputKey.Key)
            {
                case ConsoleKey.D1:
                    ShowMessage("Введите путь до файла с данными формата .csv");
                    string path = Console.ReadLine();
                    if (!readFromFile.TryingToFindAndOpen(path))
                    {
                        ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                        Console.ReadKey(true);
                        break;
                    }
                    readFromFile.PathToFile = path;

                    if (!readFromFile.ReadAllData(ref reviewData))
                    {
                        ShowError("Структура файла некорректна");
                    }
                    else
                    {
                        ShowMessage("Данные из файла загружены");
                    }
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D2:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Введите число, отзывы с рейтингом которого вас интересуют");
                    Review[] reviewsWithRatingN = processData.ReviewsWithRatingN(Console.ReadLine());

                    if (reviewsWithRatingN != null)
                    {
                        ShowReviewsWithRatingN(reviewsWithRatingN);
                    }
                    else
                    {
                        ShowError("Некорректный ввод");
                    }
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D3:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    writeIntoFile.PathToFile = Path.Combine(Directory.GetCurrentDirectory(), @"..\..\rated-reviews.csv");
                    writeIntoFile.ReviewsData = reviewData;
                    writeIntoFile.WriteDataIntoFile();
                    ShowMessage("Данные сохранены в файл");
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D4:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Выборка по вашему запросу:");
                    int[][] numberOfRatedReviewsByYear = processData.NumberOfRatedReviewsByYear();
                    ShowNumberOfRatedReviewsByYear(numberOfRatedReviewsByYear);
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D5:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Выборка по вашему запросу:");
                    Console.WriteLine(processData.ReviewsWithLowestRatingToAll().ToString() + '%', Console.ForegroundColor = ConsoleColor.White);
                    Console.ResetColor();
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D6:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Выборка по вашему запросу:");
                    int[][] numberOfReviewsWithoutTextByYear = processData.NumberOfReviewsWithoutTextByYear();
                    ShowNumberOfReviewsWithoutTextByYear(numberOfReviewsWithoutTextByYear);
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D7:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Выборка по вашему запросу:");
                    int[][] numberOfReviewsWithoutRatingAndTextByYear = processData.NumberOfReviewsWithoutRatingAndTextByYear();
                    ShowNumberOfReviewsWithoutRatingAndTextByYear(numberOfReviewsWithoutRatingAndTextByYear);
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;

                case ConsoleKey.D8:
                    if (!WrittenPathToFile(reviewData))
                    {
                        break;
                    }
                    ShowMessage("Выборка по вашему запросу:");
                    int[][] numberOfReviewsWithoutRatingAndImageByYear = processData.NumberOfReviewsWithoutRatingAndImageByYear();
                    ShowNumberOfReviewsWithoutRatingAndImageByYear(numberOfReviewsWithoutRatingAndImageByYear);
                    ShowMessage("Нажмите любую клавишу чтобы вернуться в меню");
                    Console.ReadKey(true);
                    break;
                case ConsoleKey.Escape:
                    break;
                default:
                    ShowError("Этой клавише не соответствует ни одной операции");
                    break;
            }
        }
    }
}
