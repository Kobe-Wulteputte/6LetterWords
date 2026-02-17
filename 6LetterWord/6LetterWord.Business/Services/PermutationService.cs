namespace _6LetterWord.Business.Services;

public static class PermutationService {
  public static List<List<int>> FindFor(List<int> candidates, int target) {
    var results = new List<List<int>>();
    AddLevel(candidates, target, [], 0, results);
    return results;
  }

  private static void AddLevel(
    List<int> candidates,
    int remaining,
    List<int> current,
    int currentSum,
    List<List<int>> results) {
    if (currentSum == remaining) {
      results.Add([..current]);
      return;
    }

    foreach (int num in candidates) {
      if (currentSum + num > remaining) continue;
      current.Add(num);
      AddLevel(candidates, remaining, current, currentSum + num, results);
      current.RemoveAt(current.Count - 1); // backtrack
    }
  }
}