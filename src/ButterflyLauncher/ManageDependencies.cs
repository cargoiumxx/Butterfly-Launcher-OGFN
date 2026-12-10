using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace ButterflyLauncher;

internal class ManageDependencies
{
	public static string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	public static string butterflyLauncherPath = Path.Combine(appDataPath, "ButterflyLauncher");

	public static string logsPath = Path.Combine(butterflyLauncherPath, "Logs");

	public static string parserPath = Path.Combine(butterflyLauncherPath, "parser.exe");

	public static string backendDLLPath = Path.Combine(butterflyLauncherPath, "backend.dll");

	public static string consoleDLLPath = Path.Combine(butterflyLauncherPath, "console.dll");

	public static string memoryFixDLLPath = Path.Combine(butterflyLauncherPath, "memory_fix.dll");

	public static string connectDLLPath = Path.Combine(butterflyLauncherPath, "connect.dll");

	public static string singleplayerDLLPath = Path.Combine(butterflyLauncherPath, "singleplayer.dll");

	public static string singleplayerINIPath = Path.Combine(butterflyLauncherPath, "singleplayer.ini");

	public static string projectrebootDLLPath = Path.Combine(butterflyLauncherPath, "projectreboot.dll");

	public static string projectrebootDLLHash = "0f1dc0e6a6d585666cf2aacd43ebdd3f";

	public static string lawinPath = Path.Combine(butterflyLauncherPath, "Lawin");

	public static string lawinServerPath = Path.Combine(lawinPath, "lawin_server.exe");

	public async Task CheckAllDependencies()
	{
		await Task.Run(() =>
		{
			CheckFiles();
			CheckLawin();
			CheckRegistry();
		});
	}

	public async Task CheckFiles()
	{
		if (!Directory.Exists(butterflyLauncherPath))
		{
			Directory.CreateDirectory(butterflyLauncherPath);
		}
		if (!Directory.Exists(logsPath))
		{
			Directory.CreateDirectory(logsPath);
		}
		bool singleplayerINIExists = File.Exists(singleplayerINIPath);
		bool singleplayerINIValid = true;
		if (singleplayerINIExists)
		{
			string[] singleplayerINI = File.ReadAllLines(singleplayerINIPath);
			string[] requiredValues = new string[8] { "countdown", "gamemode", "infinite_materials", "infinite_ammo", "respawning", "redeploy", "give_item", "item_quantity" };
			string[] array = requiredValues;
			foreach (string value in array)
			{
				if (!singleplayerINI.Any((string line) => line.Contains(value)))
				{
					singleplayerINIValid = false;
					break;
				}
			}
		}
		if (await CheckFileHash() && singleplayerINIExists && singleplayerINIValid)
		{
			return;
		}
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resourceName = assembly.GetManifestResourceNames().Single((string str) => str.EndsWith("butterfly_files.zip"));
		string butterflyFilesZipPath = Path.Combine(Path.GetTempPath(), "butterfly_files.zip");
		using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
		{
			using FileStream fileStream = new FileStream(butterflyFilesZipPath, FileMode.Create);
			resourceStream.CopyTo(fileStream);
		}
		using FileStream fileStream2 = new FileStream(butterflyFilesZipPath, FileMode.OpenOrCreate);
		using ZipArchive zipArchive = new ZipArchive(fileStream2, ZipArchiveMode.Update);
		zipArchive.ExtractToDirectory(butterflyLauncherPath, overwriteFiles: true);
	}

