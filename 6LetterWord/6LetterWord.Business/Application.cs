using _6LetterWord.Business.Services;
using _6LetterWord.Data.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business;

public class Application(ILogger<Application> logger, IConfiguration configuration, IWordCombinationGeneratorService combinationGenerator, IWordValidatorService wordValidatorService) {
  public void Run() {
    logger.LogInformation("Application logic started");
    var maxWordLength = configuration.GetValue<int>("MaxWordLength", 6);
    var candiateLenghts = combinationGenerator.GetLengths().ToList();
    var possiblePermutationOfLetters = PermutationService.FindFor(candiateLenghts, maxWordLength);
    logger.LogInformation("Generated {Count} possible permutations of letters", possiblePermutationOfLetters.Count);
    
    var results = new List<CombinationResult>();
    
    foreach (var combination in possiblePermutationOfLetters) {
      var generatedWords = combinationGenerator.GenerateCombinations(combination);
      // foreach (var word in generatedWords) {
      //   if (!wordValidatorService.IsValidWord(word.CombinedWord)) {
      //     logger.LogWarning("Invalid word: {Word}", word);
      //   }
      // }

      results.AddRange(generatedWords);
    }

    foreach (var result in results) {
      logger.LogInformation("Valid combination: {Combination} => {Word}", result.WordParts.Aggregate((a, b) => $"{a} + {b}"), result.CombinedWord);
    }
  }
} 