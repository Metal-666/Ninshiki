using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Lucene.Net.Analysis.Ja;
using Lucene.Net.Analysis.Ja.TokenAttributes;
using Lucene.Net.Analysis.Ja.Util;
using Lucene.Net.Analysis.TokenAttributes;

using Ninshiki.TextAnalysis.Furigana;
using Ninshiki.TextAnalysis.Linguistics;
using Ninshiki.TextAnalysis.Linguistics.Japanese;
using Ninshiki.TextAnalysis.Linguistics.POS;

namespace Ninshiki.TextAnalysis;

public partial class JapaneseTextAnalyzer {

	// public virtual Dictionary<string, PartOfSpeech> PartOfSpeechMapping { get; } =
	// 	new() {
	// 		
	// 		{ "名詞", PartOfSpeech.Noun },
	// 		{ "接頭詞", PartOfSpeech.Prefix },
	// 		{ "動詞", PartOfSpeech.Verb },
	// 		{ "形容詞", PartOfSpeech.Adjective },
	// 		{ "副詞", PartOfSpeech.Adverb },
	// 		{ "連体詞", PartOfSpeech.Adnominal },
	// 		{ "接続詞", PartOfSpeech.Conjunction },
	// 		{ "助詞", PartOfSpeech.Particle },
	// 		{ "助動詞", PartOfSpeech.AuxiliaryVerb },
	// 		{ "感動詞", PartOfSpeech.Interjection },
	// 		{ "記号", PartOfSpeech.Symbol },
	// 		{ "フィラー", PartOfSpeech.Filler },
	// 		{ "非言語音", PartOfSpeech.NonVerbal },
	// 		{ "語断片", PartOfSpeech.Fragment }
	// 		
	// 	};

	protected static JapaneseTextAnalyzer? instance;
	public static JapaneseTextAnalyzer Instance =>
		instance ??= new JapaneseTextAnalyzer();