	private async Task<bool> CheckFileHash()
	{
		Dictionary<string, string> fileHashes = new Dictionary<string, string>
		{
			{ parserPath, "17dcc4c74e697290f3bb3df1024c56a3" },
			{ backendDLLPath, "68761db746513d07023766ae43e04c26" },
			{ consoleDLLPath, "54bb7ec701be1bd8787be9af953aba42" },
			{ memoryFixDLLPath, "f41a402cb4bfa9db9c23758314d782b1" },
			{ connectDLLPath, "304b80b0149dbee44e392bd01dee52ab" },
			{ singleplayerDLLPath, "f1a489ffeceeaadfa8d38aa340a0cce6" },
			{ projectrebootDLLPath, projectrebootDLLHash }
		};
		foreach (KeyValuePair<string, string> entry in fileHashes)
		{
			string filePath = entry.Key;
			string expectedHash = entry.Value;
			bool flag = !File.Exists(filePath);
			bool flag2 = flag;
			if (!flag2)
			{
				flag2 = !(await VerifyFileHash(filePath, expectedHash));
			}
			if (flag2)
			{
				return false;
			}
		}
		return true;
	}

	public async Task<bool> VerifyFileHash(string filePath, string expectedHash)
	{
		using MD5 md5 = MD5.Create();
		using FileStream stream = File.OpenRead(filePath);
		byte[] actualHash = md5.ComputeHash(stream);
		string actualHashString = BitConverter.ToString(actualHash).Replace("-", "").ToLower();
		return actualHashString.Equals(expectedHash, StringComparison.OrdinalIgnoreCase);
	}

	public async Task CheckLawin()
	{
		if (!Directory.Exists(butterflyLauncherPath))
		{
			Directory.CreateDirectory(butterflyLauncherPath);
			Directory.CreateDirectory(lawinPath);
		}
		else if (!Directory.Exists(lawinPath))
		{
			Directory.CreateDirectory(lawinPath);
		}
		string lawinServerFilePath = Path.Combine(lawinPath, "lawin_server.exe");
		bool lawinServerExists = File.Exists(lawinServerFilePath);
		bool lawinServerHashMatch = false;
		if (lawinServerExists)
		{
			string expectedHash = "be3648ee65a23a6c97cd305aae307a6a";
			lawinServerHashMatch = await VerifyFileHash(lawinServerFilePath, expectedHash);
		}
		if (lawinServerExists && lawinServerHashMatch)
		{
			return;
		}
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resourceName = assembly.GetManifestResourceNames().Single((string str) => str.EndsWith("lawin.zip"));
		string lawinZipPath = Path.Combine(Path.GetTempPath(), "lawin.zip");
		using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
		{
			using FileStream fileStream = new FileStream(lawinZipPath, FileMode.Create);
			resourceStream.CopyTo(fileStream);
		}
		using FileStream fileStream2 = new FileStream(lawinZipPath, FileMode.OpenOrCreate);
		using ZipArchive zipArchive = new ZipArchive(fileStream2, ZipArchiveMode.Update);
		zipArchive.ExtractToDirectory(lawinPath, overwriteFiles: true);
	}

