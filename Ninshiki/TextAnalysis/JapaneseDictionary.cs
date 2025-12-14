using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

using Windows.Storage;
using Windows.Storage.Streams;

using Ninshiki.TextAnalysis.Furigana;

using Wacton.Desu.Enums;
using Wacton.Desu.Japanese;

namespace Ninshiki.TextAnalysis;

public class JapaneseDictionary {

	protected static JapaneseDictionary? instance;
	public static JapaneseDictionary Instance =>
		instance ??= new JapaneseDictionary();

	protected IEnumerable<IJapaneseEntry> Dictionary { get; set; } =
		[];
	protected IEnumerable<FuriganaDefinitionEntry> Furigana { get; set; } =
		[];

	public virtual bool IsInitialized { get; protected set; }
	
	public virtual async IAsyncEnumerable<InitializationStage> Initialize() {

		if(IsInitialized) {

			yield break;

		}

		{
			
			yield return new InitializationStage(Name: "Loading dictionary data...");

			Dictionary =
				await Wacton.Desu.Japanese.JapaneseDictionary.ParseEntriesAsync();
			
		}

		{
			
			yield return new InitializationStage(Name: "Loading furigana...");

			IRandomAccessStreamWithContentType? raStream = null;
			Stream? stream = null;

			try {

				try {

					StorageFile file =
						await StorageFile.GetFileFromApplicationUriAsync(uri: new Uri(uriString: "ms-appx:///Assets/JmdictFurigana.json"));

					raStream =
						await file.OpenReadAsync();
					stream =
						raStream.AsStreamForRead();

				}

				catch(Exception e) {

					throw new FuriganaDictionaryLoadException(innerException: e);

				}

				List<FuriganaDefinitionEntry>? furigana;

				try {
				
#pragma warning disable CA1869 // Doesn't matter since we are only deserializing once
					furigana =
						JsonSerializer.Deserialize<List<FuriganaDefinitionEntry>>(utf8Json: stream,
																					options: new JsonSerializerOptions {
																						
																						PropertyNameCaseInsensitive =
																							true
																						
																					});
#pragma warning restore CA1869
					
				}

				catch(Exception e) {

					throw new FuriganaDictionaryParseException(innerException: e);

				}

				Furigana =
					furigana ?? throw new FuriganaDictionaryParseException();

			}

			finally {

				raStream?.Dispose();

				if(stream != null) {
					
					await stream.DisposeAsync();
					
				}
				
			}

		}
		
		IsInitialized = true;
		
	}

	public virtual List<IJapaneseEntry> FindDefinition(string text) =>
		Dictionary.Where(predicate: (IJapaneseEntry entry) =>
										entry.Kanjis
												.Any(predicate: (IKanji kanji) =>
																	kanji.Text == text) ||
											(!entry.Kanjis.Any() &&
												entry.Readings
														.Any(predicate: (IReading reading) =>
																			reading.Text == text)))
					.ToList();

	/*public virtual Dictionary<string, List<IJapaneseEntry>> FindDefinitions(List<string> words) {

		// void InsertEntry(string word,
		// 					IJapaneseEntry entry,
		// 					Dictionary<string, List<IJapaneseEntry>> dictionary) {
		//
		// 	if(!dictionary.TryGetValue(key: word,
		// 								value: out List<IJapaneseEntry>? value)) {
		// 		
		// 		dictionary[key: word] =
		// 			value =
		// 				[];
		//
		// 	}
		//
		// 	value.Add(item: entry);
		// 	
		// }
		
		Dictionary<string, List<IJapaneseEntry>> kanjiResults = [];
		Dictionary<string, List<IJapaneseEntry>> kanjilessResults = [];
		Dictionary<string, List<IJapaneseEntry>> readingResults = [];

		foreach(string word in words) {

			kanjiResults[key: word] = [];
			kanjilessResults[key: word] = [];
			readingResults[key: word] = [];

		}
		
		foreach(IJapaneseEntry entry in Dictionary) {
			
			bool hasKanji = entry.Kanjis.Any();
			
			foreach(string word in words) {

				foreach(IReading reading in entry.Readings) {

					if(reading.Text != word) {
						
						continue;
						
					}

					if(hasKanji) {
						
						readingResults[key: word].Add(item: entry);
						
					}

					else {
						
						kanjilessResults[key: word].Add(item: entry);
						
					}

				}
				
				if(entry.Kanjis
						.Any(predicate: (IKanji kanji) =>
											kanji.Text == word)) {

					kanjiResults[key: word].Add(item: entry);
					
				}
				
			}
			
		}
		
		Dictionary<string, List<IJapaneseEntry>> results = [];

		foreach(string word in words) {

			if(kanjiResults[key: word].Count != 0) {

				results[key: word] = kanjiResults[key: word];
				
				continue;

			}
			
			if(kanjilessResults[key: word].Count != 0) {

				results[key: word] = kanjilessResults[key: word];
				
				continue;

			}
			
			if(readingResults[key: word].Count != 0) {

				results[key: word] = readingResults[key: word];
				
			}
			
		}

		return results;

	}*/

