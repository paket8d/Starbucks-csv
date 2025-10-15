using System;

namespace Starbucks
{
    /// <summary>
    /// Class, which object writes data into file
    /// </summary>
    internal class WriteIntoFile
    {
        /// <summary>
        /// Data of all reviews, which should be written into file
        /// </summary>
        internal Review[] ReviewsData { get; set; }
        /// <summary>
        /// Path to file, where data should be written into file
        /// </summary>
        internal string PathToFile { get; set; }
        /// <summary>
        /// Method writing data of reviews into file
        /// </summary>
        internal void WriteDataIntoFile()
        {
            int arrayLength = 0;
            for (int i = 0; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && (ratingOfReview == 1 || ratingOfReview == 5))
                {
                    arrayLength++;
                }
            }

            string[] dataIntoFile = new string[arrayLength];

            int index = 0;
            for (int i = 0; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview == 1)
                {
                    dataIntoFile[index] = ReviewsData[i].ToString();
                    index++;
                }
            }
            for (int i = 0; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview == 5)
                {
                    dataIntoFile[index] = ReviewsData[i].ToString();
                    index++;
                }
            }
            File.WriteAllLines(PathToFile, dataIntoFile);
        }
    }
}