	public virtual WordSequence ParseString(string text) {

		this.Log(message: $"Parsing japanese text: {text}");
		
		this.Log(message: "Fixing problems...");

		string fixedText =
			WhitespaceRegex().Replace(input: text,
										replacement: "");
		
		this.Log(message: $"> Normalized whitespaces: {fixedText}");

		fixedText =
			DashesRegex().Replace(input: fixedText,
									replacement: "ー");

		this.Log(message: $"> Normalized dashes: {fixedText}");

		using TextReader reader = new StringReader(s: fixedText);

		using JapaneseTokenizer tokenizer =
			new(input: reader,
				userDictionary: null,
				discardPunctuation: false,
				mode: JapaneseTokenizerMode.NORMAL);

		ICharTermAttribute charTermAttribute =
			tokenizer.AddAttribute<ICharTermAttribute>();
		IInflectionAttribute inflectionAttribute =
			tokenizer.AddAttribute<IInflectionAttribute>();
		IPartOfSpeechAttribute partOfSpeechAttribute =
			tokenizer.AddAttribute<IPartOfSpeechAttribute>();
		IBaseFormAttribute baseFormAttribute =
			tokenizer.AddAttribute<IBaseFormAttribute>();

		this.Log(message: "Tokenizing string...");

		List<Morpheme> morphemes = [];
		
		tokenizer.Reset();
		
		while(tokenizer.IncrementToken()) {

			this.Log(message: "> Found token");
			
#if DEBUG
			this.Log(message: $">>> Token info dump: {tokenizer.ReflectAsString(prependAttClass: true)}");
#endif

			string tokenText =
				charTermAttribute.ToString();
			
			this.Log(message: $">>> Token text: {tokenText}");

			string partOfSpeech =
				partOfSpeechAttribute.GetPartOfSpeech();

			this.Log(message: $">>> Part of speech: {partOfSpeech} | {ToStringUtil.GetPOSTranslation(s: partOfSpeech)}");

			string? inflectionType =
				inflectionAttribute.GetInflectionType();

			if(inflectionType != null) {
				
				this.Log(message: $">>> Inflection type: {inflectionType} | {ToStringUtil.GetInflectionTypeTranslation(s: inflectionType)}");
				
			}
			
			string? inflectionForm =
				inflectionAttribute.GetInflectionForm();

			if(inflectionForm != null) {
				
				this.Log(message: $">>> Inflection form: {inflectionForm} | {ToStringUtil.GetInflectedFormTranslation(s: inflectionForm)}");
				
			}

			string baseForm =
				baseFormAttribute.GetBaseForm();
				
			this.Log(message: $">>> Base form: {baseForm}");

			Morpheme morpheme;
			
			if(inflectionType == "サ変・スル") {

				morpheme =
					new Suru(text: tokenText);

			}
			
			else if(inflectionType == "特殊・タイ") {

				morpheme =
					new TaiSuffix();

			}
			
			else if(inflectionType == "特殊・デス") {

				morpheme =
					new Desu();

			}
			
			else if(inflectionType == "特殊・タ") {

				morpheme =
					new TaSuffix();

			}
			
			else if(inflectionType == "特殊・マス") {

				morpheme =
					new MasuSuffix(text: tokenText);

			}
			
			else if(partOfSpeech == "動詞-接尾") {

				morpheme =
					new VerbSuffix(text: tokenText,
									baseForm: baseForm);

			}
			
			else if(partOfSpeech == "助動詞" &&
					morphemes.LastOrDefault() is MasuSuffix) {

				morpheme =
					new MasenSuffix(text: tokenText);

				morphemes =
					morphemes.SkipLast(count: 1)
								.ToList();

			}

			else {

				morpheme =
					new Morpheme(text: tokenText,
									baseForm: baseForm);
				
				if(partOfSpeech.StartsWith(value: "助詞")) {

					morpheme.PartOfSpeech =
						new Particle();

				}
				
				else if(partOfSpeech.StartsWith(value: "名詞")) {
					
					if(partOfSpeech.StartsWith(value: "名詞-代名詞")) {
					
						morpheme.PartOfSpeech =
							new Pronoun();

					}
					
					else if(partOfSpeech == "名詞-サ変接続") {

						morpheme.PartOfSpeech =
							new VerbalNoun();

					}
			
					else {

						morpheme.PartOfSpeech =
							new Noun();

					}
					
				}
			
				/*else if(partOfSpeechString.StartsWith(value: "助動詞")) {

					morpheme =
						new AuxiliaryVerb(text: tokenText);

				}*/
			
				else if(partOfSpeech.StartsWith(value: "動詞")) {

					morpheme.PartOfSpeech =
						new Verb();

				}
			
				else if(partOfSpeech.StartsWith(value: "副詞")) {

					morpheme.PartOfSpeech =
						new Adverb();

				}
				
				else if(partOfSpeech.StartsWith(value: "形容詞")) {
					
					morpheme.PartOfSpeech =
						new Adjective();

				}
				
				else if(partOfSpeech.StartsWith(value: "接頭詞")) {
					
					morpheme.PartOfSpeech =
						new Affix();

				}
				
				else if(partOfSpeech.StartsWith(value: "感動詞")) {
					
					morpheme.PartOfSpeech =
						new Interjection();

				}
				
			}
			
			this.Log(message: $">>> Mapped to: {morpheme.GetType().Name}:{morpheme.PartOfSpeech?.GetType().Name}");
			
			morphemes.Add(item: morpheme);
			
		}
		
		tokenizer.End();
		
		this.Log(message: "> Finished tokenizing string");
		
		this.Log(message: "Determining words...");
		
		List<Word> words = [];

		Queue<Morpheme> morphemeQueue = new(collection: morphemes);

		while(morphemeQueue.TryDequeue(result: out Morpheme? morpheme)) {

			if(words.Count != 0) {
				
				Word lastWord = words.Last();

				bool extendedLastWord = false;

				if(lastWord.PartOfSpeech is VerbalNoun &&
					morpheme is Suru) {

					lastWord.PartOfSpeech = new Verb();
					
					lastWord.Morphemes
							.Add(item: morpheme);

					extendedLastWord = true;

				}
				
				else if(lastWord.PartOfSpeech is Verb &&
							morpheme is TaSuffix or
											TaiSuffix or
											MasuSuffix or
											MasenSuffix or
											VerbSuffix) {

					lastWord.Morphemes
							.Add(item: morpheme);

					extendedLastWord = true;

				}

				if(extendedLastWord) {
					
					this.Log(message: $"> Extended previous word '{lastWord}' with morpheme '{morpheme}'!");

					continue;
					
				}

			}
			
			Word word = new();
			
			word.Morphemes
				.Add(item: morpheme);

			word.PartOfSpeech =
				morpheme.PartOfSpeech;

			this.Log(message: $"> Detected word: {word}");
			
			words.Add(item: word);

		}

		this.Log(message: "> Done!");
		
		this.Log(message: "Searching for word definitions...");

		foreach(Word word in words) {

			string lemma = word.Lemma;

			List<WordDefinition> definitions =
				JapaneseDictionary.Instance
									.FindDefinitions(word: lemma);

			if(definitions.Count == 0) {
				
				this.Log(message: $"> Failed to find definitions for word '{word}' ({lemma})!");
				
				continue;
				
			}

			WordDefinition bestDefinition =
				definitions.OrderBy(keySelector: (WordDefinition wordDefinition) =>
													wordDefinition.Priorities
																	.Contains(item: "spec1") ?
														1 :
														wordDefinition.HasPriority ?
															5 :
															10)
							.ThenBy(keySelector: (WordDefinition wordDefinition) =>
													wordDefinition.IsKanjiMatch(word: lemma) ?
														1 :
														!wordDefinition.HasKanji ?
															5 :
															10)
							.ThenBy(keySelector: (WordDefinition wordDefinition) =>
													wordDefinition.Readings
																	.IndexOf(item: lemma))
							.First();

			word.Definition = bestDefinition;

		}

		this.Log(message: "> Done!");

		this.Log(message: "Searching for furigana...");
		
		foreach(Word word in words) {

			FuriganaDefinitionEntry? furigana =
				JapaneseDictionary.Instance
									.FindFurigana(text: word.Lemma);

			if(furigana == null) {
				
				this.Log(message: $"Failed to find furigana for word '{word}' ({word.Lemma})!");

				// word.Reading.Add(item: new Ruby {
				// 	
				// 	Span =
				// 		word.Graphemes
				// 			.Count()
				// 	
				// });
				
				continue;
				
			}

			word.Reading =
				new WordReading() {
					
					Text =
						furigana.Reading
					
				};

			foreach(FuriganaReading furiganaReading in furigana.Furigana) {
				
				word.Reading
					.Add(item: new Ruby() {
						
						Text =
							furiganaReading.Rt,
						Span =
							furiganaReading.Ruby
											.Length
						
					});
				
			}

			this.Log(message: $"> Found furigana for word '{word}' ({word.Lemma}): {string.Join(separator: " + ",
																								values: furigana.Furigana
																													.Select(selector: (FuriganaReading furiganaReading) =>
																																		furiganaReading.Rt ?? furiganaReading.Ruby))}");

		}

		this.Log(message: "> Done!");
		
		this.Log(message: "Generating romaji...");

		foreach(Word word in words) {

			string reading =
				word.Reading?.Text ??
					word.ToString();

			string romaji =
				Utilities.HiraganaToRomaji(input: reading);
			
			word.ReadingAlt =
				romaji;
			
			this.Log(message: $"'{reading}' -> '{romaji}'");

		}

		this.Log(message: "> Done!");

		return new WordSequence(words: words);

	}

	[GeneratedRegex(pattern: @"\s+")]
	public static partial Regex WhitespaceRegex();
	
	[GeneratedRegex(pattern: @"[-]+")]
	public static partial Regex DashesRegex();
	
}