using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using Windows.Graphics;
using Windows.System;

using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

using DispatcherQueueTimer = Microsoft.UI.Dispatching.DispatcherQueueTimer;

namespace Ninshiki.Windows;

public partial class TextSelectionOverlayWindow {

	protected virtual DispatcherQueueTimer? RepeatingWindowPlacementTimer { get; set; }
	
	protected virtual bool IsSelecting { get; set; }
	protected virtual PointInt32 SelectionOrigin { get; set; }

	public event Func<RectInt32, Task>? OnTextSelected;
	
	public TextSelectionOverlayWindow() {
		
		InitializeComponent();

		// Doesn't fully work and there's nothing I can do about it
		this.MakeOverlayWindow();
		
	}

	public virtual void Start() {

		this.Log(message: "Activating selection window...");

		Stop();

		RepeatingWindowPlacementTimer = DispatcherQueue.CreateTimer();

		RepeatingWindowPlacementTimer.IsRepeating = true;
		RepeatingWindowPlacementTimer.Interval = TimeSpan.FromMilliseconds(value: 100);

		RepeatingWindowPlacementTimer.Tick += (_, _) => {

			Rectangle captureScreen =
				Screen.FromPoint(point: Cursor.Position)
						.Bounds;

			AppWindow.MoveAndResize(rect: new RectInt32(_X: captureScreen.X,
														_Y: captureScreen.Y,
														_Width: captureScreen.Width,
														_Height: captureScreen.Height));

			Frame.Width = Root.ActualWidth;
			Frame.Height = Root.ActualHeight;

		};
		
		RepeatingWindowPlacementTimer.Start();
		
		AppWindow.Show();

		this.Log(message: "Selection window activated");

	}
	
	public virtual void Stop() {
		
		IsSelecting = false;

		RepeatingWindowPlacementTimer?.Stop();

		Selection.Width = 0;
		Selection.Height = 0;
		
		AppWindow.Hide();
		
	}

	public virtual void Toggle() {

		if(Visible) {

			Stop();

		}

		else {
			
			Start();
			
		}
		
	}

	protected virtual void Root_OnPointerMoved(object sender, PointerRoutedEventArgs e) {

		if(!IsSelecting) {
			
			return;
			
		}

		int x1 = Cursor.Position.X;
		int y1 = Cursor.Position.Y;
		int x2 = SelectionOrigin.X;
		int y2 = SelectionOrigin.Y;

		int startX = Math.Min(val1: x1,
								val2: x2);
		int startY = Math.Min(val1: y1,
								val2: y2);

		int endX = Math.Max(val1: x1,
							val2: x2);
		int endY = Math.Max(val1: y1,
							val2: y2);

		Canvas.SetLeft(element: Selection,
						length: startX -
									AppWindow.Position.X);
		Canvas.SetTop(element: Selection,
						length: startY -
									AppWindow.Position.Y);

		Selection.Width = endX - startX;
		Selection.Height = endY - startY;

	}

	protected virtual void Root_OnPointerPressed(object sender, PointerRoutedEventArgs args) {

		PointerPointProperties pointerPointProperties =
			args.GetCurrentPoint(relativeTo: Root)
				.Properties;

		// Does not work while selection is active :(
		if(pointerPointProperties.IsRightButtonPressed) {

			this.Log(message: "Cancelled selection.");
			
			Stop();

			return;

		}
		
		SelectionOrigin =
			new PointInt32(_X: Cursor.Position.X,
							_Y: Cursor.Position.Y);

		this.Log(message: $"Began selecting. Origin: ({SelectionOrigin.X}; {SelectionOrigin.Y})");

		IsSelecting = true;

	}

	// ReSharper disable once AsyncVoidMethod
	protected virtual async void Root_OnPointerReleased(object sender, PointerRoutedEventArgs e) {

		if(!IsSelecting) {

			Stop();

			return;

		}
		
		RectInt32 selectionRect =
			new(_X: Convert.ToInt32(value: Canvas.GetLeft(element: Selection)) +
						AppWindow.Position.X,
				_Y: Convert.ToInt32(value: Canvas.GetTop(element: Selection)) +
						AppWindow.Position.Y,
				_Width: Convert.ToInt32(value: Selection.Width),
				_Height: Convert.ToInt32(value: Selection.Height));
		
		this.Log(message: $"Finished selecting. Selection: (({selectionRect.X}; {selectionRect.Y}); ({selectionRect.Width}; {selectionRect.Height}))");

		Stop();

		if(OnTextSelected == null) {

			return;

		}

		await OnTextSelected.Invoke(arg: selectionRect);
		
	}

	protected virtual void Root_OnKeyDown(object sender, KeyRoutedEventArgs e) {

		if(e.Key != VirtualKey.Escape) {

			return;

		}

		Stop();

	}

}