using FileReader.Models;
using FileReader.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace FileReader.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LinesController : ControllerBase
    {
        private readonly IRequestManager _requestManager;
        private readonly BackgroundDispatcher _processor;
        private readonly IMemoryCache _memoryCache;

        public LinesController(
            IRequestManager requestManager,
            BackgroundDispatcher processor,
            IMemoryCache memoryCache)
        {
            _requestManager = requestManager;
            _processor = processor;
            _memoryCache = memoryCache;
        }

        [HttpGet("{line}")]
        public async Task<IActionResult> Get(int line, CancellationToken cancellationToken, bool useCache = true)
        {
            
            if (line <= 0)
            {
                return BadRequest("Line must be a positive number.");
            }

            // use caching for frequently asked for file lines
            var cacheKey = $"LineAt{line}";
            LineReaderResponse? lineReaderResponse = null;

            if (!useCache || !_memoryCache.TryGetValue(cacheKey, out lineReaderResponse))
            {
                var requestId = _requestManager.CreateRequest();
                if (requestId == null)
                {
                    return BadRequest("Request not created.");
                }
                await _processor.EnqueueRequestAsync(requestId, line);
                lineReaderResponse = await _requestManager.WaitForResponseAsync(requestId, cancellationToken);

                // If a certain line gets requested frequently, cache gets extended.
                if (useCache)
                {
                    var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(1));
                    _memoryCache.Set(cacheKey, lineReaderResponse, cacheEntryOptions);
                }
            }
            if (lineReaderResponse == null)
            {
                return BadRequest("Unknown Error.");
            }
            if (!string.IsNullOrEmpty(lineReaderResponse.ErrorMessage))
            {
                if (lineReaderResponse.ErrorCode == 413)
                    return StatusCode(StatusCodes.Status413PayloadTooLarge, lineReaderResponse.ErrorMessage);

                return BadRequest(lineReaderResponse.ErrorMessage);
            }
            return Ok(lineReaderResponse.LineText);
        }

    }
}
