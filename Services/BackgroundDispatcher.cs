using System.Threading.Channels;
using FileReader.Models;

namespace FileReader.Services
{
    public class BackgroundDispatcher : BackgroundService
    {
        public readonly string FILETOOLARGE_ERROR_MSG = "Requested line is beyond the end of the file.";
        public readonly string CANCELEDREQUEST_ERROR_MSG = "Request was cancelled.";
        
        private readonly Channel<(string, int)> _channel = Channel.CreateUnbounded<(string, int)>();
        private readonly IRequestManager _requestManager;
        private readonly IFileReaderAndIndexer _fileReaderAndIndexer;

        public BackgroundDispatcher(
            IRequestManager requestManager,
            IFileReaderAndIndexer fileReaderAndIndexer)
        {
            _requestManager = requestManager;
            _fileReaderAndIndexer = fileReaderAndIndexer;
        }

        public async Task EnqueueRequestAsync(string requestId, int lineNumber)
        {
            await _channel.Writer.WriteAsync((requestId, lineNumber));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var (requestId, lineNumber) in _channel.Reader.ReadAllAsync())
            {
                if (stoppingToken.IsCancellationRequested)
                {
                    _requestManager.CompleteRequest(requestId, new LineReaderResponse(string.Empty, CANCELEDREQUEST_ERROR_MSG));
                }
                else
                {
                    var lineRead = string.Empty;
                    try
                    {
                        lineRead = _fileReaderAndIndexer.ReadLineAt(lineNumber) ?? string.Empty;
                        _requestManager.CompleteRequest(requestId, new LineReaderResponse(lineRead));
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        var lineReaderResponse = new LineReaderResponse(string.Empty, FILETOOLARGE_ERROR_MSG);
                        lineReaderResponse.ErrorCode = 413;
                        _requestManager.CompleteRequest(requestId, lineReaderResponse);
                    }
                    catch (Exception ex)
                    {
                        _requestManager.CompleteRequest(requestId, new LineReaderResponse(string.Empty, $"Error reading line {lineNumber}: {ex.Message}"));
                    }
                }
            }
        }


    }
}
