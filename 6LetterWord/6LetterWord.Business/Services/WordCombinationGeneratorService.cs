using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business.Services;

public interface IWordCombinationGeneratorService {
  IEnumerable<int> GetLengths();
  IEnumerable<string> GenerateCombinations(IEnumerable<int> lengths);
}

public class WordCombinationGeneratorService : IWordCombinationGeneratorService {
  private readonly ILogger<WordCombinationGeneratorService> _logger;
  private readonly IFileReaderService _fileReaderService;
  private readonly int _maxWordLength;
  private readonly Dictionary<int, HashSet<string>> _combinations;

  public WordCombinationGeneratorService(IConfiguration configuration,
    ILogger<WordCombinationGeneratorService> logger,
    IFileReaderService fileReaderService) {
    _logger = logger;
    _fileReaderService = fileReaderService;
    _maxWordLength = configuration.GetValue<int>("MaxWordLength", 6);
    _combinations = new Dictionary<int, HashSet<string>>();
    LoadCombinations();
  }

  private void LoadCombinations() {
    var fileContent = _fileReaderService.ReadInputFile();

    foreach (var line in fileContent) {
      var cleanedLine = CleanWord(line);
      if (ShouldSkipWord(cleanedLine)) continue;

      var length = cleanedLine.Length;
      if (!_combinations.ContainsKey(length)) {
        _combinations[length] = [];
      }

      _combinations[length].Add(cleanedLine);
    }

    _logger.LogInformation("Loaded combinations for lengths: {Keys}", string.Join(", ", _combinations.Keys));
  }

  private string CleanWord(string word) {
    var result = word;
    result = result.ToLower();
    result = result.Trim();
    // Apply other cleaning rules as needed
    return result;
  }

  private bool ShouldSkipWord(string word) {
    return string.IsNullOrEmpty(word) || word.Length > _maxWordLength;
  }

  public IEnumerable<string> GenerateCombinations(IEnumerable<int> order) {
    var orderList = order.ToList();

    if (orderList.Count == 0) {
      _logger.LogWarning("Order is empty, returning empty result");
      return [];
    }

    foreach (var length in orderList.Where(length => !_combinations.ContainsKey(length))) {
      _logger.LogWarning("No words found for length {Length}, returning empty result", length);
      return [];
    }

    // Start recursive generation
    var result = GenerateCombinationsRecursive(orderList, 0, "").ToList();

    _logger.LogInformation("Generated {Count} combinations for order {Order}", result.Count, order);
    return result;
  }

  private IEnumerable<string> GenerateCombinationsRecursive(List<int> order, int currentIndex, string currentCombination) {
    // Base case: if we've processed all lengths in the order
    if (currentIndex == order.Count) {
      return new List<string> { currentCombination };
    }

    var result = new List<string>();
    var currentLength = order[currentIndex];
    var wordsForCurrentLength = _combinations[currentLength];

    // For each word of the current length, recursively generate combinations with remaining lengths
    foreach (var word in wordsForCurrentLength) {
      var newCombination = currentCombination + word;
      var recursiveResults = GenerateCombinationsRecursive(order, currentIndex + 1, newCombination);
      result.AddRange(recursiveResults);
    }

    return result;
  }

  public IEnumerable<int> GetLengths() {
    return _combinations.Keys;
  }
}