using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business.Services;

public interface IFileReaderService {
  IEnumerable<string> ReadInputFile();
}

public class FileReaderService(ILogger<FileReaderService> logger, IConfiguration configuration) : IFileReaderService {
  private List<string>? _fileContent = null;

  public IEnumerable<string> ReadInputFile() {
    if (_fileContent != null) {
      logger.LogInformation("File content already loaded, returning cached content.");
      return _fileContent;
    }

    var inputFilePath = configuration["Path:Input"];
    if (string.IsNullOrEmpty(inputFilePath)) {
      throw new ArgumentException("Input file path is not configured.");
    }

    if (!File.Exists(inputFilePath)) {
      throw new FileNotFoundException($"The file at path {inputFilePath} was not found.");
    }

    var fileContent = File.ReadAllLines(inputFilePath);
    _fileContent = fileContent.ToList();
    logger.LogInformation("Loaded {Count} lines from {FilePath}", _fileContent.Count, inputFilePath);
    return _fileContent;
  }
}