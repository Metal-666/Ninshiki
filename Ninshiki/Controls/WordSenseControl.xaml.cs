using Ninshiki.TextAnalysis;

namespace Ninshiki.Controls;

public partial class WordSenseControl {

	public virtual int Index { get; set; }
	public virtual WordSense? WordSense { get; set; }

	public WordSenseControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			if(WordSense == null) {
			
				return;
			
			}

			foreach(string partOfSpeech in WordSense.PartsOfSpeech) {

				PartOfSpeechDetailControl partOfSpeechDetailControl =
					new() {
						
						PartOfSpeech =
							partOfSpeech
						
					};
				
				PartsOfSpeechPanel.Children
									.Add(item: partOfSpeechDetailControl);
				
			}

			IndexText.Text =
				$"{Index}.";
			SenseText.Text =
				WordSense.Sense;
			
		});

	}
	
}