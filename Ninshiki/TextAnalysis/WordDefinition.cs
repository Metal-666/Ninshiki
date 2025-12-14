using System.Collections.Generic;
using System.Linq;

namespace Ninshiki.TextAnalysis;

public class WordDefinition : List<WordSense> {

	//public virtual Language? Language { get; set; }

	public virtual List<string> Kanji { get; set; } =
		[];
	public virtual List<string> Readings { get; set; } =
		[];
	public virtual List<string> Priorities { get; set; } =
		[];

	public virtual bool HasKanji =>
		Kanji.Count != 0;
	public virtual bool HasPriority =>
		Priorities.Count != 0;
	
	public WordDefinition() { }
	
	public WordDefinition(IEnumerable<WordSense> senses) :
		base(collection: senses) { }

	public virtual bool IsKanjiMatch(string word) =>
		Kanji.Any(predicate: (string kanji) =>
								kanji == word);

}