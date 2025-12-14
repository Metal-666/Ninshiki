using System.Collections.Generic;

namespace Ninshiki.TextAnalysis;

public class WordSense {

	public virtual string Sense { get; set; } =
		"";
	public virtual List<string> PartsOfSpeech { get; set; } =
		[];

	public override string ToString() =>
		Sense;

}