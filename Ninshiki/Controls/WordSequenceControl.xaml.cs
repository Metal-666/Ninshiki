using System;

using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Controls;

public partial class WordSequenceControl {

	public virtual WordSequence? WordSequence { get; set; }
	
	public event Action<Word>? OnWordHoverStarted;
	public event Action<Word>? OnWordHoverFinished;
	
	public WordSequenceControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			if(WordSequence == null) {

				return;

			}
		
			foreach(Word word in WordSequence) {

				WordControl wordControl = new() {
				
					Word =
						word
				
				};

				wordControl.OnHoverStart += () => {
				
					wordControl.UpdateBackground(highlight: true);
				
					OnWordHoverStarted?.Invoke(obj: word);
				
				};
				wordControl.OnHoverFinish += () => {
				
					wordControl.UpdateBackground(highlight: false);
				
					OnWordHoverFinished?.Invoke(obj: word);
				
				};
			
				Panel.Children
						.Add(item: wordControl);

			}
			
		});
		
	}

}