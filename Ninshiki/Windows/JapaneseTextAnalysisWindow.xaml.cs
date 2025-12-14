using System.Collections.Generic;
using System.Threading.Tasks;

using Windows.Graphics;

using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

using Ninshiki.Controls;
using Ninshiki.TextAnalysis.Linguistics;

using Clipboard = System.Windows.Clipboard;
using RoutedEventArgs = Microsoft.UI.Xaml.RoutedEventArgs;

namespace Ninshiki.Windows;

public partial class JapaneseTextAnalysisWindow {

	public virtual List<WordSequence> WordSequences { get; set; } =
		[];
	public virtual Dictionary<Word, WordDetailsControl> WordDetailsControls { get; set; } =
		[];
	
	public JapaneseTextAnalysisWindow() {
		
		InitializeComponent();
		
		AppWindow.TitleBar.PreferredTheme =
			TitleBarTheme.UseDefaultAppMode;

		AppWindow.Resize(size: new SizeInt32(_Width: 700,
												_Height: 500));

		DispatcherQueue.TryEnqueue(callback: () => {
			
			foreach(WordSequence wordSequence in WordSequences) {

				foreach(Word word in wordSequence) {
			
					WordDetailsControl wordDetailsControl = new() {
			
						Word =
							word
			
					};

					WordDetailsControls[key: word] = wordDetailsControl;

				}
				
				WordSequenceControl wordSequenceControl = new() {
					
					WordSequence =
						wordSequence
					
				};

				wordSequenceControl.OnWordHoverStarted +=
					UpdateDetailsPanel;
				// wordSequenceControl.OnWordHoverFinished +=
				// 	(Word _) => UpdateDetailsPanel(word: null);
				
				WordSequencePanel.Children
									.Add(item: wordSequenceControl);

			}

			ShowReadingItem.IsChecked =
				Settings.Instance
						.AnalysisResultsShowReading;
			ShowRomajiItem.IsChecked =
				Settings.Instance
						.AnalysisResultsShowRomaji;

		});

	}

	protected virtual void UpdateDetailsPanel(Word? word) {

		WordDetailsPanel.Background =
			null;
		WordDetailsPanel.Child =
			null;
		
		if(word == null) {

			return;

		}

		WordDetailsPanel.Background =
			new AcrylicBrush {
				
				TintColor =
					Colors.Black,
				Opacity =
					0.1,
				TintLuminosityOpacity =
					0.1
				
			};

		if(WordDetailsControls.TryGetValue(key: word,
											value: out WordDetailsControl? wordDefinitionControl)) {
			
			WordDetailsPanel.Child =
				wordDefinitionControl;

		}
		
	}
	
	protected virtual void CopyTextButton_OnClick(object sender, RoutedEventArgs e) =>
		Clipboard.SetText(text: string.Join(separator: '\n',
											values: WordSequences));

	protected virtual async void ShowReadingItem_OnClick(object sender, RoutedEventArgs e) {

		if(sender is not ToggleMenuFlyoutItem toggleMenuFlyoutItem) {
			
			return;
			
		}

		Settings.Instance
				.AnalysisResultsShowReading =
			toggleMenuFlyoutItem.IsChecked;

		await SaveSettings();

	}

	protected virtual async void ShowRomajiItem_OnClick(object sender, RoutedEventArgs e) {

		if(sender is not ToggleMenuFlyoutItem toggleMenuFlyoutItem) {
			
			return;
			
		}

		Settings.Instance
				.AnalysisResultsShowRomaji =
			toggleMenuFlyoutItem.IsChecked;

		await SaveSettings();

	}

	protected virtual async Task SaveSettings() {
		
		await Settings.Instance
						.Save();

		JapaneseTextAnalysisWindow japaneseTextAnalysisWindow =
			new() {
				
				WordSequences =
					WordSequences
				
			};
		
		japaneseTextAnalysisWindow.Activate();
		
		japaneseTextAnalysisWindow.AppWindow
									.Move(position: AppWindow.Position);
		
		Close();
		
	}

}