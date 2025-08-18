# FileReader

## How does your system work?

    The system is a .NET 8 application that provides a REST API to supply users access to specific lines to a fixed file by their line number. 
    It uses an index to quickly locate the byte offset of each line in the file, which allows for efficient reading without loading the entire file into memory. 
    The system also supports caching of frequently requested lines to improve performance. Cache uses slidding expiration so that most frequent asked for lines can stay cached for a longer amount of time.

    Every new request that is not found in the cache is schedulled for execution using a request manager in a first come first served basis.
    A background process checks whatever request is due to be answered next and executes it.
    Cached request are served imediatelly.

    There are 3 main services present in the system (besides the refered to chached service):
    - FileReader: This service is responsible creating the initial index that will allow to serve lines quickly andalso for reading the file and providing access to the requested lines.
    - RequestManager: This service manages incoming requests, schedules them for execution. It ensures that requests are processed in a first-come, first-served manner whithout over flooding the server if many request come at the same time.
    - BackgroundDispatcher: This service runs in the background, serving as an intermediary between scheduled requests and the FileReader service.

    It supports unit testing with xUnit and Moq on the controller logic and service interactions. 
    It is configured for self-contained, single-file deployment on Windows, allowing it to run without a separate .NET installation.


## How will your system perform with a 1 GB file? a 10 GB file? a 100 GB file? How will your system perform with 100 users? 10000 users? 1000000 users? 

    Due to development hardware limitations and free open source 3rd party tool limits, I was only able to test the system for up to 20GB file and 100 simultanious users.
    In order to put a little extra preassure on the system, I opted to add an extra parameter to the requested service to switch cache off and to better evaluate the internal process.
    Using ramp up tests up to 100 simultaneous users, the system responded with an average of 1ms for small files and caching to 3ms for 20GB files and no caching, with I believe to be a good performance as a whole.
    These tests reports are available in this solution 's repository under the `PerformanceReports` folder.
    Tests were made on a Windows 11 machine with a 12th Gen i9-12900H Intel processor, 32GB RAM and SSD storage.

## What documentation, websites, papers, etc did you consult in doing this assignment?

    I consulted the official Microsoft documentation for ASP.NET Core, particularly on using background services.
    I also made sure to check with GitHub Copilot for code evaluation and suggestions, which helped me refine the implementation.

## What third-party libraries or other tools does the system use? How did you choose each library or framework you used?

    I used Postman for benchmarking the system. I chose this tool because it was easy to configure and use.
    Although it had limitations in the number of users it could simulate, I thought that due to time constraints it would work well and allow me to assess the system's performance.
    Unit testing was done using xUnit and Moq for mocking dependencies.
    I also used an independent tool I created in the past for file generation.
    
## How long did you spend on this exercise? If you had unlimited more time to spend on this, how would you spend it and how would you prioritize each item?

    I spent about 2 to 3 hours analysing the problem and figuring out a solution I thought was efficient and flexible but also elegant and able to showcase my strengths as a programmer.
    The remaining time was spent on research for the correct components, implementation, testing and documentation.
    This took approximately 10 hours in total.

    If I had (maybe not unlimited), but a considerable amount of time to spend on this issue I would, first of all, try to test more scenarios, such as different construction for the files on the line average length, for example. There should be some performance implications on having a small index and then serving a huge amount of information at a time vs a very large index and serving a small amount of information.
    I would also consider acquiring external storage to test the system with larger files, such as 100GB. And also find (or implement) a tool that would allow me to simulate more than 100 users at a time and with it, testing the system under more stress.
    Depending on these test results, I could consider some improvements like the one mentioned below, such as batching requests and processing them together.
    Also some time could be dedicated to more more extensive error handling and logging, as well as more extensive unit testing to cover edge cases and ensure robustness.

## If you were to critique your code, what would you have to say about it?

    This system was created for a scenario that does not require first come first served processing.
    Although it can take some memory and time building the index, it tries not to overload server resources by using the request manager and the background dispatcher.
    For every scenario there should be a dedicated implementation taking into account available resources, expected composition of source files and expected number of simultanious users and request profile. 
    So, by all means, this is not a one-size-fits-all solution.

    One possible improvement could be maintain batches of requests ordered by line requested and process them together, reducing the overhead of individual file reads.
