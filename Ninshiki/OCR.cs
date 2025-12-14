using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace Ninshiki;

public class OCR {

	protected static OCR? instance;
	public static OCR Instance =>
		instance ??= new OCR();

	public virtual Language TargetLanguage =>
		new(languageTag: "ja");
	
	protected virtual OcrEngine? OcrEngine { get; set; }
	
	/// <exception cref="OCRInitializationExceptionBase"></exception>
	public virtual void Initialize() {
		
		if(OcrEngine != null) {

			return;

		}
		
		this.Log(message: "Initializing OCR...");

		IReadOnlyList<Language>? availableRecognizerLanguages =
			OcrEngine.AvailableRecognizerLanguages;
		
		this.Log(message: $"> Supported languages: {string.Join(separator: ", ", values: availableRecognizerLanguages.Select(selector: language => $"{language.DisplayName} ({language.LanguageTag})"))}");

		if(!OcrEngine.IsLanguageSupported(language: TargetLanguage)) {

			throw new TargetLanguageNotSupported(language: TargetLanguage);
			
		}
		
		OcrEngine =
			OcrEngine.TryCreateFromLanguage(language: TargetLanguage);

	}

	public virtual async Task<OcrResult?> RecognizeAsync(Bitmap screenShot) {
		
		using MemoryStream screenShotStream = new();
			
		screenShot.Save(stream: screenShotStream,
						format: ImageFormat.Png);

		BitmapDecoder screenShotDecoder =
			await BitmapDecoder.CreateAsync(stream: screenShotStream.AsRandomAccessStream());

		SoftwareBitmap screenShotBitmap =
			await screenShotDecoder.GetSoftwareBitmapAsync();

		return await OcrEngine?.RecognizeAsync(bitmap: screenShotBitmap);
		
	}

	public abstract class OCRInitializationExceptionBase : Exception;

	public class TargetLanguageNotSupported(Language language) : OCRInitializationExceptionBase {

		public override string Message =>
			$"Language '{language.DisplayName} ({language.LanguageTag})' is not supported on your system.";

	}

}