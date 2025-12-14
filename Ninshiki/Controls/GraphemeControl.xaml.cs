using Ninshiki.TextAnalysis.Linguistics;

namespace Ninshiki.Controls;

public partial class GraphemeControl {

	public virtual Grapheme? Grapheme { get; set; }
	
	public GraphemeControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {
			
			if(Grapheme == null) {

				return;

			}

			GraphemeText.Text = Grapheme.Text;
			
		});

	}

}