	public async Task CheckRegistry()
	{
		RegistryKey softwareKey = Registry.CurrentUser.OpenSubKey("Software", writable: true);
		RegistryKey butterflyKey = softwareKey.OpenSubKey("ButterflyLauncher", writable: true);
		if (butterflyKey != null && butterflyKey.GetValue("ButterflyLauncher_Username") != null && butterflyKey.GetValue("ButterflyLauncher_InstalledVersions") != null && butterflyKey.GetValue("ButterflyLauncher_ConsoleDLLPath") != null && butterflyKey.GetValue("ButterflyLauncher_BackendDLLPath") != null && butterflyKey.GetValue("ButterflyLauncher_ServerDLLPath") != null && butterflyKey.GetValue("ButterflyLauncher_BackendURL") != null && butterflyKey.GetValue("ButterflyLauncher_BackendPort") != null && butterflyKey.GetValue("ButterflyLauncher_ServerHostUsername") != null && butterflyKey.GetValue("ButterflyLauncher_ServerHostPassword") != null && butterflyKey.GetValue("ButterflyLauncher_AdditionalGameArgs") != null && butterflyKey.GetValue("ButterflyLauncher_AdditionalServerArgs") != null)
		{
			object consoleDLLPathValue = butterflyKey.GetValue("ButterflyLauncher_ConsoleDLLPath");
			object backendDLLPathValue = butterflyKey.GetValue("ButterflyLauncher_BackendDLLPath");
			object serverDLLPathValue = butterflyKey.GetValue("ButterflyLauncher_ServerDLLPath");
			object backendURLValue = butterflyKey.GetValue("ButterflyLauncher_BackendURL");
			object backendPortValue = butterflyKey.GetValue("ButterflyLauncher_BackendPort");
			object serverHostUsernameValue = butterflyKey.GetValue("ButterflyLauncher_ServerHostUsername");
			object serverHostPasswordValue = butterflyKey.GetValue("ButterflyLauncher_ServerHostPassword");
			object additionalGameArgsValue = butterflyKey.GetValue("ButterflyLauncher_AdditionalGameArgs");
			object additionalServerArgsValue = butterflyKey.GetValue("ButterflyLauncher_AdditionalServerArgs");
			SettingsForm.ConsoleDLLPath = consoleDLLPathValue.ToString();
			SettingsForm.BackendDLLPath = backendDLLPathValue.ToString();
			MatchmakingForm.serverDLLPath = serverDLLPathValue.ToString();
			MatchmakingForm.backendHostURL = backendURLValue.ToString();
			MatchmakingForm.backendHostPort = backendPortValue.ToString();
			MatchmakingForm.serverHostUsername = serverHostUsernameValue.ToString();
			MatchmakingForm.serverHostPassword = serverHostPasswordValue.ToString();
			SettingsForm.GameArgs = additionalGameArgsValue.ToString();
			SettingsForm.ServerArgs = additionalServerArgsValue.ToString();
		}
		else
		{
			if (butterflyKey == null)
			{
				butterflyKey = softwareKey.CreateSubKey("ButterflyLauncher");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_Username") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_Username", "");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_InstalledVersions") == null)
			{
				string[] installedVersions = new string[0];
				butterflyKey.SetValue("ButterflyLauncher_InstalledVersions", installedVersions);
			}
			if (butterflyKey.GetValue("ButterflyLauncher_ConsoleDLLPath") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_ConsoleDLLPath", consoleDLLPath);
			}
			if (butterflyKey.GetValue("ButterflyLauncher_BackendDLLPath") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_BackendDLLPath", backendDLLPath);
			}
			if (butterflyKey.GetValue("ButterflyLauncher_ServerDLLPath") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_ServerDLLPath", projectrebootDLLPath);
			}
			if (butterflyKey.GetValue("ButterflyLauncher_BackendURL") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_BackendURL", "127.0.0.1");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_BackendPort") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_BackendPort", "3551");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_ServerHostUsername") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_ServerHostUsername", "");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_ServerHostPassword") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_ServerHostPassword", "");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_AdditionalGameArgs") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_AdditionalGameArgs", "");
			}
			if (butterflyKey.GetValue("ButterflyLauncher_AdditionalServerArgs") == null)
			{
				butterflyKey.SetValue("ButterflyLauncher_AdditionalServerArgs", "");
			}
		}
		butterflyKey.Close();
		softwareKey.Close();
	}

	public async Task ResetFiles()
	{
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		if (Directory.Exists(butterflyLauncherPath))
		{
			string lawinFolderPath = Path.Combine(butterflyLauncherPath, "Lawin");
			string logsFolderPath = Path.Combine(butterflyLauncherPath, "Logs");
			string[] files = Directory.GetFiles(butterflyLauncherPath);
			foreach (string file in files)
			{
				File.Delete(file);
			}
			string[] directories = Directory.GetDirectories(butterflyLauncherPath);
			foreach (string dir in directories)
			{
				if (dir != logsFolderPath && dir != lawinFolderPath)
				{
					Directory.Delete(dir, recursive: true);
				}
			}
		}
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resourceName = assembly.GetManifestResourceNames().Single((string str) => str.EndsWith("butterfly_files.zip"));
		string butterflyFilesZipPath = Path.Combine(Path.GetTempPath(), "butterfly_files.zip");
		using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
		{
			using FileStream fileStream = new FileStream(butterflyFilesZipPath, FileMode.Create);
			await resourceStream.CopyToAsync(fileStream);
		}
		await Task.Run(() =>
		{
			using (FileStream stream = new FileStream(butterflyFilesZipPath, FileMode.OpenOrCreate))
			{
				using ZipArchive source = new ZipArchive(stream, ZipArchiveMode.Update);
				source.ExtractToDirectory(butterflyLauncherPath);
			}
			taskCompletionSource.SetResult(result: true);
		});
		File.Delete(butterflyFilesZipPath);
		await taskCompletionSource.Task;
	}

	public async Task ResetLawin()
	{
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		if (Directory.Exists(lawinPath))
		{
			string[] files = Directory.GetFiles(lawinPath);
			foreach (string file in files)
			{
				File.Delete(file);
			}
			string[] directories = Directory.GetDirectories(lawinPath);
			foreach (string dir in directories)
			{
				Directory.Delete(dir, recursive: true);
			}
		}
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resourceName = assembly.GetManifestResourceNames().Single((string str) => str.EndsWith("lawin.zip"));
		string lawinZipPath = Path.Combine(Path.GetTempPath(), "lawin.zip");
		using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
		{
			using FileStream fileStream = new FileStream(lawinZipPath, FileMode.Create);
			await resourceStream.CopyToAsync(fileStream);
		}
		await Task.Run(() =>
		{
			using (FileStream stream = new FileStream(lawinZipPath, FileMode.OpenOrCreate))
			{
				using ZipArchive source = new ZipArchive(stream, ZipArchiveMode.Update);
				source.ExtractToDirectory(lawinPath, overwriteFiles: true);
			}
			taskCompletionSource.SetResult(result: true);
		});
		File.Delete(lawinZipPath);
		await taskCompletionSource.Task;
	}

	public async Task ResetRegistry()
	{
		await Task.Run(() =>
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software", writable: true);
			registryKey.DeleteSubKeyTree("ButterflyLauncher", throwOnMissingSubKey: true);
			registryKey.Close();
			registryKey = Registry.CurrentUser.OpenSubKey("Software", writable: true);
			RegistryKey registryKey2 = registryKey.CreateSubKey("ButterflyLauncher");
			registryKey2.SetValue("ButterflyLauncher_Username", "");
			string[] value = new string[0];
			registryKey2.SetValue("ButterflyLauncher_DestinationList", value);
			registryKey2.SetValue("ButterflyLauncher_ConsoleDLLPath", consoleDLLPath);
			registryKey2.SetValue("ButterflyLauncher_BackendDLLPath", backendDLLPath);
			registryKey2.SetValue("ButterflyLauncher_ServerDLLPath", projectrebootDLLPath);
			registryKey2.SetValue("ButterflyLauncher_BackendURL", "127.0.0.1");
			registryKey2.SetValue("ButterflyLauncher_BackendPort", "3551");
			registryKey2.SetValue("ButterflyLauncher_Singleplayer_InfiniteMaterials", "false");
			registryKey2.SetValue("ButterflyLauncher_Singleplayer_InfiniteAmmo", "false");
			registryKey2.SetValue("ButterflyLauncher_Singleplayer_LoadEvent", "false");
			registryKey2.SetValue("ButterflyLauncher_ServerHostUsername", "");
			registryKey2.SetValue("ButterflyLauncher_ServerHostPassword", "");
			registryKey2.SetValue("ButterflyLauncher_AdditionalGameArgs", "");
			registryKey2.SetValue("ButterflyLauncher_AdditionalServerArgs", "");
			registryKey2.Close();
			registryKey.Close();
		});
	}
}
