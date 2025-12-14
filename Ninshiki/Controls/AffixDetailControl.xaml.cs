using Microsoft.UI.Xaml;

using Ninshiki.TextAnalysis.Linguistics;
using Ninshiki.Windows;

namespace Ninshiki.Controls;

public partial class AffixDetailControl {

	public virtual Morpheme? Morpheme { get; set; }
	
	public AffixDetailControl() {
		
		InitializeComponent();

		DispatcherQueue.TryEnqueue(callback: () => {

			if(Morpheme == null) {

				return;

			}

			AffixText.Text =
				Morpheme.BaseForm;

		});

	}

	protected virtual void Button_OnClick(object sender, RoutedEventArgs e) {
		
		new WordDetailsWindow() {
			
			Word =
				Morpheme?.BaseForm
			
		}.Activate();
		
	}

}