using System;
using System.ComponentModel;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

using Windows.Graphics;

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using Ninshiki.TextAnalysis;

namespace Ninshiki.Windows;

public partial class InitializationWindow {

	public event Action<InitializationResult>? InitializationCompleted;
	
	protected virtual BackgroundWorker? InitializationWorker { get; set; }
	protected virtual InitializationResult Result { get; set; } =
		InitializationResult.Unknown;
	
	public InitializationWindow() {
		
		InitializeComponent();
		
		ExtendsContentIntoTitleBar = true;

		AppWindow.Resize(size: new SizeInt32(_Width: 500,
												_Height: 300));

		OverlappedPresenter overlappedPresenter =
			OverlappedPresenter.Create();

		overlappedPresenter.IsResizable = false;
		overlappedPresenter.IsMaximizable = false;
		overlappedPresenter.IsMinimizable = false;
		
		AppWindow.SetPresenter(appWindowPresenter: overlappedPresenter);

	}

	protected virtual void InitializationWindow_OnActivated(object sender,
															WindowActivatedEventArgs args) {

		if(InitializationWorker != null) {

			return;

		}
		
		this.Log(message: "Beginning initialization...");
		
		InitializationWorker = new BackgroundWorker {
			
			WorkerReportsProgress = true,
			WorkerSupportsCancellation = true
			
		};

		InitializationWorker.DoWork += (object? sender, DoWorkEventArgs dweArgs) => {

			if(sender is not BackgroundWorker worker) {
				
				return;
				
			}

			bool CheckCancellation() {
				
				if(!worker.CancellationPending) {
					
					return false;
					
				}

				this.Log(message: "> Cancelling worker...");
				
				dweArgs.Result = InitializationResult.Cancelled;

				return true;

			}
			
			void ReportProgress(string message) =>
				worker.ReportProgress(percentProgress: -1,
										userState: new InitializationState(Message: message));

			async Task<bool> Stage(string message,
									bool allowFail,
									Func<Task> action) {
				
				ReportProgress(message: message);

				try {

					await action();
					
					ReportProgress(message: "[OK]");

				}

				catch(Exception e) {

					if(!allowFail) {

						ExceptionDispatchInfo.Capture(source: e)
												.Throw();

					}
					
					ReportProgress(message: "[FAIL]");

				}
				
				return CheckCancellation();

			}
			
			Task.Run(function: async () => {
				
				if(await Stage(message: "Loading settings...",
								allowFail: true,
								action: Settings.Load)) {

					return;

				}

				if(await Stage(message: "Initializing the OCR engine...",
								allowFail: false,
								action: () =>
											Task.Run(action: () =>
																OCR.Instance
																	.Initialize()))) {

					return;

				}
				
				if(await Stage(message: "Initializing Japanese dictionary...",
								allowFail: false,
								action: async () => {
									
									await foreach(JapaneseDictionary.InitializationStage initializationStage in
													JapaneseDictionary.Instance.Initialize()) {

										ReportProgress(message: $"> {initializationStage.Name}");

										if(CheckCancellation()) {

											return;

										}

									}
									
								})) {

					return;

				}
			
				if(await Stage(message: "Initializing the tray icon...",
								allowFail: false,
								action: TrayIcon.Instance
												.Initialize)) {

					return;

				}

				dweArgs.Result = InitializationResult.Success;

			}).Wait(); // <- HACK, ensures the worker doesn't complete early (workers don't like async I guess)

		};
		InitializationWorker.ProgressChanged += (object? _, ProgressChangedEventArgs pceArgs) => {

			string? message =
				(pceArgs.UserState as InitializationState)?.Message;

			if(message == null) {

				return;

			}
			
			WriteInitializationLog(message: message);

		};
		InitializationWorker.RunWorkerCompleted +=
			(object? _, RunWorkerCompletedEventArgs rwceArgs) => {

				if(rwceArgs.Cancelled) {

					// Possibly redundant but who knows
					Result = InitializationResult.Cancelled;

				}

				else if(rwceArgs.Error != null) {

					WriteInitializationLog(message: rwceArgs.Error
															.ToString());
					InitializationProgressBar.ShowError =
						true;

					Result = InitializationResult.Error;

				}

				else {
					
					Result =
						rwceArgs.Result == null ?
							InitializationResult.Unknown :
							(InitializationResult) rwceArgs.Result;
					
				}
				
				switch(Result) {

					case InitializationResult.Error: {

						InitializationProgressBar.ShowError = true;
						
						break;

					}
					
				}
				
				this.Log(message: $"> Worker finished. Result: {Enum.GetName(value: Result)}");

				InitializationCompleted?.Invoke(obj: Result);
				
			};
		
		InitializationWorker.RunWorkerAsync();
		
		this.Log(message: "> Worker started...");
		
	}

	protected virtual void InitializationWindow_OnClosed(object sender, WindowEventArgs weArgs) {

		switch(InitializationWorker) {
			
			case { IsBusy: true }: {

				this.Log(message: "Initialization cancellation requested");

				weArgs.Handled = true;

				InitializationWorker.CancelAsync();

				WriteInitializationLog(message: "Shutting down...");

				return;

			}
			
			case null: {

				return;

			}
			
			default: {
				
				InitializationWorker.Dispose();

				switch(Result) {

					case InitializationResult.Error: {

						(Application.Current as App)?.Shutdown();
				
						break;

					}
			
				}

				break;
				
			}
			
		}

	}
	
	protected virtual void WriteInitializationLog(string message) =>
		InitializationLogPanel.Children
								.Add(item: new TextBlock {
															
									Text =
										message
															
								});

	public enum InitializationResult {

		Unknown,
		Cancelled,
		Success,
		Error

	}
	
	public record InitializationState(string Message);

}