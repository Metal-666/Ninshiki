using System.Collections.Generic;
using System.Linq;

using Ninshiki.TextAnalysis.Linguistics.POS;

namespace Ninshiki.TextAnalysis.Linguistics;

public class Word {

	public virtual List<Morpheme> Morphemes { get; set; } =
		[];
	public virtual WordDefinition? Definition { get; set; }
	public virtual WordReading? Reading { get; set; }
	public virtual string? ReadingAlt { get; set; }

	public virtual PartOfSpeechBase? PartOfSpeech { get; set; }
	
	public virtual IEnumerable<Grapheme> Graphemes =>
		Morphemes.SelectMany(selector: (Morpheme morpheme) =>
										morpheme.Graphemes);
	public virtual string Lemma =>
		Morphemes.First()
					.BaseForm;

	public virtual IEnumerable<Morpheme> Affixes =>
		Morphemes.Skip(count: 1);
	
	public override string ToString() =>
		string.Concat(values: Morphemes);

}