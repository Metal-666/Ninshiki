using System.Collections.Generic;

namespace Ninshiki.TextAnalysis.Furigana;

public class FuriganaDefinitionEntry {

	public virtual required string Text { get; init; }
	public virtual required string Reading { get; init; }
	public virtual required List<FuriganaReading> Furigana { get; init; }

}