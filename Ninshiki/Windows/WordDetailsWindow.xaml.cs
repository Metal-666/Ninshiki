using System.Linq;

using Windows.Graphics;

using Microsoft.UI.Windowing;

using Ninshiki.Controls;
using Ninshiki.TextAnalysis;
using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Windows;

public partial class WordDetailsWindow {
	
	public virtual string? Word { get; set; }
	
	public WordDetailsWindow() {
		
		InitializeComponent();
		
		AppWindow.TitleBar.PreferredTheme =
			TitleBarTheme.UseDefaultAppMode;

		AppWindow.Resize(size: new SizeInt32(_Width: 700,
												_Height: 500));

		DispatcherQueue.TryEnqueue(callback: () => {

			if(Word == null) {

				return;

			}

			Word? word =
				JapaneseTextAnalyzer.Instance
									.ParseString(text: Word)
									.FirstOrDefault();
				
			Content = new WordDetailsControl {
				
				Word =
					word
				
			};

		});

	}

}