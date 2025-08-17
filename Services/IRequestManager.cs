using FileReader.Models;

namespace FileReader.Services
{
    public interface IRequestManager
    {
        public string CreateRequest();

        public Task<LineReaderResponse> WaitForResponseAsync(string requestId, CancellationToken cancellationToken);

        public void CompleteRequest(string requestId, LineReaderResponse result);
    }
}
