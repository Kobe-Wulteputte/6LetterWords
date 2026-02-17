using _6LetterWord.Business.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business;

public class Application(ILogger<Application> logger, IConfiguration configuration, IWordValidatorService wordValidator, IWordCombinationGeneratorService combinationGenerator) {
  public void Run() {
    logger.LogInformation("Application logic started");
    var maxWordLength = configuration.GetValue<int>("MaxWordLength", 6);
    var candiateLenghts = combinationGenerator.GetLengths().ToList();
    var possiblePermutationOfLetters = PermutationService.FindFor(candiateLenghts, maxWordLength);
    logger.LogInformation("Generated {Count} possible permutations of letters", possiblePermutationOfLetters.Count);
    foreach (var combination in possiblePermutationOfLetters) {
      var generatedWords = combinationGenerator.GenerateCombinations(combination);
      foreach (var word in generatedWords) {
        if (wordValidator.IsValidWord(word)) {
          logger.LogInformation("Found valid word: {Word}", word);
        }
      }
    }
  }
} 