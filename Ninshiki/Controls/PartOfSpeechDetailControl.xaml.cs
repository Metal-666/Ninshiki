using System.Collections.Generic;

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;

using Ninshiki.TextAnalysis.Linguistics.POS;

namespace Ninshiki.Controls;

public partial class PartOfSpeechDetailControl {

	public virtual string? PartOfSpeech { get; set; }

	protected virtual Dictionary<string, PartOfSpeechBase> POSMap { get; } = new() {
		
		{ "Adjective", new Adjective() },
		{ "Adverb", new Adverb() },
		{ "Copula", new Copula() },
		{ "Interjection", new Interjection() },
		{ "Noun", new Noun() },
		{ "Particle", new Particle() },
		{ "Prefix", new Affix() },
		{ "Pronoun", new Pronoun() },
		{ "Suffix", new Affix() },
		{ "Verb", new Verb() }
		
	};
	
	public PartOfSpeechDetailControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {

			if(PartOfSpeech == null) {

				return;

			}

			PartOfSpeechBase? partOfSpeech = null;

			foreach(KeyValuePair<string, PartOfSpeechBase> partOfSpeechPair in POSMap) {

				if(PartOfSpeech.StartsWith(value: partOfSpeechPair.Key)) {

					partOfSpeech = partOfSpeechPair.Value;

				}
				
			}

			Root.Background =
				new AcrylicBrush {
					
					TintColor =
						partOfSpeech?.Color ??
							Colors.Black,
					Opacity =
						0.5,
					TintOpacity =
						0.9,
					TintLuminosityOpacity =
						0.5
					
				};

			PartOfSpeechText.Text = PartOfSpeech;

		});

	}

}