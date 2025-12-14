namespace Ninshiki.TextAnalysis.Linguistics;

public record Grapheme {

	public virtual string Text { get; set; } = // <- forced to use a property with a setter because of a broken source generator
		"";
	
	public override string ToString() =>
		Text;
	
}