using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Lucene.Net.Analysis.Ja.Util;

using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.TextAnalysis;

public static class Utilities {

	public static List<Grapheme> GetGraphemes(string text) {
		
		List<Grapheme> graphemes = [];
		
		TextElementEnumerator textElementEnumerator =
			StringInfo.GetTextElementEnumerator(str: text);

		while(textElementEnumerator.MoveNext()) {
			
			graphemes.Add(item: new Grapheme {
				
				Text =
					textElementEnumerator.GetTextElement()
				
			});
			
		}

		return graphemes;
		
	}

	public static string HiraganaToKatakana(string input) {

		StringBuilder resultBuilder = new();

		foreach(char character in input) {

			if(character is < '\u3041' or > '\u3096') {

				resultBuilder.Append(value: character);

				continue;

			}

			resultBuilder.Append(value: (char) (character + 0x60));
			
		}

		return resultBuilder.ToString();

	}

	public static string KatakanaToRomaji(string input) =>
		ToStringUtil.GetRomanization(s: input);

	public static string HiraganaToRomaji(string input) =>
		KatakanaToRomaji(input: HiraganaToKatakana(input: input));

}