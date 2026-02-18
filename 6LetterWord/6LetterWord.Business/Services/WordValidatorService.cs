using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business.Services;

public interface IWordValidatorService {
  bool IsValidWord(string word);
  bool PartialValidateWord(string word);
}

public class WordValidatorService : IWordValidatorService {
  private readonly HashSet<string> _validWords;
  private readonly HashSet<string> _prefixes;
  private readonly IFileReaderService _fileReaderService;
  private readonly ILogger<WordValidatorService> _logger;
  private readonly int _maxWordLength;

  public WordValidatorService(
    IConfiguration configuration,
    IFileReaderService fileReaderService,
    ILogger<WordValidatorService> logger) {
    var inputFilePath = configuration["Path:Input"];
    if (string.IsNullOrEmpty(inputFilePath)) {
      throw new ArgumentException("Input file path is not configured.");
    }

    _fileReaderService = fileReaderService;
    _logger = logger;
    _maxWordLength = configuration.GetValue<int>("MaxWordLength", 6);
    _validWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    _prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    LoadValidWords();
  }

  private void LoadValidWords() {
    var fileContent = _fileReaderService.ReadInputFile();
    foreach (var word in fileContent) {
      if (ShouldSkipWord(word)) continue;
      var cleanWord = CleanWord(word);
      _validWords.Add(cleanWord);
      for (int i = 1; i < cleanWord.Length; i++) {
        _prefixes.Add(cleanWord[..i]);
      }
    }

    _logger.LogInformation("Loaded {ValidWordsCount} valid words", _validWords.Count);
  }

  private string CleanWord(string word) {
    var result = word;
    result = result.ToLower();
    result = result.Trim();
    // Apply other cleaning rules as needed
    return result;
  }

  private bool ShouldSkipWord(string word) {
    return string.IsNullOrEmpty(word) || word.Length != _maxWordLength;
  }

  public bool IsValidWord(string word) {
    return _validWords.Contains(word);
  }

  public bool PartialValidateWord(string word) {
    // return _validWords.Any(validWord => validWord.StartsWith(word));
    return _prefixes.Contains(word);
  }
}