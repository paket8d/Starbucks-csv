using System;
using System.ComponentModel.Design;
using System.Security;
namespace Starbucks
{
    /// <summary>
    /// Class, which object reading data of reviews from file
    /// </summary>
    internal class ReadFromFile
    {
        internal string PathToFile
        {
            get;
            set;
        }
        /// <summary>
        /// Method showing error
        /// </summary>
        /// <param name="error">error text</param>
        private void ShowError(string error)
        {
            Console.WriteLine(error, Console.ForegroundColor = ConsoleColor.Red);
            Console.ResetColor();
        }
        /// <summary>
        /// Method trying to open given file
        /// </summary>
        /// <param name="path">Path to file</param>
        /// <returns>Was the opening successful</returns>
        internal bool TryingToFindAndOpen(string path)
        {
            string firstLine;
            try
            {
                firstLine = File.ReadAllLines(path)[0];
            }
            catch (FileNotFoundException)
            {
                ShowError("Файл не найден.");

                return false;
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Ошибка открытия входного файла.");
                return false;
            }
            catch (ArgumentNullException)
            {
                ShowError("Путь некорректен.");
                return false;
            }
            catch (ArgumentException)
            {
                ShowError("Путь некорректен.");
                return false;
            }
            catch (PathTooLongException)
            {
                ShowError("Путь некорректен.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                ShowError("Путь некорректен.");
                return false;
            }
            catch (NotSupportedException)
            {
                ShowError("Путь некорректен.");
                return false;
            }
            catch (SecurityException)
            {
                ShowError("Файл недоступен.");
                return false;
            }
            catch (IOException)
            {
                ShowError("Ошибка чтения данных из файла.");
                return false;
            }
            return true;
        }
        /// <summary>
        /// Method splitting review as string in array of strings by review's cells
        /// </summary>
        /// <param name="str">review as string</param>
        /// <returns>array of strings by review's cells</returns>
        private string[] SplitReview(string str)
        {
            string[] splittedString = new string[6];
            string cell = string.Empty;
            int index = 0;
            bool quotes = false;
            for (int i = 0; i < str.Length; ++i)
            {
                if (str[i] == '"')
                {
                    quotes = !quotes;
                    cell += str[i];
                }
                else if (str[i] == ',' && !quotes)
                {
                    splittedString[index] = cell;
                    index++;
                    if (index >= splittedString.Length)
                    {
                        return null;
                    }
                    cell = string.Empty;
                }
                else
                {
                    cell += str[i];
                }
            }
            splittedString[index] = cell;
            return splittedString;
        }
        /// <summary>
        /// Method reading all reviews data from file
        /// </summary>
        /// <param name="reviewData">array of Review objects</param>
        /// <returns>Is file correct</returns>
        internal bool ReadAllData(ref Review[] reviewData)
        {
            string[] fileData = File.ReadAllLines(PathToFile);
            reviewData = new Review[fileData.Length];
            for (int i = 0; i < fileData.Length; ++i)
            {
                string[] reviewAsArray = SplitReview(fileData[i]);
                if (reviewAsArray == null)
                {
                    return false;
                }
                reviewData[i] = new Review(reviewAsArray);
            }
            return true;
        }
    }
}