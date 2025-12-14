using System;
using System.Collections.Generic;
using System.Linq;

using Windows.UI;

using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Controls;

public partial class WordControl {

	public virtual Word? Word { get; set; }

	protected virtual Color? BackgroundTint { get; set; }
	protected virtual Brush? NormalBackgroundBrush { get; set; }
	protected virtual Brush? HighlightBackgroundBrush { get; set; }
	
	public event Action? OnHoverStart;
	public event Action? OnHoverFinish;
	
	public WordControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			if(Word == null) {

				return;

			}
			
			List<Grapheme> graphemes =
				Word.Graphemes
					.ToList();
		
			int graphemeIndex = 0;

			if(Word.Reading != null) {
				
				foreach(Ruby ruby in Word.Reading) {
			
					GraphemicSequenceControl graphemicSequenceControl =
						new() {
					
							Graphemes =
								graphemes[graphemeIndex..(graphemeIndex += ruby.Span)],
							Reading =
								ruby.Text
					
						};
			
					GraphemePanel.Children
									.Add(item: graphemicSequenceControl);
			
				}
				
			}
			
			if(graphemeIndex < graphemes.Count) {
			
				GraphemicSequenceControl graphemicSequenceControl =
					new() {
					
						Graphemes =
							graphemes[graphemeIndex..]
					
					};
			
				GraphemePanel.Children
								.Add(item: graphemicSequenceControl);
			
			}
			
			AltReadingText.Text =
				Word?.ReadingAlt;

			AltReadingText.Visibility =
				Settings.Instance.AnalysisResultsShowRomaji ?
					Visibility.Visible :
					Visibility.Collapsed;
			
			UpdateBackground(highlight: false);
			
		});

	}

	public virtual void UpdateBackground(bool highlight) {

		Root.Background =
			GetBackgroundBrush(highlight: highlight);

	}

	protected virtual Brush GetBackgroundBrush(bool highlight) {

		Brush CreateBrush(bool highlight) =>
			new AcrylicBrush {

				TintColor =
					Word?.PartOfSpeech?
							.Color ??
						Colors.Black,
				Opacity =
					highlight ? 1 : 0.5,
				TintOpacity =
					0.9,
				TintLuminosityOpacity =
					0.5

			};

		if(highlight) {
			
			return HighlightBackgroundBrush ??=
					CreateBrush(highlight: true);
			
		}

		return NormalBackgroundBrush ??=
				CreateBrush(highlight: false);
		
	}

	protected virtual void Root_OnPointerEntered(object sender, PointerRoutedEventArgs e) =>
		OnHoverStart?.Invoke();

	protected virtual  void Root_OnPointerExited(object sender, PointerRoutedEventArgs e) =>
		OnHoverFinish?.Invoke();

}