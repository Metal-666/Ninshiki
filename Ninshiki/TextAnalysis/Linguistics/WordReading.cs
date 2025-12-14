using System.Collections.Generic;

namespace Ninshiki.TextAnalysis.Linguistics;

public class WordReading : List<Ruby> {

	public virtual string Text { get; set; } =
		"";
	
}