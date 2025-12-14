using System.Collections.Generic;

namespace Ninshiki.TextAnalysis.Linguistics;

public class WordSequence : List<Word> {

	public WordSequence() { }
	
	public WordSequence(IEnumerable<Word> words) : base(collection: words) { }

	public override string ToString() =>
		string.Concat(values: this);

}