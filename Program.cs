using FileReader.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

var filePath = args.Length > 0 ? args[0] : null;
if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
    throw new FileNotFoundException("File path must be provided and exist.", filePath);

builder.Services.AddSingleton<IFileReaderAndIndexer>(new FileReaderAndIndexer(filePath));

builder.Services.AddSingleton<IRequestManager>(new RequestManager());
builder.Services.AddSingleton<BackgroundDispatcher>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<BackgroundDispatcher>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
