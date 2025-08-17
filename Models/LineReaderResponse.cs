namespace FileReader.Models
{
    public class LineReaderResponse
    {
        public LineReaderResponse(string lineText, string errorMessage = "")
        {
            LineText = lineText;
            ErrorMessage = errorMessage;
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ErrorCode = 400; // Generic error code for any error
            }
        }

        public string LineText { get; set; } = string.Empty;
        public int ErrorCode { get; set; } = 0;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
