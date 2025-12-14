using System;
using System.Diagnostics;

namespace Ninshiki;

public static class Logger {

	public static void Log(this object source, string message) {
		
		Debug.WriteLine(message: $"[{DateTime.Now.ToShortTimeString()}] [{source}] {message}");
		
	}

}