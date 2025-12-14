using System;

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

using WinRT.Interop;

using WinUIEx;

namespace Ninshiki;

public static class WindowExtensions {

	public static void MakeOverlayWindow(this Window window) {
		
		IntPtr windowHandle = WindowNative.GetWindowHandle(target: window);

		HwndExtensions.SetWindowStyle(hWnd: windowHandle,
										newStyle: WindowStyle.TiledWindow);

		window.SystemBackdrop = new TransparentTintBackdrop();

		OverlappedPresenter presenter =
			window.AppWindow.Presenter as OverlappedPresenter ?? OverlappedPresenter.Create();

		presenter.IsAlwaysOnTop = true;
		presenter.IsResizable = false;
		presenter.IsMaximizable = false;
		presenter.IsMinimizable = false;
		presenter.SetBorderAndTitleBar(hasBorder: false,
										hasTitleBar: false);

		window.AppWindow
				.SetPresenter(appWindowPresenter: presenter);
		
		window.AppWindow
				.IsShownInSwitchers = false;
		
	}

	public static void DisableHitTesting(this Window window) {
		
		IntPtr windowHandle = WindowNative.GetWindowHandle(target: window);

		HwndExtensions.SetExtendedWindowStyle(hWnd: windowHandle,
												newStyle: ExtendedWindowStyle.Transparent |
															ExtendedWindowStyle.Layered |
															ExtendedWindowStyle.TopMost);
		
	}

}