	/*public virtual Dictionary<string, IJapaneseEntry> FindDefinitions(List<string> words) {

		Dictionary<string, IJapaneseEntry> kanjiResults = [];
		Dictionary<string, IJapaneseEntry> kanjilessResults = [];
		Dictionary<string, IJapaneseEntry> readingResults = [];
		
		foreach(IJapaneseEntry entry in Dictionary) {

			for(int i = words.Count - 1; i >= 0; i--) {
				
				string word = words[index: i];

				if(entry.Kanjis
						.Any(predicate: (IKanji kanji) =>
											kanji.Text == word)) {

					kanjiResults[key: word] = entry;

					words =
						words.Where(predicate: (string existingWord) =>
												existingWord != word)
								.ToList();

					continue;

				}

				if(entry.Readings
						.All(predicate: (IReading reading) =>
											reading.Text != word)) {
					
					continue;
					
				}

				if(entry.Kanjis
						.Any()) {

					readingResults[key: word] = entry;

				}

				else {

					kanjilessResults[key: word] = entry;

				}

			}

			if(words.Count == 0) {

				break;

			}

		}
		
		Dictionary<string, IJapaneseEntry> results = [];

		void AddToResults(Dictionary<string, IJapaneseEntry> partialResults) {

			foreach(KeyValuePair<string, IJapaneseEntry> result in partialResults) {

				results.TryAdd(key: result.Key,
								value: result.Value);
				
			}
			
		}

		AddToResults(partialResults: kanjiResults);
		AddToResults(partialResults: kanjilessResults);
		AddToResults(partialResults: readingResults);

		return results;

	}*/

	public virtual List<WordDefinition> FindDefinitions(string word) =>
		Dictionary.Where(predicate: (IJapaneseEntry entry) =>
										entry.Kanjis
												.Any(predicate: (IKanji kanji) =>
																	kanji.Text == word) ||
											entry.Readings
													.Any(predicate: (IReading reading) =>
																		reading.Text == word))
					.Select(selector: (IJapaneseEntry entry) =>
										new WordDefinition(senses: entry.Senses
																		.Where(predicate: (ISense sense) =>
																							sense.Glosses
																									.All(predicate: (IGloss gloss) =>
																														gloss.Language
																																.TwoLetterCode == "en"))
																		.Select(selector: (ISense sense) =>
											new WordSense {
												
												Sense =
													string.Join(separator: "; ",
																values: sense.Glosses
																				.Select(selector: (IGloss gloss) =>
																									gloss.Term)),
												PartsOfSpeech =
													sense.PartsOfSpeech
															.Select(selector: (PartOfSpeech partOfSpeech) =>
																				partOfSpeech.Description)
															.ToList()
												
											})) {
											
											Kanji =
												entry.Kanjis
														.Select(selector: (IKanji kanji) =>
																			kanji.Text)
														.ToList(),
											Readings =
												entry.Readings
														.Select(selector: (IReading reading) =>
																			reading.Text)
														.ToList(),
											Priorities =
												entry.Kanjis
														.SelectMany(selector: (IKanji kanji) =>
																				kanji.Priorities)
														.Concat(second: entry.Readings
																				.SelectMany(selector: (IReading reading) =>
																										reading.Priorities))
														.Select(selector: (Priority priority) =>
																			priority.Code)
														.Distinct()
														.ToList()
											
										})
					.ToList();
	
	public virtual FuriganaDefinitionEntry? FindFurigana(string text) =>
		Furigana.FirstOrDefault(predicate: (FuriganaDefinitionEntry entry) =>
											entry.Text == text);
	
	public record InitializationStage(string Name);

	public abstract class JapaneseDictionaryInitializationExceptionBase(Exception? innerException = null) :
		Exception(message: null,
					innerException: innerException);

	public class FuriganaDictionaryLoadException(Exception? innerException = null) :
		JapaneseDictionaryInitializationExceptionBase(innerException: innerException);
	public class FuriganaDictionaryParseException(Exception? innerException = null) :
		JapaneseDictionaryInitializationExceptionBase(innerException: innerException);
	
}