using System;
namespace Starbucks
{
    /// <summary>
    /// Class, which object processing given data
    /// </summary>
    internal class ProcessData
    {
        internal Review[] ReviewsData { get; set; }
        /// <summary>
        /// Method returning reviews with given rating
        /// </summary>
        /// <param name="n">Rating</param>
        /// <returns>array of Review objects</returns>
        internal Review[] ReviewsWithRatingN(string n)
        {
            if (!int.TryParse(n, out int rating) || rating <= 0 || rating > 5) 
            {
                return null;
            }

            int arrayLength = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview == rating)
                {
                    arrayLength++;
                }
            }

            Review[] reviewsWithRatingN = new Review[arrayLength];
            int index = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview == rating)
                {
                    reviewsWithRatingN[index] = ReviewsData[i];
                    index++;
                }
            }
            return reviewsWithRatingN;
        }
        /// <summary>
        /// Method returning number of rated reviews at every year
        /// </summary>
        /// <returns>Jagged array of rated reviews at every year</returns>
        internal int[][] NumberOfRatedReviewsByYear()
        {
            int arrayLength = 0;
            string years = string.Empty;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && years.IndexOf(dateOfReview.ToString()) == -1)
                {
                    arrayLength++;
                    years += dateOfReview.ToString() + ' ';
                }
            }

            int[] listOfYears = new int[arrayLength];
            int index = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && Array.IndexOf(listOfYears, dateOfReview) == -1)
                {
                    listOfYears[index] = dateOfReview;
                    index++;
                }
            }

            int[][] numberOfReviewsByYear = new int[arrayLength][];
            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i] = new int[6];
            }
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview <= 5 && ratingOfReview > 0)
                {
                    numberOfReviewsByYear[Array.IndexOf(listOfYears, dateOfReview)][ratingOfReview]++;
                }
            }

            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i][0] = listOfYears[i];
            }
            return numberOfReviewsByYear;
        }
        /// <summary>
        /// Method returning percent of reviews with lowest rating to all
        /// </summary>
        /// <returns>Percentage</returns>
        internal double ReviewsWithLowestRatingToAll()
        {
            int reviewsWithLowestRating = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Rating(), out int ratingOfReview) && ratingOfReview == 1)
                {
                    reviewsWithLowestRating++;
                }
            }
            double percent = 100 * reviewsWithLowestRating / ReviewsData.Length;
            return Math.Round(percent, 2);
        }
        /// <summary>
        /// Method returning number of reviews without text at every year
        /// </summary>
        /// <returns>Jagged array of reviews without text at every year</returns>
        internal int[][] NumberOfReviewsWithoutTextByYear()
        {
            int arrayLength = 0;
            string years = string.Empty;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && years.IndexOf(dateOfReview.ToString()) == -1)
                {
                    arrayLength++;
                    years += dateOfReview.ToString() + ' ';
                }
            }

            int[] listOfYears = new int[arrayLength];
            int index = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && Array.IndexOf(listOfYears, dateOfReview) == -1)
                {
                    listOfYears[index] = dateOfReview;
                    index++;
                }
            }

            int[][] numberOfReviewsByYear = new int[arrayLength][];
            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i] = new int[2];
            }
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && ReviewsData[i].TextOfReview() == "No Review Text")
                {
                    numberOfReviewsByYear[Array.IndexOf(listOfYears, dateOfReview)][1]++;
                }
            }

            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i][0] = listOfYears[i];
            }
            return numberOfReviewsByYear;
        }
        /// <summary>
        /// Method returning number of reviews rating and text at every year
        /// </summary>
        /// <returns>Jagged array of reviews without rating and text at every year</returns>
        internal int[][] NumberOfReviewsWithoutRatingAndTextByYear()
        {
            int arrayLength = 0;
            string years = string.Empty;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && years.IndexOf(dateOfReview.ToString()) == -1)
                {
                    arrayLength++;
                    years += dateOfReview.ToString() + ' ';
                }
            }

            int[] listOfYears = new int[arrayLength];
            int index = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && Array.IndexOf(listOfYears, dateOfReview) == -1)
                {
                    listOfYears[index] = dateOfReview;
                    index++;
                }
            }

            int[][] numberOfReviewsByYear = new int[arrayLength][];
            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i] = new int[2];
            }
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && ReviewsData[i].TextOfReview() == "No Review Text" && ReviewsData[i].Rating() == "N/A")
                {
                    numberOfReviewsByYear[Array.IndexOf(listOfYears, dateOfReview)][1]++;
                }
            }

            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i][0] = listOfYears[i];
            }
            return numberOfReviewsByYear;
        }
        /// <summary>
        /// Method returning number of reviews without rating and images at every year
        /// </summary>
        /// <returns>Jagged array of reviews without rating and images at every year</returns>
        internal int[][] NumberOfReviewsWithoutRatingAndImageByYear()
        {
            int arrayLength = 0;
            string years = string.Empty;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && years.IndexOf(dateOfReview.ToString()) == -1)
                {
                    arrayLength++;
                    years += dateOfReview.ToString() + ' ';
                }
            }

            int[] listOfYears = new int[arrayLength];
            int index = 0;
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && Array.IndexOf(listOfYears, dateOfReview) == -1)
                {
                    listOfYears[index] = dateOfReview;
                    index++;
                }
            }

            int[][] numberOfReviewsByYear = new int[arrayLength][];
            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i] = new int[2];
            }
            for (int i = 1; i < ReviewsData.Length; ++i)
            {
                if (int.TryParse(ReviewsData[i].Date()[^4..], out int dateOfReview) && ReviewsData[i].Date()[^5] == ' ' && ReviewsData[i].TextOfReview() == "No Review Text" && ReviewsData[i].Image() == "['No Images']")
                {
                    numberOfReviewsByYear[Array.IndexOf(listOfYears, dateOfReview)][1]++;
                }
            }

            for (int i = 0; i < arrayLength; ++i)
            {
                numberOfReviewsByYear[i][0] = listOfYears[i];
            }
            return numberOfReviewsByYear;
        }
    }
}
