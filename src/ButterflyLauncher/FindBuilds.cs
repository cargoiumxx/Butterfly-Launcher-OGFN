using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ButterflyLauncher;
using Guna.UI2.WinForms;
using Microsoft.Win32;

internal class FindBuilds
{
	private int newBuildCount = 0;

	private long totalSize = 0L;

	private long searchedSize = 0L;

	private List<string> searchedFolders = new List<string>();

	private ConcurrentDictionary<string, bool> foundPaths = new ConcurrentDictionary<string, bool>();

	public System.Windows.Forms.Timer findBuilds_Timer = new System.Windows.Forms.Timer();

	private CancellationTokenSource findBuildsToken;

	public static bool cancelSearch;

	public static bool cancelProcessing;

	private ManageProcesses manage_processes = new ManageProcesses();

	public void StopFindBuildsSearch()
	{
		cancelSearch = true;
		findBuilds_Timer.Stop();
		findBuildsToken.Cancel();
	}

	public async Task Find_Builds(ComboBox destinationList, Panel homeStatusPanel, Label homeStatusLabel, Guna2Button playButton)
	{
		searchedFolders.Clear();
		foundPaths.Clear();
		switch (MessageBox.Show("Auto-Search Fortnite Builds?\n\nDo you want the Butterfly Launcher to search your computer for Fortnite builds you've already downloaded?\n\nThis may take several minutes", "Auto-Search", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
		{
		case DialogResult.Yes:
			cancelSearch = false;
			cancelProcessing = false;
			totalSize = 0L;
			searchedSize = 0L;
			newBuildCount = 0;
			homeStatusLabel.Text = "Searching for your Fortnite Builds... (please wait)";
			homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
			homeStatusPanel.Visible = true;
			homeStatusLabel.Visible = true;
			playButton.Text = "CANCEL SEARCH";
			await Task.Run(async () =>
			{
				DriveInfo[] drives3 = DriveInfo.GetDrives();
				foreach (DriveInfo drive3 in drives3)
				{
					if (drive3.IsReady)
					{
						totalSize += drive3.TotalSize;
					}
				}
			});
			findBuilds_Timer.Interval = 1000;
			findBuilds_Timer.Tick += (object? s, EventArgs e) =>
			{
				double num2 = Math.Min((double)searchedSize / (double)totalSize * 100.0, 100.0);
				if (num2 == 100.0)
				{
					homeStatusLabel.Text = "Finalizing Search... (just a few more seconds)";
				}
				else
				{
					homeStatusLabel.Text = "Searching for your Fortnite Builds... (" + num2.ToString("0.00") + "%)";
				}
				homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
				homeStatusPanel.Visible = true;
				homeStatusLabel.Visible = true;
				playButton.Text = "CANCEL SEARCH";
			};
			findBuilds_Timer.Start();
			try
			{
				DriveInfo[] drives2 = DriveInfo.GetDrives();
				foreach (DriveInfo drive2 in drives2)
				{
					if (drive2.IsReady)
					{
						await Task.Run(() =>
						{
							findBuildsToken?.Cancel();
							findBuildsToken?.Dispose();
							findBuildsToken = new CancellationTokenSource();
							SearchFolders(drive2.RootDirectory.FullName, findBuildsToken.Token);
						});
					}
				}
			}
			catch (OperationCanceledException)
			{
				findBuilds_Timer.Stop();
				findBuildsToken.Cancel();
			}
			findBuilds_Timer.Stop();
			findBuildsToken.Cancel();
			if (!cancelSearch && newBuildCount > 0)
			{
				await GetBuild(destinationList, homeStatusPanel, homeStatusLabel, playButton);
				break;
			}
			homeStatusLabel.Text = "No new Fortnite Builds were added";
			homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
			homeStatusPanel.Visible = true;
			homeStatusLabel.Visible = true;
			playButton.Text = "DISMISS";
			break;
		case DialogResult.No:
		{
			cancelSearch = false;
			cancelProcessing = false;
			totalSize = 0L;
			searchedSize = 0L;
			newBuildCount = 0;
			using (FolderBrowserDialog dialog = new FolderBrowserDialog())
			{
				dialog.RootFolder = Environment.SpecialFolder.Desktop;
				if (dialog.ShowDialog() != DialogResult.OK)
				{
					break;
				}
				string selectedPath = dialog.SelectedPath;
				homeStatusLabel.Text = "Searching for your Fortnite Builds... (please wait)";
				homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
				homeStatusPanel.Visible = true;
				homeStatusLabel.Visible = true;
				playButton.Text = "CANCEL SEARCH";
				DriveInfo[] drives = DriveInfo.GetDrives();
				foreach (DriveInfo drive in drives)
				{
					if (drive.IsReady)
					{
						totalSize += drive.TotalSize;
					}
				}
				findBuilds_Timer.Interval = 1000;
				findBuilds_Timer.Tick += (object? s, EventArgs e) =>
				{
					double num2 = Math.Min((double)searchedSize / (double)totalSize * 100.0, 100.0);
					if (num2 == 100.0)
					{
						homeStatusLabel.Text = "Finalizing Search... (just a few more seconds)";
					}
					else
					{
						homeStatusLabel.Text = "Searching for your Fortnite Builds... (" + num2.ToString("0.00") + "%)";
					}
					homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
					homeStatusPanel.Visible = true;
					homeStatusLabel.Visible = true;
					playButton.Text = "CANCEL SEARCH";
				};
				findBuilds_Timer.Start();
				await Task.Run(() =>
				{
					try
					{
						findBuildsToken?.Cancel();
						findBuildsToken?.Dispose();
						findBuildsToken = new CancellationTokenSource();
						SearchFolders(selectedPath, findBuildsToken.Token);
						if (Directory.GetDirectoryRoot(selectedPath) == selectedPath)
						{
							DriveInfo driveInfo = new DriveInfo(selectedPath);
							DirectoryInfo[] directories = driveInfo.RootDirectory.GetDirectories("*", SearchOption.TopDirectoryOnly);
							DirectoryInfo[] array = directories;
							foreach (DirectoryInfo directoryInfo in array)
							{
								findBuildsToken = new CancellationTokenSource();
								string fullName = directoryInfo.FullName;
								SearchFolders(fullName, findBuildsToken.Token);
							}
						}
						else
						{
							SearchFolders(selectedPath, findBuildsToken.Token);
							findBuildsToken = new CancellationTokenSource();
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
					catch (OperationCanceledException)
					{
						findBuilds_Timer.Stop();
						findBuildsToken.Cancel();
					}
				});
				findBuilds_Timer.Stop();
				findBuildsToken.Cancel();
				if (!cancelSearch && newBuildCount > 0)
				{
					await GetBuild(destinationList, homeStatusPanel, homeStatusLabel, playButton);
					break;
				}
				homeStatusLabel.Text = "No new Fortnite Builds were added";
				homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
				homeStatusPanel.Visible = true;
				homeStatusLabel.Visible = true;
				playButton.Text = "DISMISS";
			}
			break;
		}
		}
	}

	private void SearchFolders(string path, CancellationToken findBuildsToken)
	{
		findBuildsToken.ThrowIfCancellationRequested();
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		Dictionary<string, string> storedVersions = GetStoredVersions();
		if (IsValidFortniteFolder(path) && !storedVersions.ContainsKey(path) && foundPaths.TryAdd(path, value: true))
		{
			searchedFolders.Add(path);
			newBuildCount++;
		}
		try
		{
			Interlocked.Add(ref searchedSize, directoryInfo.EnumerateFiles("*", SearchOption.TopDirectoryOnly).Sum((FileInfo file) => file.Length));
			foreach (DirectoryInfo item in directoryInfo.EnumerateDirectories())
			{
				if ((item.Attributes & FileAttributes.Hidden) != FileAttributes.Hidden)
				{
					SearchFolders(item.FullName, findBuildsToken);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool IsValidFortniteFolder(string path)
	{
		return Directory.Exists(Path.Combine(path, "FortniteGame")) && Directory.Exists(Path.Combine(path, "Engine")) && File.Exists(Path.Combine(path, "FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe"));
	}

	public async Task GetBuild(ComboBox destinationList, Panel homeStatusPanel, Label homeStatusLabel, Guna2Button playButton)
	{
		homeStatusLabel.Text = "Starting Build Processing...";
		homeStatusPanel.Visible = true;
		homeStatusLabel.Visible = true;
		homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
		playButton.Text = "PLEASE WAIT...";
		await Task.Delay(500);
		Dictionary<string, string> versionDict = GetStoredVersions();
		new List<string>();
		int processedBuildCount = 0;
		_ = searchedFolders.Count;
		cancelProcessing = false;
		System.Windows.Forms.Timer getBuildTimer = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		getBuildTimer.Tick += (object? s, EventArgs e) =>
		{
			double num = Math.Min((double)processedBuildCount / (double)newBuildCount * 100.0, 100.0);
			homeStatusLabel.Text = "Processing Fortnite Builds... (" + num.ToString("0.00") + "%)";
			homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
			playButton.Text = "CANCEL PROCESSING";
		};
		getBuildTimer.Start();
		foreach (string destination in searchedFolders)
		{
			if (cancelProcessing)
			{
				break;
			}
			if (!versionDict.ContainsKey(destination))
			{
				string filePath = destination + "\\FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe";
				Match match = Regex.Match(await manage_processes.FortniteVersionFinder(filePath), "Version: (.*?) \\| Build: (.*?) \\|");
				if (match.Success)
				{
					processedBuildCount++;
					string formattedVersionInfo = match.Groups[1].Value + " [" + match.Groups[2].Value + "]";
					versionDict.Add(destination, formattedVersionInfo);
				}
			}
		}
		getBuildTimer.Stop();
		SaveToRegistry(versionDict);
		if (cancelProcessing)
		{
			if (processedBuildCount == 1)
			{
				homeStatusLabel.Text = $"Processing Cancelled. Found {processedBuildCount} new Fortnite Build!";
			}
			else
			{
				homeStatusLabel.Text = $"Processing Cancelled. Found {processedBuildCount} new Fortnite Builds!";
			}
		}
		else if (processedBuildCount == 1)
		{
			homeStatusLabel.Text = $"Found {processedBuildCount} new Fortnite Build!";
		}
		else
		{
			homeStatusLabel.Text = $"Found {processedBuildCount} new Fortnite Builds!";
		}
		homeStatusPanel.Visible = true;
		homeStatusLabel.Visible = true;
		homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
		playButton.Text = "DISMISS";
		foreach (string folder in versionDict.Keys)
		{
			destinationList.Items.Add(folder);
		}
		destinationList.ForeColor = Color.FromArgb(193, 200, 207);
		destinationList.Items.Insert(0, "Select a version:");
		destinationList.SelectedIndex = 0;
	}

	private Dictionary<string, string> GetStoredVersions()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher"))
		{
			if (registryKey != null)
			{
				object value = registryKey.GetValue("ButterflyLauncher_InstalledVersions");
				if (value is string[] array)
				{
					string[] array2 = array;
					foreach (string text in array2)
					{
						string[] array3 = text.Split(new string[1] { " | " }, StringSplitOptions.RemoveEmptyEntries);
						if (array3.Length >= 2)
						{
							dictionary.Add(array3[0], array3[1]);
						}
					}
				}
			}
		}
		return dictionary;
	}

	private void SaveToRegistry(Dictionary<string, string> versionDict)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\ButterflyLauncher");
		string[] value = versionDict.Select((KeyValuePair<string, string> kv) => kv.Key + " | " + kv.Value).ToArray();
		registryKey.SetValue("ButterflyLauncher_InstalledVersions", value, RegistryValueKind.MultiString);
	}
}
