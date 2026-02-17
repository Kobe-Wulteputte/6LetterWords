namespace _6LetterWord.Data.Models;

public class CombinationResult {
  public string CombinedWord { get; set; }
  public List<string> WordParts { get; set; }

  public override string ToString() {
    return CombinedWord;
  }
}