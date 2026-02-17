using System.Net;
using _6LetterWord.Business;
using _6LetterWord.Business.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<Program>();
logger.LogInformation("Starting 6LetterWord Console Application...");
try {
  IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) => {
      config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
      config.AddUserSecrets<Program>();
    })
    .ConfigureServices((ctx, services) => {
      services.AddTransient<Application, Application>();
      services.AddSingleton<IWordValidatorService, WordValidatorService>();
      services.AddSingleton<IFileReaderService, FileReaderService>();
      services.AddSingleton<IWordCombinationGeneratorService, WordCombinationGeneratorService>();
    })
    .Build();

  var app = host.Services.GetRequiredService<Application>();
  app.Run();
}
catch (Exception e) {
  logger.LogError(e, "An error occurred while running the application.");
  throw;
}