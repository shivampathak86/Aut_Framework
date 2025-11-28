using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    /// <summary>
    /// Perform PDF operations
    /// </summary>
    public static class PdfHelpers
    {
        /// <summary>
        /// Downloads directory path
        /// </summary>
        private static string dirPath = System.AppDomain.CurrentDomain.BaseDirectory + "Downloads";

        /// <summary>
        /// Get FileInfo object for latest file with an extension from Downloads
        /// </summary>
        /// <param name="fileType">File extension</param>
        /// <returns>FileInfo object</returns>
        public static FileInfo GetLatestDownloadedFile(string fileType)
        {
            var filepath = dirPath;
            if (Directory.Exists(filepath))
            {
                DirectoryInfo directory = new DirectoryInfo(filepath);
                return directory.GetFiles("*." + fileType)
                       .OrderByDescending(f => f.LastWriteTime)
                       .First();
            }
            else return null;
        }

        /// <summary>
        /// Get text from all the pages of PDF file from Downloads
        /// </summary>
        /// <param name="pdfFileName">PDF file name</param>
        /// <returns>Extracted text from PDF file</returns>
        public static string ExtractTextFromPDF(string pdfFileName)
        {
            var filepath = dirPath;
            StringBuilder result = new StringBuilder();
            var path = System.IO.Path.Combine(filepath, pdfFileName);
            // Create a reader for the given PDF file
            using (var pdf = PdfDocument.Open(path))
            {
                foreach (var page in pdf.GetPages())
                {
                    // Either extract based on order in the underlying document with newlines and spaces.
                    var text = ContentOrderTextExtractor.GetText(page);

                    // Or based on grouping letters into words.
                    var otherText = string.Join(" ", page.GetWords());

                    // Or the raw text of the page's content stream.
                    var rawText = page.Text;
                    result.Append(text);

                }

            }
            return result.ToString();
        }
        public const string IgnoreDuringCompare = "~SKIP~";

        /// <summary>
        /// Exact match of one PDF file content to other
        /// </summary>
        /// <param name="value1">Content of PDF file to match</param>
        /// <param name="value2">Content of PDF file to match with</param>
        /// <returns>True if matched, else false</returns>
        public static bool EqualsWithIgnore(this string value1, string value2)
        {
            string regexPattern = "(.*?)";
            // If value is null set it to empty
            value1 = value1 ?? string.Empty;
            value2 = value2 ?? string.Empty;
            string input = string.Empty;
            string pattern = string.Empty;
            // Unify new lines symbols
            value1 = value1.Replace("\r\n", "\n");
            value2 = value2.Replace("\r\n", "\n");
            // If no one conains ignore string then compare directly
            if (!value1.Contains(IgnoreDuringCompare) &&
                !value2.Contains(IgnoreDuringCompare))
            {
                return value1.Equals(value2);
            }
            else if (value1.Contains(IgnoreDuringCompare))
            {
                pattern = Regex.Escape(value1).Replace(IgnoreDuringCompare, regexPattern);
                input = value2;
            }
            else if (value2.Contains(IgnoreDuringCompare))
            {
                pattern = Regex.Escape(value2).Replace(IgnoreDuringCompare, regexPattern);
                input = value1;
            }

            Match match = Regex.Match(input, pattern);
            return match.Success;
        }

        /// <summary>
        /// Match weather content of a PDF file is found in other
        /// </summary>
        /// <param name="value1">Content of PDF file to match</param>
        /// <param name="value2">Content of PDF file to match with</param>
        /// <returns>True if content of a PDF file is found in other, else false</returns>
        public static bool ContainsWithIgnore(this string value1, string value2)
        {
            string regexPattern = "(.*?)";
            // If value is null set it to empty
            value1 = value1 ?? string.Empty;
            value2 = value2 ?? string.Empty;
            string input = string.Empty;
            string pattern = string.Empty;
            // Unify new lines symbols
            value1 = value1.Replace("\r\n", "\n");
            value2 = value2.Replace("\r\n", "\n");
            // If no one conains ignore string then compare directly
            if (!value1.Contains(IgnoreDuringCompare) &&
                !value2.Contains(IgnoreDuringCompare))
            {
                return value1.Contains(value2);
            }
            else if (value1.Contains(IgnoreDuringCompare))
            {
                pattern = Regex.Escape(value1).Replace(IgnoreDuringCompare, regexPattern);
                input = value2;
            }
            else if (value2.Contains(IgnoreDuringCompare))
            {
                pattern = Regex.Escape(value2).Replace(IgnoreDuringCompare, regexPattern);
                input = value1;
            }

            Match match = Regex.Match(input, pattern);
            return match.Success;
        }

        /// <summary>
        /// Get page count of PDF file from Downloads
        /// </summary>
        /// <param name="fileName">PDF file name</param>
        /// <returns>Page count</returns>
        public static int GetPageCountOfFile(string fileName)
        {
            var path = System.IO.Path.Combine(dirPath, fileName);
            using (var pdf = PdfDocument.Open(path))
            {
              return  pdf.GetPages().Count();
            }
        }
    }
}