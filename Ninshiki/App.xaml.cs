using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using Windows.Graphics;
using Windows.Media.Ocr;

using GlobalHotKeys;
using GlobalHotKeys.Native.Types;

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

using Ninshiki.TextAnalysis;
using Ninshiki.Windows;

using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace Ninshiki;

public partial class App {

	public static HotKeyDefinition ActivationHotKeyDefinition { get; } =
		new(Key: VirtualKeyCode.KEY_Q,
			Modifiers: Modifiers.Control | Modifiers.Shift);

	#nullable disable
	public virtual InitializationWindow InitializationWindow { get; protected set; }
	public virtual TextSelectionOverlayWindow TextSelectionOverlayWindow { get; protected set; }
	#nullable enable

	public virtual HotKeyManager HotKeyManager { get; } =
		new();

	public virtual IRegistration? ActivationHotKeyRegistration { get; protected set; }

	public App() {

		InitializeComponent();
		
	}

	protected override void OnLaunched(LaunchActivatedEventArgs args) {
		
		DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();
		
		HotKeyManager.HotKeyPressed.Subscribe(onNext: hotKey => {

			this.Log(message: $"Received hotkey: {Enum.GetName(value: hotKey.Key)}; {Enum.GetName(value: hotKey.Modifiers)}");
			
			if(!ActivationHotKeyDefinition.Is(hotKey: hotKey)) {
				
				return;
				
			}
			
			dispatcherQueue.TryEnqueue(callback: () => {

				TextSelectionOverlayWindow.Toggle();
				
			});

		});

		InitializationWindow = new InitializationWindow();
		TextSelectionOverlayWindow = new TextSelectionOverlayWindow();
		
		InitializationWindow.InitializationCompleted +=
			(InitializationWindow.InitializationResult result) => {

				switch(result) {

					case InitializationWindow.InitializationResult.Unknown:
					case InitializationWindow.InitializationResult.Cancelled: {

						Exit();
						
						break;

					}
					
					case InitializationWindow.InitializationResult.Success: {
						
						ActivationHotKeyRegistration =
							HotKeyManager.Register(key: ActivationHotKeyDefinition.Key,
													modifiers: ActivationHotKeyDefinition.Modifiers);

						InitializationWindow.Close();
						
						TrayIcon.Instance
								.Activate();
						
						break;

					}

				}

			};
		
		TextSelectionOverlayWindow.OnTextSelected += async (RectInt32 selection) => {

			this.Log(message: "Starting selection processing...");
			
			int NormalizeLength(int value) =>
				value < 50 ? value + 50 : value;
			
			using Bitmap screenShot =
				new(width: NormalizeLength(value: selection.Width),
					height: NormalizeLength(value: selection.Height));
			
			this.Log(message: $"> Graphic size: ({screenShot.Width}; {screenShot.Height})");
			
			this.Log(message: "> Capturing screenshot...");

			using(Graphics graphics = Graphics.FromImage(image: screenShot)) {
				
				graphics.CopyFromScreen(upperLeftSource: new Point(x: selection.X,
																	y: selection.Y),
										upperLeftDestination: Point.Empty,
										blockRegionSize: new Size(width: selection.Width,
																	height: selection.Height));
				
				this.Log(message: ">>> Screenshot captured");
				
			}
			
#if DEBUG
			Clipboard.SetImage(image: screenShot);
			this.Log(message: "> Screenshot copied to clipboard");
#endif

			this.Log(message: "> Recognizing text...");

			OcrResult? ocrResult =
				await OCR.Instance
							.RecognizeAsync(screenShot: screenShot);

			this.Log(message: $">>> Text recognized: {ocrResult?.Text}");
			
			this.Log(message: "> Showing results window...");
			
			JapaneseTextAnalysisWindow recognitionResultsWindow = new() {
				
				WordSequences =
					ocrResult?.Lines
								.Select(selector: (OcrLine ocrLine) =>
													JapaneseTextAnalyzer.Instance
																		.ParseString(text: ocrLine.Text))
								.ToList() ??
						[]
				
			};
			
			recognitionResultsWindow.Activate();
			
			recognitionResultsWindow.AppWindow
									.Move(position: new PointInt32(_X: selection.X,
																	_Y: selection.Y));

			this.Log(message: "> Done!");
			
		};
		
		InitializationWindow.Activate();
		TextSelectionOverlayWindow.Activate();
		
		TextSelectionOverlayWindow.AppWindow
									.Hide();
		
	}

	public virtual void Shutdown() {

		HotKeyManager.Dispose();
		TrayIcon.Instance
				.Deactivate();
		
		Exit();

	}

	public record HotKeyDefinition(VirtualKeyCode Key,
									Modifiers Modifiers) {

		public virtual bool Is(HotKey hotKey) =>
			hotKey.Key == Key && hotKey.Modifiers == Modifiers;

	}

}