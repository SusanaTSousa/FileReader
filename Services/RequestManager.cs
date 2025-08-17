using FileReader.Models;
using System.Collections.Concurrent;

namespace FileReader.Services
{
    public class RequestManager : IRequestManager
    {
        private readonly ConcurrentDictionary<string, TaskCompletionSource<LineReaderResponse>> _pendingRequests = new();

        public string CreateRequest()
        {
            var requestId = Guid.NewGuid().ToString();
            var tcs = new TaskCompletionSource<LineReaderResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingRequests[requestId] = tcs;
            return requestId;
        }

        public Task<LineReaderResponse> WaitForResponseAsync(string requestId, CancellationToken cancellationToken)
        {
            if (_pendingRequests.TryGetValue(requestId, out var tcs))
            {
                cancellationToken.Register(() =>
                {
                    tcs.TrySetCanceled();
                    _pendingRequests.TryRemove(requestId, out _);
                });
                return tcs.Task;
            }
            return Task.FromResult(new LineReaderResponse(string.Empty, "Internal error: Request ID not found."));
        }

        public void CompleteRequest(string requestId, LineReaderResponse result)
        {
            if (_pendingRequests.TryRemove(requestId, out var tcs))
            {
                tcs.TrySetResult(result);
            }
        }
    }
}
