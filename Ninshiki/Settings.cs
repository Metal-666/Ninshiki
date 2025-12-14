using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

using Windows.Storage;

namespace Ninshiki;

public class Settings {
	
	public static StorageFolder SettingsDirectory =>
		ApplicationData.Current.RoamingFolder;
	public static string SettingsFileName =>
		"settings.json";

	protected static Settings? instance;
	public static Settings Instance =>
		instance ??= new Settings();

	public virtual bool AnalysisResultsShowReading { get; set; } =
		true;
	public virtual bool AnalysisResultsShowRomaji { get; set; } =
		true;

	public static async Task Load() {

		IStorageItem? storageItem =
			await SettingsDirectory.TryGetItemAsync(name: SettingsFileName);

		if(storageItem is not StorageFile settingsFile) {

			return;

		}

		await using Stream stream =
			await settingsFile.OpenStreamForReadAsync();

		instance =
			await JsonSerializer.DeserializeAsync<Settings>(utf8Json: stream);

	}
	
	public virtual async Task Save() {

		StorageFile settingsFile =
			await SettingsDirectory.CreateFileAsync(desiredName: SettingsFileName,
													options: CreationCollisionOption.OpenIfExists);

		await using Stream stream =
			await settingsFile.OpenStreamForWriteAsync();
		
		await JsonSerializer.SerializeAsync(utf8Json: stream,
											value: this);

	}
	
}