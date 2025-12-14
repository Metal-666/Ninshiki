using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;

using Windows.Storage;
using Windows.Storage.Streams;

using Microsoft.UI.Xaml;

using NotifyIconEx;

namespace Ninshiki;

public class TrayIcon {

	protected static TrayIcon? instance;
	public static TrayIcon Instance =>
		instance ??= new TrayIcon();
	
	protected virtual Icon? Icon { get; set; }
	
	protected virtual NotifyIcon? NotifyIcon { get; set; }

	public virtual async Task Initialize() {
		
		StorageFile file =
			await StorageFile.GetFileFromApplicationUriAsync(uri: new Uri(uriString: "ms-appx:///Assets/TrayIcon.ico"));

		using IRandomAccessStreamWithContentType? raStream =
			await file.OpenReadAsync();

		await using Stream stream =
			raStream.AsStreamForRead();

		Icon =
			new Icon(stream: stream);

		NotifyIcon.Theme = NotifyIconTheme.System;

	}

	public virtual void Activate() {
		
		Deactivate();

		if(Icon == null) {

			this.Log(message: "Failed to activate tray icon: Icon object is null!");
			
			return;

		}

		NotifyIcon = new NotifyIcon {
			
			Icon = Icon
			
		};
		
		NotifyIcon.AddMenu(text: "Exit Ninshiki",
							onClick: (_, _) =>
										(Application.Current as App)?.Shutdown());
		
	}

	public virtual void Deactivate() {
		
		NotifyIcon?.Dispose();
		NotifyIcon = null;

	}

}