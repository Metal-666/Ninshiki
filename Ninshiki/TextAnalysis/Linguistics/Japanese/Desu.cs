using Ninshiki.TextAnalysis.Linguistics.POS;

namespace Ninshiki.TextAnalysis.Linguistics.Japanese;

public class Desu() : Morpheme(text: "です") {

	public override PartOfSpeechBase? PartOfSpeech { get; set; } =
		new Copula();

}