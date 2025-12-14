using System.Collections.Generic;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Controls;

public partial class GraphemicSequenceControl {

	public virtual List<Grapheme> Graphemes { get; set; } =
		[];
	public virtual string? Reading { get; set; }
	
	public GraphemicSequenceControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			ReadingText.Text = Reading;
			
			ReadingText.Visibility =
				Settings.Instance.AnalysisResultsShowReading ?
					Visibility.Visible :
					Visibility.Collapsed;
		
			foreach(Grapheme grapheme in Graphemes) {
			
				GraphemeControl graphemeControl = new() {
				
					Grapheme =
						grapheme
				
				};
			
				GraphemePanel.Children
								.Add(item: graphemeControl);
			
			}
			
		});

	}
	
	public virtual void SetBackground(Brush backgroundBrush) =>
		Root.Background = backgroundBrush;

}