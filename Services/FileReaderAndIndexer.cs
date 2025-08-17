using System.Text;
using System.Collections.Concurrent;

namespace FileReader.Services
{
    public class FileReaderAndIndexer : IFileReaderAndIndexer
    {
        private static readonly Encoding FILE_ENCODING = Encoding.ASCII; // As stated in the requirements, we are dealing with files using ASCII encoding.
        private static readonly string LINE_ENDING = @"\n";

        private readonly ConcurrentDictionary<int, long> _indexDictionary = new();
        private readonly string _filePath;

        public FileReaderAndIndexer(string filePath)
        {
            _filePath = filePath;
            BuildIndex(filePath);
        }

        /// <summary>
        /// Builds an index with the position of each line in the specified file.
        /// </summary>
        public void BuildIndex(string filePath)
        {
            _indexDictionary.Clear(); // We are dealing with just one file, so there should only be one index at a time.
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new StreamReader(fs, FILE_ENCODING))
            {
                long position = 0;
                int lineNumber = 1;

                while (!reader.EndOfStream)
                {
                    _indexDictionary[lineNumber] = position;
                    var ln = reader.ReadLine();
                    // starting position for the next line is the current position plus the length of the current line plus the line ending.
                    // If the line is null, it means we reached the end of the file.
                    position += ln == null ? fs.Position : ln.Length + LINE_ENDING.Length; //2 chars for \n;
                    lineNumber++;
                }
            }
        }

        public string? ReadLineAt(int lineNumber)
        {
            if (!_indexDictionary.ContainsKey(lineNumber))
                throw new ArgumentOutOfRangeException();

            if (!_indexDictionary.TryGetValue(lineNumber, out long byteOffset) || byteOffset < 0)
                throw new Exception();

            using (var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                fs.Seek(byteOffset, SeekOrigin.Begin);
                using (var reader = new StreamReader(fs, FILE_ENCODING, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true))
                {
                    return reader.ReadLine();
                }
            }
        }
    }
}
