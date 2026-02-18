using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using _6LetterWord.Business.Services;
using _6LetterWord.Data.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6LetterWord.Business;

public class Application(
  ILogger<Application> logger,
  IConfiguration configuration,
  IWordCombinationGeneratorService combinationGenerator) {
  public void Run() {
    logger.LogInformation("Application logic started");
    var sw = Stopwatch.StartNew();
    var maxWordLength = configuration.GetValue<int>("MaxWordLength", 6);
    var candidateLengths = combinationGenerator.GetLengths();
    var possiblePermutationOfLetters = PermutationService.FindFor(candidateLengths, maxWordLength);
    logger.LogInformation("Generated {Count} possible permutations of letters", possiblePermutationOfLetters.Count);

    var results = new ConcurrentBag<CombinationResult>();

    Parallel.ForEach(possiblePermutationOfLetters, combination => {
      var generatedWords = combinationGenerator.GenerateCombinations(combination);
      foreach (var generatedWord in generatedWords) {
        results.Add(generatedWord);
      }
    });
    sw.Stop();
    logger.LogInformation("Generated {Count} valid combinations in {ElapsedMilliseconds} ms", results.Count, sw.ElapsedMilliseconds);
    foreach (var result in results) {
      logger.LogInformation("{Combination}=>{Word}", result.WordParts.Aggregate((a, b) => $"{a}+{b}"), result.CombinedWord);
    }
  }
}