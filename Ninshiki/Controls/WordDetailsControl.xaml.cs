using Ninshiki.TextAnalysis;
using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Controls;

public partial class WordDetailsControl {

	public virtual Word? Word { get; set; }

	public WordDetailsControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			if(Word == null) {

				return;

			}

			LemmaText.Text =
				Word.Lemma;

			foreach(Morpheme affix in Word.Affixes) {

				AffixDetailControl affixDetailsControl = new() {
					
					Morpheme =
						affix
					
				};

				AffixDetailsPanel.Children
							.Add(item: affixDetailsControl);
				
			}
			
			if(Word.Definition == null) {
				
				return;
				
			}

			for(int i = 0; i < Word.Definition.Count; i++) {
			
				WordSense wordSense = Word.Definition[index: i];
			
				WordSenseControl wordSenseControl = new() {
			
					Index =
						i + 1,
					WordSense =
						wordSense
			
				};
			
				SensesPanel.Children
							.Add(item: wordSenseControl);
				
			}

			// for(int i = 0; i < Word.Definitions.Count; i++) {
			//
			// 	List<WordSense> wordSenses = Word.Definitions[index: i];
			//
			// 	WordSensesControl wordSensesControl = new() {
			//
			// 		Index =
			// 			i + 1,
			// 		WordSenses =
			// 			wordSenses
			//
			// 	};
			//
			// 	SensesPanel.Children
			// 				.Add(item: wordSensesControl);
			//
			// }
			
		});

	}
	
}