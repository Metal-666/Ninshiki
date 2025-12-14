using System.Collections.Generic;

using Windows.UI;

using Ninshiki.TextAnalysis.Linguistics.POS;

namespace Ninshiki.TextAnalysis.Linguistics;

public class Morpheme(string text,
						string? baseForm = null) {

	public virtual PartOfSpeechBase? PartOfSpeech { get; set; }
	
	protected readonly List<Grapheme> graphemes =
		Utilities.GetGraphemes(text: text);
	public virtual IEnumerable<Grapheme> Graphemes =>
		graphemes;

	public virtual Color? Color =>
		PartOfSpeech?.Color;
	
	public virtual string BaseForm =>
		baseForm ?? text;
	
	public override string ToString() =>
		text;
	
}