using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starbucks
{
    /// <summary>
    /// Class, which object is 1 review
    /// </summary>
    internal class Review
    {
        /// <summary>
        /// Information in review
        /// </summary>
        internal string[] Data { get; set; } = new string[6];
        internal Review(string[] review)
        {
            Data = review;
        }
        /// <summary>
        /// Method returning name of reviewer
        /// </summary>
        /// <returns>name of reviewer</returns>
        internal string Name()
        {
            return Data[0].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning location of review
        /// </summary>
        /// <returns>location of review</returns>
        internal string Location()
        {
            return Data[1].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning date of review
        /// </summary>
        /// <returns>date of review</returns>
        internal string Date()
        {
            return Data[2].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning rating of review
        /// </summary>
        /// <returns>rating of review</returns>
        internal string Rating()
        {
            return Data[3].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning text of review
        /// </summary>
        /// <returns>text of review</returns>
        internal string TextOfReview()
        {
            return Data[4].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning image of review
        /// </summary>
        /// <returns>image of review</returns>
        internal string Image()
        {
            return Data[5].Replace('"'.ToString(), "");
        }
        /// <summary>
        /// Method returning review as string
        /// </summary>
        /// <returns>review as string</returns>
        public override string ToString()
        {
            string reviewAsString = string.Empty;
            for (int i = 0; i < Data.Length; i++)
            {
                reviewAsString += Data[i].ToString();
                if (i < Data.Length - 1)
                {
                    reviewAsString += ",";
                }
            }
            return reviewAsString;
        }
    }
}
