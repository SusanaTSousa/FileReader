namespace FileReader.Services
{
    public interface IFileReaderAndIndexer
    {
        public void BuildIndex(string filePath);
        public string? ReadLineAt(int lineNumber);
    }

}
