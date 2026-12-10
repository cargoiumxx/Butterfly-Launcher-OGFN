using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ButterflyLauncher.Properties;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Guna.UI2.WinForms.Suite;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using SharpCompress.Archives;

namespace ButterflyLauncher;

public class DownloadBuildsForm : Form
{
	private static class Gdi32
	{
		[DllImport("gdi32.dll")]
		public static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
	}

	private Thread FortniteParserThread;

	private bool parserRunning = true;

	private CancellationTokenSource downloadToken;

	private CancellationTokenSource extractToken;

	private StreamWriter downloadWriter = null;

	private string buildListUrl = "https://pastebin.com/raw/BvQtASRr";

	private FolderBrowserDialog downloadDialog;

	private string downloadBuildLink;

	private bool downloadBuildLinkValid = true;

	private Home _home;

	private ManageProcesses manage_processes;

	private List<string> doNotDelete = new List<string>();

	private string downloadedCompressedFileName;

	private string downloadedCompressedFilePath;

	private PrivateFontCollection customFonts;

	private IContainer components = null;

	private Label destinationLabel;

	private Label versionLabel;

	private Guna2ComboBox buildList;

	private Guna2TextBox downloadLocation;

	private Guna2Button browseButton;

	private Guna2ProgressBar progress_Bar;

	private Panel buildStats_Panel;

	private Panel build_TitlePanel;

	private PictureBox buildSplash_PictureBox;

	private Label build_TitleLabel;

	private Panel downloadExtractStats_Panel;

	private Label downloadExtractStatus_Label;

	private Label diskReadSpeed_Label;

	private Label downloadSpeed_Label;

	private Label downloadExtractHeader_Label;

	private Label downloadSizeStatus_Label;

	private Label diskWriteSpeed_Label;

	private Label buildStatus_Label;

	private GroupBox build_NotesBox;

	private RichTextBox build_Notes;

	private TableLayoutPanel statsLayout_Panel;

	private TableLayoutPanel buildValuesLayout_Panel;

	private Label progress_Label;

	private Label timeRemaining_Label;

	private Label timeElapsed_Label;

	private TableLayoutPanel buildDataLayout_Panel;

	private Label build_ReleaseDateHeader;

	private Label build_ReleaseDate;

	private Label build_EngineVersionHeader;

	private Label build_DownloadSize;

	private Label build_EngineVersion;

	private Label build_DownloadSizeHeader;

	private Guna2Button downloadBuildButton;

	private TableLayoutPanel tableLayoutPanel1;

	private TableLayoutPanel tableLayoutPanel2;

	private TableLayoutPanel tableLayoutPanel4;

	private TableLayoutPanel tableLayoutPanel3;

	private Panel downloadextractProgress_Panel;

	[DllImport("User32.dll")]
	public static extern uint GetDpiForSystem();

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	public DownloadBuildsForm()
	{
		InitializeComponent();
		_home = (Home)Application.OpenForms["Home"];
		manage_processes = new ManageProcesses();
		customFonts = new PrivateFontCollection();
		FortniteParserThread = new Thread(() =>
		{
		});
	}

	private async void DownloadBuilds_Load(object sender, EventArgs e)
	{
		try
		{
			byte[] fontData = Resources.Fortnite_Font;
			IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
			Marshal.Copy(fontData, 0, fontPtr, fontData.Length);
			uint dummy = 0u;
			Gdi32.AddFontMemResourceEx(fontPtr, (uint)fontData.Length, IntPtr.Zero, ref dummy);
			customFonts.AddMemoryFont(fontPtr, fontData.Length);
			Font fortniteFont = new Font(customFonts.Families[0], 28f);
			downloadBuildButton.Font = fortniteFont;
			downloadLocation.ReadOnly = true;
			buildList.ForeColor = Color.FromArgb(193, 200, 207);
			buildList.Font = new Font(buildList.Font, FontStyle.Italic);
			buildList.Items.Add("Fetching build list...");
			buildList.SelectedIndex = 0;
			AdjustObjectHeights();
			LoadBuildList();
			Process[] parserProcesses = Process.GetProcessesByName("parser");
			if (parserProcesses.Length != 0)
			{
				parserProcesses.ToList().ForEach((Process process) =>
				{
					process.Kill();
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private async void LoadBuildList()
	{
		bool success = false;
		int retries = 5;
		int delay = 500;
		Exception lastException = null;
		for (int i = 0; i < retries - 1; i++)
		{
			if (success)
			{
				break;
			}
			try
			{
				using WebClient webClient = new WebClient();
				JObject jObject = JObject.Parse(await webClient.DownloadStringTaskAsync(buildListUrl));
				buildList.Items.Clear();
				buildList.ForeColor = Color.White;
				buildList.Font = new Font(buildList.Font, FontStyle.Regular);
				foreach (KeyValuePair<string, JToken> property in jObject)
				{
					buildList.Items.Add(property.Key);
				}
				buildList.SelectedIndex = 0;
				success = true;
			}
			catch (Exception ex)
			{
				lastException = ex;
				await Task.Delay(delay);
			}
		}
		if (!success)
		{
			buildList.Items.Clear();
			buildList.Items.Add("No Builds Available");
			buildList.SelectedIndex = 0;
			MessageBox.Show("ERROR: Could not fetch build list:\n" + lastException.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		if (!ManageProcesses.bServerBrowserDownload)
		{
			return;
		}
		if (buildList != null && !string.IsNullOrEmpty(ManageProcesses.ServerBrowserVersionToDownload))
		{
			int serverIndex = buildList.Items.IndexOf(ManageProcesses.ServerBrowserVersionToDownload);
			if (serverIndex != -1)
			{
				buildList.SelectedIndex = serverIndex;
			}
		}
		ManageProcesses.bServerBrowserDownload = false;
		ManageProcesses.ServerBrowserVersionToDownload = "";
	}

	private void AdjustObjectHeights()
	{
		uint dpiForSystem = GetDpiForSystem();
		float num = (float)dpiForSystem / 96f;
		int num2 = (int)(30f * num);
		buildList.ItemHeight = num2 - 2;
		downloadLocation.Height = num2 + 4;
		browseButton.Height = num2 + 4;
	}

	private void buildList_DropDown(object sender, EventArgs e)
	{
		foreach (string item in buildList.Items.Cast<string>().ToList())
		{
			if (item == "Fetching build list..." || item == "No Builds Available")
			{
				buildList.Items.Remove(item);
			}
		}
		buildList.ForeColor = Color.White;
		ComboBox comboBox = (ComboBox)sender;
		int num = comboBox.DropDownWidth;
		Graphics graphics = comboBox.CreateGraphics();
		Font font = comboBox.Font;
		int num2 = ((comboBox.Items.Count > comboBox.MaxDropDownItems) ? SystemInformation.VerticalScrollBarWidth : 0);
		foreach (string item2 in ((ComboBox)sender).Items)
		{
			int num3 = (int)graphics.MeasureString(item2, font).Width + num2;
			if (num < num3)
			{
				num = num3;
			}
		}
		comboBox.DropDownWidth = num;
	}

	private void buildList_DropDownClosed(object sender, EventArgs e)
	{
		if (buildList.Items.Count == 0)
		{
			buildList.ForeColor = Color.FromArgb(193, 200, 207);
			buildList.Font = new Font(buildList.Font, FontStyle.Italic);
			buildList.Items.Add("No Builds Available");
			buildList.SelectedIndex = 0;
		}
	}

	private async void buildList_SelectedIndexChanged(object sender, EventArgs e)
	{
		downloadBuildButton.Text = "DOWNLOAD";
		build_TitlePanel.Visible = false;
		build_TitleLabel.Visible = false;
		build_TitleLabel.Text = "Chapter -, Season -";
		buildSplash_PictureBox.Image = null;
		build_ReleaseDateHeader.Visible = false;
		build_ReleaseDate.Visible = false;
		build_ReleaseDate.Text = "--/--/----";
		build_EngineVersionHeader.Visible = false;
		build_EngineVersion.Visible = false;
		build_EngineVersion.Text = "UE-.--";
		build_DownloadSizeHeader.Visible = false;
		build_DownloadSize.Visible = false;
		build_DownloadSize.Text = "--.-- GB";
		build_NotesBox.Visible = false;
		build_Notes.Visible = false;
		build_Notes.Text = "N/A";
		buildStatus_Label.Text = "Loading Build Info...";
		buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
		buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
		buildStatus_Label.Visible = true;
		if (buildList.SelectedItem == null || !(buildList.SelectedItem.ToString() != "Fetching build list..."))
		{
			return;
		}
		if (buildList.SelectedItem.ToString() == "No Builds Available")
		{
			build_TitlePanel.Visible = false;
			build_TitleLabel.Visible = false;
			buildSplash_PictureBox.Image = null;
			build_ReleaseDateHeader.Visible = false;
			build_ReleaseDate.Visible = false;
			build_EngineVersionHeader.Visible = false;
			build_EngineVersion.Visible = false;
			build_DownloadSizeHeader.Visible = false;
			build_DownloadSize.Visible = false;
			build_NotesBox.Visible = false;
			buildStatus_Label.Text = "No Builds Available";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			buildStatus_Label.Visible = true;
			return;
		}
		try
		{
			string selectedBuild = buildList.SelectedItem.ToString();
			WebClient webClient = new WebClient();
			try
			{
				JObject jObject = JObject.Parse(await webClient.DownloadStringTaskAsync(buildListUrl));
				if (jObject.ContainsKey(selectedBuild))
				{
					JObject selectedBuildObject = (JObject)jObject[selectedBuild];
					downloadBuildLink = selectedBuildObject["url"].ToString();
					if (await IsUrlAccessible(downloadBuildLink))
					{
						webClient.OpenRead(downloadBuildLink);
						long contentLength = long.Parse(webClient.ResponseHeaders["Content-Length"]);
						double fileSizeInGB = (double)contentLength / 1073741824.0 * 2.5;
						build_DownloadSize.Text = "~" + fileSizeInGB.ToString("0.##") + " GB";
						downloadBuildLinkValid = true;
					}
					else
					{
						downloadBuildLinkValid = false;
					}
					if (selectedBuildObject.ContainsKey("title"))
					{
						if (selectedBuildObject["title"].ToString() != "")
						{
							build_TitleLabel.Text = selectedBuildObject["title"].ToString();
							build_TitleLabel.Left = (build_TitlePanel.Width - build_TitleLabel.Width) / 2;
							build_TitleLabel.Top = (build_TitlePanel.Height - build_TitleLabel.Height) / 2;
						}
						else
						{
							build_TitleLabel.Text = "Chapter -, Season -";
						}
					}
					else
					{
						build_TitleLabel.Text = "Chapter -, Season -";
					}
					if (selectedBuildObject.ContainsKey("release_date"))
					{
						if (selectedBuildObject["release_date"].ToString() != "")
						{
							build_ReleaseDate.Text = selectedBuildObject["release_date"].ToString();
						}
						else
						{
							build_ReleaseDate.Text = "--/--/----";
						}
					}
					else
					{
						build_ReleaseDate.Text = "--/--/----";
					}
					if (selectedBuildObject.ContainsKey("engine_version"))
					{
						if (selectedBuildObject["engine_version"].ToString() != "")
						{
							build_EngineVersion.Text = selectedBuildObject["engine_version"].ToString();
						}
						else
						{
							build_EngineVersion.Text = "UE-.--";
						}
					}
					else
					{
						build_EngineVersion.Text = "UE-.--";
					}
					if (selectedBuildObject.ContainsKey("notes"))
					{
						if (selectedBuildObject["notes"].ToString() != "")
						{
							string notes = selectedBuildObject["notes"].ToString();
							string[] notesArray = notes.Split('|');
							build_Notes.Text = string.Join(Environment.NewLine + Environment.NewLine, notesArray);
						}
						else
						{
							build_Notes.Text = "N/A";
						}
					}
					else
					{
						build_Notes.Text = "N/A";
					}
					if (selectedBuildObject.ContainsKey("splash"))
					{
						if (selectedBuildObject["splash"].ToString() != "")
						{
							string splashImageUrl = selectedBuildObject["splash"].ToString();
							using MemoryStream ms = new MemoryStream(await Task.Run(() => webClient.DownloadData(splashImageUrl)));
							buildSplash_PictureBox.Image = Image.FromStream(ms);
						}
						else
						{
							string splashImageUrl2 = "https://drive.google.com/uc?id=1pNbynR-0fv30rJHSoMatEWqWVq_jq6-_";
							using MemoryStream ms2 = new MemoryStream(await Task.Run(() => webClient.DownloadData(splashImageUrl2)));
							buildSplash_PictureBox.Image = Image.FromStream(ms2);
						}
					}
				}
			}
			finally
			{
				if (webClient != null)
				{
					((IDisposable)webClient).Dispose();
				}
			}
		}
		catch (Exception)
		{
		}
		buildStatus_Label.Visible = false;
		build_TitlePanel.Visible = true;
		build_TitleLabel.Visible = true;
		buildSplash_PictureBox.Visible = true;
		build_ReleaseDateHeader.Visible = true;
		build_ReleaseDate.Visible = true;
		build_EngineVersionHeader.Visible = true;
		build_EngineVersion.Visible = true;
		build_DownloadSizeHeader.Visible = true;
		build_DownloadSize.Visible = true;
		build_NotesBox.Visible = true;
		build_Notes.Visible = true;
	}

	private async Task<bool> IsUrlAccessible(string url)
	{
		try
		{
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
			request.Method = "HEAD";
			using HttpWebResponse response = (HttpWebResponse)(await request.GetResponseAsync());
			return response.StatusCode == HttpStatusCode.OK;
		}
		catch
		{
			return false;
		}
	}

	private void browseButton_Click(object sender, EventArgs e)
	{
		versionLabel.Focus();
		if (!(downloadBuildButton.Text == "CANCEL DOWNLOAD"))
		{
			downloadDialog = new FolderBrowserDialog();
			DialogResult dialogResult = downloadDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				downloadLocation.Text = downloadDialog.SelectedPath;
			}
		}
	}

	private async void downloadBuildButton_Click(object sender, EventArgs e)
	{
		versionLabel.Focus();
		if (downloadBuildButton.Text == "DOWNLOAD")
		{
			if (buildList.Text == "Fetching build list...")
			{
				MessageBox.Show("ERROR: Please wait for the build list to populate", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (buildList.Text == "No Builds Available")
			{
				MessageBox.Show("ERROR: No Fortnite builds are available to download\n\nPlease try restarting the Butterfly Launcher", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string fortniteGamePath = Path.Combine(downloadLocation.Text, "FortniteGame");
			string enginePath = Path.Combine(downloadLocation.Text, "Engine");
			string fortniteFilePath = Path.Combine(fortniteGamePath, "Binaries", "Win64", "FortniteClient-Win64-Shipping.exe");
			if (string.IsNullOrEmpty(downloadLocation.Text) || !Directory.Exists(downloadLocation.Text))
			{
				MessageBox.Show("ERROR: Please choose a download location", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (!downloadBuildLinkValid)
			{
				MessageBox.Show("ERROR: The download link for " + buildList.Text + " is unavailable/offline.\n\nPlease try selecting a different build", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			ManageDependencies manage_dependencies = new ManageDependencies();
			await manage_dependencies.CheckFiles();
			downloadedCompressedFileName = Path.GetFileName(downloadBuildLink);
			downloadedCompressedFilePath = Path.Combine(downloadLocation.Text, downloadedCompressedFileName);
			if ((Directory.Exists(fortniteGamePath) && Directory.Exists(enginePath) && File.Exists(fortniteFilePath)) || File.Exists(downloadedCompressedFilePath))
			{
				DialogResult versionExistsResult = MessageBox.Show("It looks like a version of Fortnite already exists in the folder you selected.\n\nDo you want to overwrite it?", "Overwrite?", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
				if (versionExistsResult == DialogResult.Yes)
				{
					await Task.Run(async () =>
					{
						string[] directories2 = Directory.GetDirectories(downloadLocation.Text);
						foreach (string subDirectory2 in directories2)
						{
							string folderName2 = new DirectoryInfo(subDirectory2).Name;
							if (folderName2 == "FortniteGame" || folderName2 == "Engine")
							{
								Directory.Delete(subDirectory2, recursive: true);
							}
						}
						File.Delete(downloadedCompressedFilePath);
					});
					doNotDelete.Clear();
					string[] entries = Directory.GetFileSystemEntries(downloadLocation.Text);
					string[] array = entries;
					foreach (string entry in array)
					{
						string name = Path.GetFileName(entry);
						doNotDelete.Add(name);
					}
					if (downloadBuildLink.EndsWith(".manifest"))
					{
						StartManifestDownloader();
					}
					else if (downloadBuildLink.EndsWith(".zip") || downloadBuildLink.EndsWith(".rar"))
					{
						StartCompressedDownloader();
					}
					else
					{
						MessageBox.Show("ERROR: Could not get the download link for this build", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("ERROR: Please choose a different download folder & try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			else
			{
				doNotDelete.Clear();
				string[] entries2 = Directory.GetFileSystemEntries(downloadLocation.Text);
				string[] array2 = entries2;
				foreach (string entry2 in array2)
				{
					string name2 = Path.GetFileName(entry2);
					doNotDelete.Add(name2);
				}
				if (downloadBuildLink.EndsWith(".manifest"))
				{
					StartManifestDownloader();
				}
				else if (downloadBuildLink.EndsWith(".zip") || downloadBuildLink.EndsWith(".rar"))
				{
					StartCompressedDownloader();
				}
				else
				{
					MessageBox.Show("ERROR: Could not get the download link for this build", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}
		else if (downloadBuildButton.Text == "CANCEL DOWNLOAD")
		{
			parserRunning = false;
			Process[] processesParser = Process.GetProcessesByName("parser");
			Process[] array3 = processesParser;
			foreach (Process process in array3)
			{
				process.Kill();
			}
			if (downloadToken != null)
			{
				downloadToken.Cancel();
			}
			buildList.Enabled = true;
			downloadLocation.Enabled = true;
			browseButton.Enabled = true;
			build_TitlePanel.Visible = false;
			buildSplash_PictureBox.Visible = false;
			build_ReleaseDateHeader.Visible = false;
			build_ReleaseDate.Visible = false;
			build_EngineVersionHeader.Visible = false;
			build_EngineVersion.Visible = false;
			build_DownloadSizeHeader.Visible = false;
			build_DownloadSize.Visible = false;
			build_NotesBox.Visible = false;
			build_Notes.Visible = false;
			buildStatus_Label.Text = "Download Cancelled. Try again?";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			downloadextractProgress_Panel.Visible = false;
			downloadExtractStats_Panel.Visible = false;
			buildStatus_Label.Visible = true;
			buildStats_Panel.Visible = true;
			downloadBuildButton.Text = "DOWNLOAD";
			if (Directory.GetFiles(downloadLocation.Text).Length == 0 && Directory.GetDirectories(downloadLocation.Text).Length == 0)
			{
				return;
			}
			DialogResult partiallyDownloadedResult = MessageBox.Show("Download Cancelled\n\nDo you want to delete partially downloaded file(s)?", "Delete Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (partiallyDownloadedResult != DialogResult.Yes)
			{
				return;
			}
			try
			{
				File.Delete(downloadedCompressedFilePath);
				string[] directories = Directory.GetDirectories(downloadLocation.Text);
				foreach (string subDirectory in directories)
				{
					string folderName = new DirectoryInfo(subDirectory).Name;
					if (folderName == "FortniteGame" || folderName == "Engine")
					{
						Directory.Delete(subDirectory, recursive: true);
					}
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				MessageBox.Show("ERROR: Could not delete partially downloaded files:\n\n" + ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else if (downloadBuildButton.Text == "CANCEL EXTRACTION")
		{
			if (extractToken != null)
			{
				extractToken.Cancel();
			}
			buildList.Enabled = true;
			downloadLocation.Enabled = true;
			browseButton.Enabled = true;
			build_TitlePanel.Visible = false;
			buildSplash_PictureBox.Visible = false;
			build_ReleaseDateHeader.Visible = false;
			build_ReleaseDate.Visible = false;
			build_EngineVersionHeader.Visible = false;
			build_EngineVersion.Visible = false;
			build_DownloadSizeHeader.Visible = false;
			build_DownloadSize.Visible = false;
			build_NotesBox.Visible = false;
			build_Notes.Visible = false;
			buildStatus_Label.Text = "Extraction Cancelled. Try again?";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			downloadextractProgress_Panel.Visible = false;
			downloadExtractStats_Panel.Visible = false;
			buildStatus_Label.Visible = true;
			buildStats_Panel.Visible = true;
			downloadBuildButton.Text = "DOWNLOAD";
			if (Directory.GetFiles(downloadLocation.Text).Length == 0 && Directory.GetDirectories(downloadLocation.Text).Length == 0)
			{
				return;
			}
			DialogResult partiallyExtractedResult = MessageBox.Show("Extraction Cancelled\n\nDo you want to delete partially extracted files?\n(this cannot be undone)", "Delete Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (partiallyExtractedResult == DialogResult.Yes)
			{
				bool extractedDeletionSuccessful = true;
				int deletedFileCount = 0;
				buildStatus_Label.Text = "Deleting partially extracted files...";
				buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
				buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				downloadBuildButton.Text = "PLEASE WAIT...";
				await Task.Run(async () =>
				{
					try
					{
						string[] files = Directory.GetFiles(downloadLocation.Text);
						string[] directories2 = Directory.GetDirectories(downloadLocation.Text);
						string[] array4 = files;
						foreach (string file in array4)
						{
							string fileName = Path.GetFileName(file);
							if (!doNotDelete.Contains(fileName) && fileName != downloadedCompressedFileName)
							{
								File.Delete(file);
								deletedFileCount++;
							}
						}
						string[] array5 = directories2;
						foreach (string dir in array5)
						{
							string directoryName = Path.GetFileName(dir);
							if (!doNotDelete.Contains(directoryName) && directoryName != downloadedCompressedFileName)
							{
								Directory.Delete(dir, recursive: true);
								deletedFileCount++;
							}
						}
					}
					catch (Exception)
					{
						extractedDeletionSuccessful = false;
					}
				});
				if (extractedDeletionSuccessful)
				{
					buildStatus_Label.Text = $"Successfully deleted {deletedFileCount} partially extracted files!";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					downloadBuildButton.Text = "DOWNLOAD";
				}
				else if (!extractedDeletionSuccessful)
				{
					buildStatus_Label.Text = "Failed to delete all partially extracted files";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					downloadBuildButton.Text = "DOWNLOAD";
				}
			}
			else
			{
				buildStatus_Label.Text = "Extraction Cancelled. Try again?";
				buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
				buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				downloadBuildButton.Text = "DOWNLOAD";
			}
			DialogResult partiallyDownloadedResult2 = MessageBox.Show("Do you want to delete the downloaded compressed build file?\n(this cannot be undone)", "Delete File?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (partiallyDownloadedResult2 == DialogResult.Yes)
			{
				bool downloadedDeletionSuccessful = true;
				buildStatus_Label.Text = "Deleting compressed build file...";
				buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
				buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				downloadBuildButton.Text = "PLEASE WAIT...";
				await Task.Run(async () =>
				{
					try
					{
						File.Delete(downloadedCompressedFilePath);
					}
					catch (Exception)
					{
					}
				});
				if (downloadedDeletionSuccessful)
				{
					buildStatus_Label.Text = "Successfully deleted compressed build file!";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				}
				else if (!downloadedDeletionSuccessful)
				{
					buildStatus_Label.Text = "Failed to delete compressed build file";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				}
			}
			buildStatus_Label.Text = "Extraction Cancelled. Try again?";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			downloadBuildButton.Text = "DOWNLOAD";
		}
		else if (downloadBuildButton.Text == "CLOSE")
		{
			Close();
		}
	}

	private async Task StartManifestDownloader()
	{
		buildList.Enabled = false;
		downloadLocation.Enabled = false;
		browseButton.Enabled = false;
		buildStats_Panel.Visible = false;
		progress_Label.Visible = false;
		timeElapsed_Label.Visible = false;
		timeRemaining_Label.Visible = false;
		downloadSpeed_Label.Visible = false;
		diskReadSpeed_Label.Visible = false;
		diskWriteSpeed_Label.Visible = false;
		downloadExtractHeader_Label.Visible = false;
		downloadSizeStatus_Label.Visible = false;
		progress_Bar.Visible = false;
		downloadextractProgress_Panel.Visible = false;
		downloadExtractStatus_Label.Text = "Starting Download...";
		downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
		downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
		downloadExtractStatus_Label.Visible = true;
		downloadExtractStats_Panel.Visible = true;
		downloadBuildButton.Text = "CANCEL DOWNLOAD";
		progress_Bar.Value = 0;
		string parserPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "parser.exe");
		string parserArgs = $"-m {downloadBuildLink} -d \"{downloadLocation.Text}\"";
		await Task.Run(() =>
		{
			Process.GetProcessesByName("parser").ToList().ForEach((Process process) =>
			{
				process.Kill();
			});
		});
		Process downloader = new Process();
		await Task.Run(() =>
		{
			downloader.StartInfo.FileName = parserPath;
			downloader.StartInfo.Arguments = parserArgs;
			downloader.StartInfo.RedirectStandardOutput = true;
			downloader.StartInfo.UseShellExecute = false;
			downloader.StartInfo.CreateNoWindow = true;
			downloader.Start();
		});
		string logsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Logs");
		string outputFile = Path.Combine(logsFolder, "manifest_downloader_output.txt");
		await Task.Run(() =>
		{
			downloadWriter = new StreamWriter(outputFile, append: true);
			try
			{
				string downloadSpeed = "";
				string readSpeed = "";
				string writeSpeed = "";
				string downloaded = "";
				string totalDownload = "";
				FortniteParserThread = new Thread(CheckDownloader);
				FortniteParserThread.Start();
				parserRunning = true;
				Thread thread = new Thread(() =>
				{
					while (!downloader.StandardOutput.EndOfStream)
					{
						string text = downloader.StandardOutput.ReadLine();
						downloadWriter.WriteLine(text);
						try
						{
							Match match = Regex.Match(text, "Install size: (\\d+\\.\\d+) MiB");
							Match match2 = Regex.Match(text, "Progress: (\\d+\\.\\d+)% \\(.*\\), Running for (.*), ETA: (.*)");
							Match match3 = Regex.Match(text, "\\+ Download\\s+- (.+)\\(raw\\) \\/ (.+)\\(decompressed\\)");
							Match match4 = Regex.Match(text, "\\+ Disk\\s+- (.+) \\(write\\) / (.+) \\(read\\)");
							Match match5 = Regex.Match(text, "- Downloaded: (.+), Written: .+");
							if (match2.Success)
							{
								double percentage = double.Parse(match2.Groups[1].Value);
								string Elapsed = match2.Groups[2].Value;
								string ETA = match2.Groups[3].Value;
								progress_Bar.Invoke(async () =>
								{
									progress_Bar.Value = (int)percentage;
									progress_Label.Text = $"Progress: {percentage}%";
									timeElapsed_Label.Text = "Running For: " + Elapsed;
									timeRemaining_Label.Text = "Time Remaining: " + ETA;
									downloadextractProgress_Panel.BeginInvoke(async () =>
									{
										downloadExtractStatus_Label.Visible = false;
										downloadExtractHeader_Label.Visible = true;
										downloadSizeStatus_Label.Visible = true;
										progress_Bar.Visible = true;
										downloadextractProgress_Panel.Visible = true;
									});
									if (percentage == 100.0)
									{
										await Task.Delay(500);
										downloadextractProgress_Panel.Visible = false;
										progress_Label.Visible = false;
										timeElapsed_Label.Visible = false;
										timeRemaining_Label.Visible = false;
										downloadSpeed_Label.Visible = false;
										diskReadSpeed_Label.Visible = false;
										diskWriteSpeed_Label.Visible = false;
										downloadExtractHeader_Label.Visible = false;
										downloadSizeStatus_Label.Visible = false;
										progress_Bar.Visible = false;
										downloadExtractStatus_Label.Text = "Download Completed!";
										downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
										downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
										downloadExtractStatus_Label.Visible = true;
										downloadExtractStats_Panel.Visible = true;
										downloadBuildButton.Text = "CLOSE";
										buildList.Enabled = true;
										downloadLocation.Enabled = true;
										browseButton.Enabled = true;
										parserRunning = false;
										downloadextractProgress_Panel.Visible = false;
										AddNewBuild(downloadLocation.Text);
										await Task.Delay(1000);
										downloadExtractStatus_Label.Text = "A new Fortnite build is ready to play!";
										downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
										downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
									}
									else
									{
										progress_Label.Visible = true;
										timeElapsed_Label.Visible = true;
										timeRemaining_Label.Visible = true;
										downloadSpeed_Label.Visible = true;
										diskReadSpeed_Label.Visible = true;
										diskWriteSpeed_Label.Visible = true;
										downloadSizeStatus_Label.Visible = true;
										browseButton.Enabled = false;
									}
								});
							}
							else if (match3.Success)
							{
								downloadSpeed = match3.Groups[2].Value;
								downloadSpeed_Label.BeginInvoke((MethodInvoker)(() =>
								{
									downloadSpeed_Label.Text = "Download Speed: " + downloadSpeed;
								}));
							}
							else if (match4.Success)
							{
								readSpeed = match4.Groups[2].Value;
								writeSpeed = match4.Groups[1].Value;
								diskWriteSpeed_Label.BeginInvoke((MethodInvoker)(() =>
								{
									diskReadSpeed_Label.Text = "Disk Read Speed: " + readSpeed + " (read)";
									diskWriteSpeed_Label.Text = "Disk Write Speed: " + writeSpeed + " (write)";
								}));
							}
							else if (match5.Success)
							{
								downloaded = match5.Groups[1].Value;
								totalDownload = match.Groups[1].Value;
								downloadSizeStatus_Label.BeginInvoke((MethodInvoker)(() =>
								{
									downloadSizeStatus_Label.Text = downloaded + " / " + totalDownload + " MiB";
									downloadSizeStatus_Label.Left = progress_Bar.Right - downloadSizeStatus_Label.Width;
								}));
							}
							else if (text.Contains("storage full"))
							{
								MessageBox.Show("ERROR: Not enough space on this drive to download this Fortnite build\nPlease free up disk space or choose another location", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								buildList.Invoke((MethodInvoker)(() =>
								{
									buildList.Enabled = true;
									downloadLocation.Enabled = true;
									browseButton.Enabled = true;
									downloadExtractStats_Panel.Visible = false;
									downloadExtractStatus_Label.Visible = false;
									downloadBuildButton.Text = "DOWNLOAD";
								}));
								break;
							}
						}
						catch (Exception ex2)
						{
							MessageBox.Show("ERROR: There was a problem while downloading: " + ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
					downloadWriter.Flush();
					downloadWriter.Close();
				});
				thread.Start();
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR: There was a problem while downloading: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		});
	}

	private async Task StartCompressedDownloader()
	{
		downloadToken = new CancellationTokenSource();
		buildList.Enabled = false;
		downloadLocation.Enabled = false;
		browseButton.Enabled = false;
		buildStats_Panel.Visible = false;
		progress_Label.Visible = false;
		timeElapsed_Label.Visible = false;
		timeRemaining_Label.Visible = false;
		downloadSpeed_Label.Visible = false;
		diskReadSpeed_Label.Visible = false;
		diskWriteSpeed_Label.Visible = false;
		downloadExtractHeader_Label.Visible = false;
		downloadSizeStatus_Label.Visible = false;
		progress_Bar.Visible = false;
		downloadextractProgress_Panel.Visible = false;
		downloadExtractStatus_Label.Text = "Starting Download...";
		downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
		downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
		downloadExtractStatus_Label.Visible = true;
		downloadExtractStats_Panel.Visible = true;
		downloadBuildButton.Text = "CANCEL DOWNLOAD";
		progress_Bar.Value = 0;
		HttpClient httpClient = new HttpClient();
		HttpResponseMessage responseMessage = await httpClient.GetAsync(downloadBuildLink, HttpCompletionOption.ResponseHeadersRead);
		if (responseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			MessageBox.Show("ERROR: The download link for the Fortnite build is invalid\n\nPlease try a different build", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			downloadExtractStats_Panel.Visible = false;
			downloadextractProgress_Panel.Visible = false;
			buildList.Enabled = true;
			downloadLocation.Enabled = true;
			browseButton.Enabled = true;
			build_TitlePanel.Visible = false;
			buildSplash_PictureBox.Visible = false;
			build_ReleaseDateHeader.Visible = false;
			build_ReleaseDate.Visible = false;
			build_EngineVersionHeader.Visible = false;
			build_EngineVersion.Visible = false;
			build_DownloadSizeHeader.Visible = false;
			build_DownloadSize.Visible = false;
			build_NotesBox.Visible = false;
			build_Notes.Visible = false;
			buildStatus_Label.Text = "Download Link is Invalid. Try another build?";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			downloadextractProgress_Panel.Visible = false;
			downloadExtractStats_Panel.Visible = false;
			buildStatus_Label.Visible = true;
			buildStats_Panel.Visible = true;
			downloadBuildButton.Text = "DOWNLOAD";
			return;
		}
		long bytesReceived = 0L;
		long totalDownloadSize = Convert.ToInt64(responseMessage.Content.Headers.ContentLength);
		DriveInfo drive = new DriveInfo(Path.GetPathRoot(downloadLocation.Text));
		long driveSpaceAvailable = drive.AvailableFreeSpace;
		if (totalDownloadSize > driveSpaceAvailable)
		{
			MessageBox.Show("ERROR: Not enough space on this drive to download this Fortnite build\n\nPlease free up disk space or choose another location", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			buildList.Enabled = true;
			downloadLocation.Enabled = true;
			browseButton.Enabled = true;
			downloadExtractStats_Panel.Visible = false;
			downloadExtractStatus_Label.Visible = false;
			downloadBuildButton.Text = "DOWNLOAD";
			build_TitlePanel.Visible = false;
			buildSplash_PictureBox.Visible = false;
			build_ReleaseDateHeader.Visible = false;
			build_ReleaseDate.Visible = false;
			build_EngineVersionHeader.Visible = false;
			build_EngineVersion.Visible = false;
			build_DownloadSizeHeader.Visible = false;
			build_DownloadSize.Visible = false;
			build_NotesBox.Visible = false;
			build_Notes.Visible = false;
			buildStatus_Label.Text = "Not enough free disk space";
			buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
			buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
			downloadextractProgress_Panel.Visible = false;
			downloadExtractStats_Panel.Visible = false;
			buildStatus_Label.Visible = true;
			buildStats_Panel.Visible = true;
		}
		else
		{
			if (downloadToken.IsCancellationRequested)
			{
				return;
			}
			PerformanceCounter diskWriteCounter = await CreateDiskWriteCounterAsync();
			PerformanceCounter diskReadCounter = new PerformanceCounter("PhysicalDisk", "Disk Read Bytes/sec", "_Total");
			await httpClient.GetAsync(downloadBuildLink, HttpCompletionOption.ResponseHeadersRead, downloadToken.Token);
			Stream stream = await responseMessage.Content.ReadAsStreamAsync();
			try
			{
				byte[] buffer = new byte[4096];
				Stopwatch downloadDuration = new Stopwatch();
				downloadDuration.Start();
				System.Windows.Forms.Timer downloadUItimer = new System.Windows.Forms.Timer();
				downloadUItimer.Interval = 1000;
				downloadUItimer.Tick += (object? s, EventArgs e) =>
				{
					if (downloadToken.IsCancellationRequested)
					{
						downloadUItimer.Stop();
						downloadToken.Cancel();
					}
					else if (bytesReceived < totalDownloadSize)
					{
						if (downloadToken.IsCancellationRequested)
						{
							downloadUItimer.Stop();
							downloadToken.Cancel();
						}
						else
						{
							downloadExtractStatus_Label.Visible = false;
							downloadExtractHeader_Label.Text = "Downloading...";
							downloadExtractHeader_Label.Visible = true;
							progress_Bar.Visible = true;
							downloadextractProgress_Panel.Visible = true;
							progress_Label.Visible = true;
							timeElapsed_Label.Visible = true;
							timeRemaining_Label.Visible = true;
							downloadSpeed_Label.Visible = true;
							diskReadSpeed_Label.Visible = true;
							diskWriteSpeed_Label.Visible = true;
							downloadSizeStatus_Label.Visible = true;
							double value = (double)totalDownloadSize / ((double)bytesReceived / downloadDuration.Elapsed.TotalSeconds);
							TimeSpan timeSpan = TimeSpan.FromSeconds(value);
							double num = totalDownloadSize;
							double num2 = (double)bytesReceived / downloadDuration.Elapsed.TotalSeconds;
							double value2 = (double)(totalDownloadSize - bytesReceived) / num2;
							double num3 = (double)bytesReceived / num * 100.0;
							int val = (int)Math.Round(num3);
							string text = num3.ToString("N2");
							double value3 = (double)bytesReceived / downloadDuration.Elapsed.TotalSeconds / 1048576.0;
							double value4 = (double)diskReadCounter.NextValue() / 1048576.0;
							double value5 = (double)diskWriteCounter.NextValue() / 1048576.0;
							double value6 = (double)bytesReceived / 1048576.0;
							double value7 = (double)totalDownloadSize / 1048576.0;
							progress_Bar.Value = Math.Min(Math.Max(val, 0), 100);
							timeElapsed_Label.Text = "Running for: " + downloadDuration.Elapsed.ToString("hh\\:mm\\:ss");
							timeRemaining_Label.Text = "Time Remaining: " + TimeSpan.FromSeconds(value2).ToString("hh\\:mm\\:ss");
							downloadSpeed_Label.Text = $"Download Speed: {value3:N2} MiB/s";
							diskReadSpeed_Label.Text = $"Disk Read Speed: {value4:N2} MiB/s";
							diskWriteSpeed_Label.Text = $"Disk Write Speed: {value5:N2} MiB/s";
							downloadSizeStatus_Label.Text = $"{value6:N2} / {value7:N2} MiB";
							downloadSizeStatus_Label.Left = progress_Bar.Right - downloadSizeStatus_Label.Width;
							progress_Label.Text = $"Progress: {num3:N2}%";
						}
					}
					else
					{
						downloadUItimer.Stop();
						downloadDuration.Stop();
					}
				};
				downloadUItimer.Start();
				try
				{
					await Task.Run(async () =>
					{
						using FileStream fileStream = new FileStream(downloadedCompressedFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true);
						while (true)
						{
							if (downloadToken.IsCancellationRequested)
							{
								throw new OperationCanceledException();
							}
							int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, downloadToken.Token);
							if (bytesRead == 0)
							{
								break;
							}
							bytesReceived += bytesRead;
							await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), downloadToken.Token);
						}
					});
				}
				catch (OperationCanceledException)
				{
					return;
				}
				catch (Exception ex2)
				{
					Exception ex3 = ex2;
					MessageBox.Show("ERROR: Error during compressed file downloader:\n\n" + ex3.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					downloadUItimer.Stop();
					downloadDuration.Stop();
					downloadToken.Cancel();
					downloadextractProgress_Panel.Visible = false;
					downloadExtractStats_Panel.Visible = false;
					buildList.Enabled = true;
					downloadLocation.Enabled = true;
					browseButton.Enabled = true;
					build_TitlePanel.Visible = false;
					buildSplash_PictureBox.Visible = false;
					build_ReleaseDateHeader.Visible = false;
					build_ReleaseDate.Visible = false;
					build_EngineVersionHeader.Visible = false;
					build_EngineVersion.Visible = false;
					build_DownloadSizeHeader.Visible = false;
					build_DownloadSize.Visible = false;
					build_NotesBox.Visible = false;
					build_Notes.Visible = false;
					buildStatus_Label.Text = "Download Failed. Try again?";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					buildStatus_Label.Visible = true;
					buildStats_Panel.Visible = true;
					downloadBuildButton.Text = "DOWNLOAD";
					return;
				}
				downloadUItimer.Stop();
				downloadDuration.Stop();
			}
			finally
			{
				if (stream != null)
				{
					((IDisposable)stream).Dispose();
				}
			}
			if (downloadToken.IsCancellationRequested)
			{
				return;
			}
			if (bytesReceived < totalDownloadSize)
			{
				MessageBox.Show("ERROR: The download did not finish.\nPlease try again.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			progress_Bar.Value = 100;
			progress_Label.Text = "Progress: 100%";
			if (downloadToken != null)
			{
				downloadToken.Cancel();
			}
			await Task.Delay(1000);
			downloadextractProgress_Panel.Visible = false;
			progress_Label.Visible = false;
			timeElapsed_Label.Visible = false;
			timeRemaining_Label.Visible = false;
			downloadSpeed_Label.Visible = false;
			diskReadSpeed_Label.Visible = false;
			diskWriteSpeed_Label.Visible = false;
			downloadExtractStatus_Label.Text = "Download Completed!";
			downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
			downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
			downloadExtractStatus_Label.Visible = true;
			downloadBuildButton.Text = "PLEASE WAIT...";
			await Task.Delay(2000);
			long compressedFileSize = new FileInfo(downloadedCompressedFilePath).Length;
			DriveInfo extractDrive = new DriveInfo(Path.GetPathRoot(downloadLocation.Text));
			long extractDriveFreeBytes = extractDrive.AvailableFreeSpace;
			if ((double)compressedFileSize * 2.3 > (double)extractDriveFreeBytes)
			{
				DialogResult result = MessageBox.Show("ERROR: Not enough space on the drive to extract the compressed file. Please free up disk space or choose another location\n\nDo you want to delete the files you download?", "ERROR", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
				if (result == DialogResult.Yes)
				{
					await Task.Run(async () =>
					{
						try
						{
							File.Delete(downloadedCompressedFilePath);
						}
						catch (Exception)
						{
						}
					});
				}
				downloadExtractStats_Panel.Visible = false;
				downloadextractProgress_Panel.Visible = false;
				buildList.Enabled = true;
				downloadLocation.Enabled = true;
				browseButton.Enabled = true;
				build_TitlePanel.Visible = false;
				buildSplash_PictureBox.Visible = false;
				build_ReleaseDateHeader.Visible = false;
				build_ReleaseDate.Visible = false;
				build_EngineVersionHeader.Visible = false;
				build_EngineVersion.Visible = false;
				build_DownloadSizeHeader.Visible = false;
				build_DownloadSize.Visible = false;
				build_NotesBox.Visible = false;
				build_Notes.Visible = false;
				buildStatus_Label.Text = "Not enough space on drive to extract";
				buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
				buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
				downloadextractProgress_Panel.Visible = false;
				downloadExtractStats_Panel.Visible = false;
				buildStatus_Label.Visible = true;
				buildStats_Panel.Visible = true;
				downloadBuildButton.Text = "DOWNLOAD";
				return;
			}
			downloadExtractStatus_Label.Text = "Extraction Starts in 3...";
			downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
			downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
			await Task.Delay(1000);
			downloadExtractStatus_Label.Text = "Extraction Starts in 2...";
			downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
			downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
			await Task.Delay(1000);
			downloadExtractStatus_Label.Text = "Extraction Starts in 1...";
			downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
			downloadExtractStatus_Label.Top = (downloadExtractStats_Panel.Height - downloadExtractStatus_Label.Height) / 2;
			await Task.Delay(1000);
			downloadExtractStatus_Label.Visible = false;
			downloadSizeStatus_Label.Text = "0.00 / 0.00 MiB";
			downloadSizeStatus_Label.Left = progress_Bar.Right - downloadSizeStatus_Label.Width;
			progress_Label.Text = "Progress: 0.00%";
			timeElapsed_Label.Text = "Running For: 00:00:00";
			timeRemaining_Label.Text = "Running For: 00:00:00";
			downloadSpeed_Label.Text = "Extraction Speed: 0.00 MiB/s";
			diskReadSpeed_Label.Text = "Disk Read Speed: 0.00 MiB/s";
			diskWriteSpeed_Label.Text = "Disk Write Speed: 0.00 MiB/s";
			progress_Label.Visible = true;
			timeElapsed_Label.Visible = true;
			timeRemaining_Label.Visible = true;
			downloadSpeed_Label.Visible = true;
			diskReadSpeed_Label.Visible = true;
			diskWriteSpeed_Label.Visible = true;
			downloadBuildButton.Text = "CANCEL EXTRACTION";
			downloadExtractHeader_Label.Text = "Extracting...";
			downloadExtractHeader_Label.Visible = true;
			downloadSizeStatus_Label.Visible = true;
			progress_Bar.Value = 0;
			progress_Bar.Visible = true;
			downloadextractProgress_Panel.Visible = true;
			extractToken = new CancellationTokenSource();
			IArchive archive = ArchiveFactory.Open(downloadedCompressedFilePath);
			try
			{
				long totalSize = archive.Entries.Where((IArchiveEntry entry) => !entry.IsDirectory).Sum((IArchiveEntry entry) => entry.Size);
				long extractedBytes = 0L;
				double percentExtracted = 0.0;
				DateTime startTime = DateTime.Now;
				bool extractionCanceled = false;
				System.Windows.Forms.Timer extractionTimer = new System.Windows.Forms.Timer();
				extractionTimer.Interval = 1000;
				extractionTimer.Tick += (object? s, EventArgs e) =>
				{
					if (!extractionCanceled)
					{
						TimeSpan elapsedTime = DateTime.Now - startTime;
						double bytesPerSecond = (double)extractedBytes / elapsedTime.TotalSeconds;
						long num = totalSize - extractedBytes;
						double value = (double)num / bytesPerSecond;
						TimeSpan timeRemaining = TimeSpan.FromSeconds(value);
						double diskReadSpeed = (double)diskReadCounter.NextValue() / 1048576.0;
						double diskWriteSpeed = (double)diskWriteCounter.NextValue() / 1048576.0;
						Invoke(() =>
						{
							progress_Bar.Value = (int)percentExtracted;
							downloadSizeStatus_Label.Text = $"{(double)extractedBytes / 1048576.0:N2} / {(double)totalSize / 1048576.0:N2} MiB";
							downloadSizeStatus_Label.Left = progress_Bar.Right - downloadSizeStatus_Label.Width;
							progress_Label.Text = $"Progress: {percentExtracted}%";
							timeElapsed_Label.Text = "Running For: " + elapsedTime.ToString("hh\\:mm\\:ss");
							timeRemaining_Label.Text = "Time Remaining: " + timeRemaining.ToString("hh\\:mm\\:ss");
							downloadSpeed_Label.Text = $"Extraction Speed: {bytesPerSecond / 1048576.0:N2} MiB/s";
							diskReadSpeed_Label.Text = $"Disk Read Speed: {diskReadSpeed:N2} MiB/s";
							diskWriteSpeed_Label.Text = $"Disk Write Speed: {diskWriteSpeed:N2} MiB/s";
						});
					}
				};
				extractionTimer.Start();
				try
				{
					await Task.Run(() =>
					{
						foreach (IArchiveEntry entry in archive.Entries)
						{
							if (!entry.IsDirectory)
							{
								string path = Path.Combine(downloadLocation.Text, entry.Key);
								string directoryName = Path.GetDirectoryName(path);
								if (!Directory.Exists(directoryName))
								{
									Directory.CreateDirectory(directoryName);
								}
								using Stream stream2 = entry.OpenEntryStream();
								using FileStream fileStream = File.Create(path);
								byte[] array = new byte[4096];
								int num;
								while ((num = stream2.Read(array, 0, array.Length)) > 0)
								{
									fileStream.Write(array, 0, num);
									extractedBytes += num;
									percentExtracted = Math.Round((double)extractedBytes / (double)totalSize * 100.0, 2);
									extractToken.Token.ThrowIfCancellationRequested();
								}
							}
						}
					}, extractToken.Token);
					extractionTimer.Stop();
					if (extractionCanceled)
					{
						return;
					}
					archive.Dispose();
					extractionTimer.Stop();
					extractToken.Cancel();
					buildList.Enabled = true;
					downloadLocation.Enabled = true;
					browseButton.Enabled = true;
					build_TitlePanel.Visible = false;
					buildSplash_PictureBox.Visible = false;
					build_ReleaseDateHeader.Visible = false;
					build_ReleaseDate.Visible = false;
					build_EngineVersionHeader.Visible = false;
					build_EngineVersion.Visible = false;
					build_DownloadSizeHeader.Visible = false;
					build_DownloadSize.Visible = false;
					build_NotesBox.Visible = false;
					build_Notes.Visible = false;
					buildStatus_Label.Text = "Extraction Completed!";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					downloadextractProgress_Panel.Visible = false;
					downloadExtractStats_Panel.Visible = false;
					buildStatus_Label.Visible = true;
					buildStats_Panel.Visible = true;
					downloadBuildButton.Text = "CLOSE";
					AddNewBuild(downloadLocation.Text);
					await Task.Delay(1000);
					DialogResult extractionCompletedResult = MessageBox.Show("Fortnite " + buildList.Text + " is ready to play!\n\nDo you want to delete the compressed build file?\n(not needed anymore)\n\nThis cannot be undone", "Success!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
					if (extractionCompletedResult != DialogResult.Yes)
					{
						return;
					}
					bool extractionSuccessful = true;
					buildStatus_Label.Text = "Deleting compressed build file...";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					downloadBuildButton.Text = "PLEASE WAIT...";
					await Task.Run(() =>
					{
						try
						{
							File.Delete(downloadedCompressedFilePath);
							extractionSuccessful = true;
						}
						catch (Exception)
						{
							extractionSuccessful = false;
						}
					});
					if (extractionSuccessful)
					{
						buildStatus_Label.Text = "Successfully deleted compressed build file!";
						buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
						buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
						downloadBuildButton.Text = "CLOSE";
						await Task.Delay(1000);
						buildStatus_Label.Text = "A new Fortnite build is ready to play!";
						buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
						buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					}
					else if (!extractionSuccessful)
					{
						downloadExtractStatus_Label.Text = "Failed to delete compressed build file";
						buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
						buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
						downloadBuildButton.Text = "CLOSE";
						await Task.Delay(1000);
						buildStatus_Label.Text = "A new Fortnite build is ready to play!";
						buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
						buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					}
				}
				catch (OperationCanceledException)
				{
					archive.Dispose();
					extractionCanceled = true;
					extractionTimer.Stop();
				}
				catch (Exception ex5)
				{
					archive.Dispose();
					extractionTimer.Stop();
					extractToken.Cancel();
					buildList.Enabled = true;
					downloadLocation.Enabled = true;
					browseButton.Enabled = true;
					build_TitlePanel.Visible = false;
					buildSplash_PictureBox.Visible = false;
					build_ReleaseDateHeader.Visible = false;
					build_ReleaseDate.Visible = false;
					build_EngineVersionHeader.Visible = false;
					build_EngineVersion.Visible = false;
					build_DownloadSizeHeader.Visible = false;
					build_DownloadSize.Visible = false;
					build_NotesBox.Visible = false;
					build_Notes.Visible = false;
					buildStatus_Label.Text = "Extraction Failed. Try again?";
					buildStatus_Label.Left = (buildStats_Panel.Width - buildStatus_Label.Width) / 2;
					buildStatus_Label.Top = (buildStats_Panel.Height - buildStatus_Label.Height) / 2;
					downloadBuildButton.Text = "DOWNLOAD";
					downloadextractProgress_Panel.Visible = false;
					downloadExtractStats_Panel.Visible = false;
					buildStatus_Label.Visible = true;
					buildStats_Panel.Visible = true;
					MessageBox.Show("ERROR: Something went wrong during the extraction process:\n\n" + ex5.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			finally
			{
				if (archive != null)
				{
					archive.Dispose();
				}
			}
		}
	}

	private static void TakeSnapshot(string folderPath, List<string> doNotDelete)
	{
		doNotDelete.Add(folderPath);
		try
		{
			string[] files = Directory.GetFiles(folderPath);
			string[] array = files;
			foreach (string item in array)
			{
				doNotDelete.Add(item);
			}
			string[] directories = Directory.GetDirectories(folderPath);
			string[] array2 = directories;
			foreach (string folderPath2 in array2)
			{
				TakeSnapshot(folderPath2, doNotDelete);
			}
		}
		catch
		{
		}
	}

	private async Task<PerformanceCounter> CreateDiskWriteCounterAsync()
	{
		return await Task.Run(() => new PerformanceCounter("PhysicalDisk", "Disk Write Bytes/sec", "_Total"));
	}

	public async void AddNewBuild(string downloadPath)
	{
		string[] files = Directory.GetFiles(downloadPath, "FortniteClient-Win64-Shipping.exe", SearchOption.AllDirectories);
		string parentFolder = Path.GetDirectoryName(files[0]);
		string fortPath = parentFolder + "\\FortniteClient-Win64-Shipping.exe";
		Match match = Regex.Match(await manage_processes.FortniteVersionFinder(fortPath), "Version: (.*?) \\| Build: (.*?) \\|");
		if (match.Success)
		{
			string formattedVersionInfo = match.Groups[1].Value + " [" + match.Groups[2].Value + "]";
			string registryValue = downloadPath + " | " + formattedVersionInfo;
			RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher", writable: true);
			if (key == null)
			{
				key = Registry.CurrentUser.CreateSubKey("Software\\ButterflyLauncher");
			}
			string[] existingValues = (string[])key.GetValue("ButterflyLauncher_InstalledVersions", new string[0]);
			List<string> newValues = new List<string>(existingValues) { registryValue };
			key.SetValue("ButterflyLauncher_InstalledVersions", newValues.ToArray(), RegistryValueKind.MultiString);
			key.Close();
		}
		_home.destinationList.Items.Add(downloadPath);
	}

	public void CheckDownloader()
	{
		while (parserRunning)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName("parser");
				if (processesByName.Length != 0)
				{
					downloadBuildButton.Invoke((MethodInvoker)(() =>
					{
						downloadBuildButton.Text = "CANCEL DOWNLOAD";
					}));
				}
				else
				{
					downloadBuildButton.Invoke((MethodInvoker)(() =>
					{
						downloadBuildButton.Text = "DOWNLOAD";
						buildList.Enabled = true;
						downloadLocation.Enabled = true;
						browseButton.Enabled = true;
						downloadExtractStats_Panel.Visible = false;
						downloadExtractStatus_Label.Visible = false;
						progress_Bar.Visible = false;
						progress_Label.Visible = false;
						timeElapsed_Label.Visible = false;
						timeRemaining_Label.Visible = false;
						downloadSpeed_Label.Visible = false;
						diskReadSpeed_Label.Visible = false;
						diskWriteSpeed_Label.Visible = false;
						downloadExtractStatus_Label.Visible = true;
						downloadExtractStatus_Label.Text = "Download Failed. Try again?";
						downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
						downloadExtractStatus_Label.Visible = true;
						downloadExtractStats_Panel.Visible = true;
					}));
					DialogResult dialogResult = MessageBox.Show("ERROR: Downloader quit unexpectedly\n\nDo you want to delete partially downloaded files?", "Delete Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
					if (dialogResult == DialogResult.Yes)
					{
						try
						{
							string[] directories = Directory.GetDirectories(downloadLocation.Text);
							foreach (string path in directories)
							{
								DirectoryInfo directoryInfo = new DirectoryInfo(path);
								if (directoryInfo.Name == "FortniteGame" || directoryInfo.Name == "Engine")
								{
									Directory.Delete(path, recursive: true);
								}
							}
							downloadExtractStatus_Label.Text = "Successfully deleted partially downloaded files";
							downloadExtractStatus_Label.Left = (downloadExtractStats_Panel.Width - downloadExtractStatus_Label.Width) / 2;
							downloadBuildButton.Text = "DOWNLOAD";
							break;
						}
						catch
						{
							break;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(1000);
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButtons.Left)
		{
			Capture = false;
			Message m = Message.Create(Handle, 161, new IntPtr(2), IntPtr.Zero);
			WndProc(ref m);
		}
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		_home.Location = new Point(Location.X - (_home.Width - Width) / 2, Location.Y - (_home.Height - Height) / 2);
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		if (DwmSetWindowAttribute(Handle, 19, new int[1] { 1 }, 4) != 0)
		{
			DwmSetWindowAttribute(Handle, 20, new int[1] { 1 }, 4);
		}
	}

	private void build_Notes_MouseDown(object sender, MouseEventArgs e)
	{
		build_TitleLabel.Focus();
	}

	private void DownloadBuildsClosing(object sender, FormClosingEventArgs e)
	{
		parserRunning = false;
		Process[] processesByName = Process.GetProcessesByName("parser");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			process.Kill();
		}
		parserRunning = false;
		_home.Activate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.DownloadBuildsForm));
		this.destinationLabel = new System.Windows.Forms.Label();
		this.versionLabel = new System.Windows.Forms.Label();
		this.buildList = new Guna.UI2.WinForms.Guna2ComboBox();
		this.downloadLocation = new Guna.UI2.WinForms.Guna2TextBox();
		this.browseButton = new Guna.UI2.WinForms.Guna2Button();
		this.progress_Bar = new Guna.UI2.WinForms.Guna2ProgressBar();
		this.buildStats_Panel = new System.Windows.Forms.Panel();
		this.buildStatus_Label = new System.Windows.Forms.Label();
		this.buildValuesLayout_Panel = new System.Windows.Forms.TableLayoutPanel();
		this.build_NotesBox = new System.Windows.Forms.GroupBox();
		this.build_Notes = new System.Windows.Forms.RichTextBox();
		this.buildDataLayout_Panel = new System.Windows.Forms.TableLayoutPanel();
		this.build_ReleaseDateHeader = new System.Windows.Forms.Label();
		this.build_ReleaseDate = new System.Windows.Forms.Label();
		this.build_EngineVersionHeader = new System.Windows.Forms.Label();
		this.build_DownloadSize = new System.Windows.Forms.Label();
		this.build_EngineVersion = new System.Windows.Forms.Label();
		this.build_DownloadSizeHeader = new System.Windows.Forms.Label();
		this.build_TitlePanel = new System.Windows.Forms.Panel();
		this.build_TitleLabel = new System.Windows.Forms.Label();
		this.buildSplash_PictureBox = new System.Windows.Forms.PictureBox();
		this.downloadExtractStats_Panel = new System.Windows.Forms.Panel();
		this.downloadExtractStatus_Label = new System.Windows.Forms.Label();
		this.statsLayout_Panel = new System.Windows.Forms.TableLayoutPanel();
		this.progress_Label = new System.Windows.Forms.Label();
		this.diskWriteSpeed_Label = new System.Windows.Forms.Label();
		this.timeRemaining_Label = new System.Windows.Forms.Label();
		this.timeElapsed_Label = new System.Windows.Forms.Label();
		this.downloadSpeed_Label = new System.Windows.Forms.Label();
		this.diskReadSpeed_Label = new System.Windows.Forms.Label();
		this.downloadextractProgress_Panel = new System.Windows.Forms.Panel();
		this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.downloadSizeStatus_Label = new System.Windows.Forms.Label();
		this.downloadExtractHeader_Label = new System.Windows.Forms.Label();
		this.downloadBuildButton = new Guna.UI2.WinForms.Guna2Button();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.buildStats_Panel.SuspendLayout();
		this.buildValuesLayout_Panel.SuspendLayout();
		this.build_NotesBox.SuspendLayout();
		this.buildDataLayout_Panel.SuspendLayout();
		this.build_TitlePanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.buildSplash_PictureBox).BeginInit();
		this.downloadExtractStats_Panel.SuspendLayout();
		this.statsLayout_Panel.SuspendLayout();
		this.downloadextractProgress_Panel.SuspendLayout();
		this.tableLayoutPanel4.SuspendLayout();
		this.tableLayoutPanel3.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		base.SuspendLayout();
		this.destinationLabel.AutoSize = true;
		this.destinationLabel.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.destinationLabel.ForeColor = System.Drawing.Color.White;
		this.destinationLabel.Location = new System.Drawing.Point(0, 80);
		this.destinationLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.destinationLabel.Name = "destinationLabel";
		this.destinationLabel.Size = new System.Drawing.Size(102, 19);
		this.destinationLabel.TabIndex = 12;
		this.destinationLabel.Text = "Destination:";
		this.versionLabel.AutoSize = true;
		this.versionLabel.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.versionLabel.ForeColor = System.Drawing.Color.White;
		this.versionLabel.Location = new System.Drawing.Point(0, 5);
		this.versionLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.versionLabel.Name = "versionLabel";
		this.versionLabel.Size = new System.Drawing.Size(248, 19);
		this.versionLabel.TabIndex = 10;
		this.versionLabel.Text = "Choose a version to download:";
		this.buildList.BackColor = System.Drawing.Color.Transparent;
		this.buildList.BorderThickness = 0;
		this.buildList.CustomizableEdges = customizableEdges;
		this.buildList.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.buildList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.buildList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.buildList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.buildList.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.buildList.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.buildList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.buildList.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.buildList.ForeColor = System.Drawing.Color.White;
		this.buildList.IntegralHeight = false;
		this.buildList.ItemHeight = 30;
		this.buildList.Location = new System.Drawing.Point(0, 34);
		this.buildList.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.buildList.MaxDropDownItems = 12;
		this.buildList.Name = "buildList";
		this.buildList.ShadowDecoration.CustomizableEdges = customizableEdges2;
		this.buildList.Size = new System.Drawing.Size(604, 36);
		this.buildList.TabIndex = 22;
		this.buildList.DropDown += new System.EventHandler(this.buildList_DropDown);
		this.buildList.SelectedIndexChanged += new System.EventHandler(this.buildList_SelectedIndexChanged);
		this.buildList.DropDownClosed += new System.EventHandler(this.buildList_DropDownClosed);
		this.downloadLocation.BorderThickness = 0;
		this.downloadLocation.CustomizableEdges = customizableEdges3;
		this.downloadLocation.DefaultText = "";
		this.downloadLocation.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.downloadLocation.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.downloadLocation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.downloadLocation.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.downloadLocation.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.downloadLocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.downloadLocation.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.downloadLocation.ForeColor = System.Drawing.Color.White;
		this.downloadLocation.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.downloadLocation.Location = new System.Drawing.Point(0, 5);
		this.downloadLocation.Margin = new System.Windows.Forms.Padding(0, 5, 3, 5);
		this.downloadLocation.Name = "downloadLocation";
		this.downloadLocation.PasswordChar = '\0';
		this.downloadLocation.PlaceholderText = "Choose location to save download";
		this.downloadLocation.ReadOnly = true;
		this.downloadLocation.SelectedText = "";
		this.downloadLocation.ShadowDecoration.CustomizableEdges = customizableEdges4;
		this.downloadLocation.Size = new System.Drawing.Size(559, 41);
		this.downloadLocation.TabIndex = 23;
		this.browseButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.browseButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_BrowseIcon;
		this.browseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.browseButton.CustomizableEdges = customizableEdges5;
		this.browseButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.browseButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.browseButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.browseButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.browseButton.FillColor = System.Drawing.Color.Transparent;
		this.browseButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.browseButton.ForeColor = System.Drawing.Color.White;
		this.browseButton.Location = new System.Drawing.Point(565, 5);
		this.browseButton.Margin = new System.Windows.Forms.Padding(3, 5, 0, 5);
		this.browseButton.Name = "browseButton";
		this.browseButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
		this.browseButton.Size = new System.Drawing.Size(38, 41);
		this.browseButton.TabIndex = 24;
		this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
		this.progress_Bar.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.progress_Bar.CustomizableEdges = customizableEdges7;
		this.progress_Bar.Location = new System.Drawing.Point(11, 43);
		this.progress_Bar.Margin = new System.Windows.Forms.Padding(0);
		this.progress_Bar.Name = "progress_Bar";
		this.progress_Bar.ProgressBrushMode = Guna.UI2.WinForms.Enums.BrushMode.Solid;
		this.progress_Bar.ProgressColor = System.Drawing.Color.FromArgb(0, 192, 0);
		this.progress_Bar.ProgressColor2 = System.Drawing.Color.FromArgb(0, 192, 0);
		this.progress_Bar.ShadowDecoration.CustomizableEdges = customizableEdges8;
		this.progress_Bar.Size = new System.Drawing.Size(564, 22);
		this.progress_Bar.TabIndex = 25;
		this.progress_Bar.Text = "guna2ProgressBar1";
		this.progress_Bar.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
		this.progress_Bar.Visible = false;
		this.buildStats_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.buildStats_Panel.Controls.Add(this.buildStatus_Label);
		this.buildStats_Panel.Controls.Add(this.buildValuesLayout_Panel);
		this.buildStats_Panel.Controls.Add(this.build_TitlePanel);
		this.buildStats_Panel.Controls.Add(this.buildSplash_PictureBox);
		this.buildStats_Panel.Location = new System.Drawing.Point(12, 178);
		this.buildStats_Panel.Name = "buildStats_Panel";
		this.buildStats_Panel.Size = new System.Drawing.Size(604, 256);
		this.buildStats_Panel.TabIndex = 116;
		this.buildStatus_Label.AutoSize = true;
		this.buildStatus_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.buildStatus_Label.ForeColor = System.Drawing.Color.White;
		this.buildStatus_Label.Location = new System.Drawing.Point(174, 105);
		this.buildStatus_Label.Name = "buildStatus_Label";
		this.buildStatus_Label.Size = new System.Drawing.Size(214, 24);
		this.buildStatus_Label.TabIndex = 33;
		this.buildStatus_Label.Text = "Download Cancelled";
		this.buildStatus_Label.Visible = false;
		this.buildValuesLayout_Panel.AutoSize = true;
		this.buildValuesLayout_Panel.ColumnCount = 2;
		this.buildValuesLayout_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.buildValuesLayout_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.buildValuesLayout_Panel.Controls.Add(this.build_NotesBox, 1, 0);
		this.buildValuesLayout_Panel.Controls.Add(this.buildDataLayout_Panel, 0, 0);
		this.buildValuesLayout_Panel.Location = new System.Drawing.Point(200, 51);
		this.buildValuesLayout_Panel.Name = "buildValuesLayout_Panel";
		this.buildValuesLayout_Panel.RowCount = 1;
		this.buildValuesLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.buildValuesLayout_Panel.Size = new System.Drawing.Size(395, 196);
		this.buildValuesLayout_Panel.TabIndex = 118;
		this.build_NotesBox.AutoSize = true;
		this.build_NotesBox.BackColor = System.Drawing.Color.Transparent;
		this.build_NotesBox.Controls.Add(this.build_Notes);
		this.build_NotesBox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.build_NotesBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.build_NotesBox.ForeColor = System.Drawing.Color.White;
		this.build_NotesBox.Location = new System.Drawing.Point(152, 3);
		this.build_NotesBox.Name = "build_NotesBox";
		this.build_NotesBox.Size = new System.Drawing.Size(240, 190);
		this.build_NotesBox.TabIndex = 34;
		this.build_NotesBox.TabStop = false;
		this.build_NotesBox.Text = "Build Notes:";
		this.build_NotesBox.Visible = false;
		this.build_Notes.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.build_Notes.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.build_Notes.Dock = System.Windows.Forms.DockStyle.Fill;
		this.build_Notes.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.build_Notes.ForeColor = System.Drawing.Color.White;
		this.build_Notes.Location = new System.Drawing.Point(3, 22);
		this.build_Notes.Margin = new System.Windows.Forms.Padding(0);
		this.build_Notes.Name = "build_Notes";
		this.build_Notes.ReadOnly = true;
		this.build_Notes.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.build_Notes.Size = new System.Drawing.Size(234, 165);
		this.build_Notes.TabIndex = 0;
		this.build_Notes.Text = "";
		this.build_Notes.Visible = false;
		this.build_Notes.MouseDown += new System.Windows.Forms.MouseEventHandler(this.build_Notes_MouseDown);
		this.buildDataLayout_Panel.AutoSize = true;
		this.buildDataLayout_Panel.ColumnCount = 1;
		this.buildDataLayout_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.buildDataLayout_Panel.Controls.Add(this.build_ReleaseDateHeader, 0, 0);
		this.buildDataLayout_Panel.Controls.Add(this.build_ReleaseDate, 0, 1);
		this.buildDataLayout_Panel.Controls.Add(this.build_EngineVersionHeader, 0, 2);
		this.buildDataLayout_Panel.Controls.Add(this.build_DownloadSize, 0, 5);
		this.buildDataLayout_Panel.Controls.Add(this.build_EngineVersion, 0, 3);
		this.buildDataLayout_Panel.Controls.Add(this.build_DownloadSizeHeader, 0, 4);
		this.buildDataLayout_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.buildDataLayout_Panel.Location = new System.Drawing.Point(3, 3);
		this.buildDataLayout_Panel.Name = "buildDataLayout_Panel";
		this.buildDataLayout_Panel.RowCount = 6;
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.94967f));
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.949669f));
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.949669f));
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.949669f));
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.647058f));
		this.buildDataLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.470589f));
		this.buildDataLayout_Panel.Size = new System.Drawing.Size(143, 190);
		this.buildDataLayout_Panel.TabIndex = 1;
		this.build_ReleaseDateHeader.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.build_ReleaseDateHeader.AutoSize = true;
		this.build_ReleaseDateHeader.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.build_ReleaseDateHeader.ForeColor = System.Drawing.Color.White;
		this.build_ReleaseDateHeader.Location = new System.Drawing.Point(3, 12);
		this.build_ReleaseDateHeader.Name = "build_ReleaseDateHeader";
		this.build_ReleaseDateHeader.Size = new System.Drawing.Size(115, 19);
		this.build_ReleaseDateHeader.TabIndex = 25;
		this.build_ReleaseDateHeader.Text = "Release Date:";
		this.build_ReleaseDateHeader.Visible = false;
		this.build_ReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.build_ReleaseDate.AutoSize = true;
		this.build_ReleaseDate.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.build_ReleaseDate.ForeColor = System.Drawing.Color.White;
		this.build_ReleaseDate.Location = new System.Drawing.Point(3, 38);
		this.build_ReleaseDate.Name = "build_ReleaseDate";
		this.build_ReleaseDate.Size = new System.Drawing.Size(56, 17);
		this.build_ReleaseDate.TabIndex = 26;
		this.build_ReleaseDate.Text = "--/--/----";
		this.build_ReleaseDate.Visible = false;
		this.build_EngineVersionHeader.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.build_EngineVersionHeader.AutoSize = true;
		this.build_EngineVersionHeader.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.build_EngineVersionHeader.ForeColor = System.Drawing.Color.White;
		this.build_EngineVersionHeader.Location = new System.Drawing.Point(3, 74);
		this.build_EngineVersionHeader.Name = "build_EngineVersionHeader";
		this.build_EngineVersionHeader.Size = new System.Drawing.Size(131, 19);
		this.build_EngineVersionHeader.TabIndex = 27;
		this.build_EngineVersionHeader.Text = "Engine Version:";
		this.build_EngineVersionHeader.Visible = false;
		this.build_DownloadSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.build_DownloadSize.AutoSize = true;
		this.build_DownloadSize.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.build_DownloadSize.ForeColor = System.Drawing.Color.White;
		this.build_DownloadSize.Location = new System.Drawing.Point(3, 164);
		this.build_DownloadSize.Name = "build_DownloadSize";
		this.build_DownloadSize.Size = new System.Drawing.Size(57, 17);
		this.build_DownloadSize.TabIndex = 32;
		this.build_DownloadSize.Text = "--.-- GB";
		this.build_DownloadSize.Visible = false;
		this.build_EngineVersion.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.build_EngineVersion.AutoSize = true;
		this.build_EngineVersion.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.build_EngineVersion.ForeColor = System.Drawing.Color.White;
		this.build_EngineVersion.Location = new System.Drawing.Point(3, 100);
		this.build_EngineVersion.Name = "build_EngineVersion";
		this.build_EngineVersion.Size = new System.Drawing.Size(47, 17);
		this.build_EngineVersion.TabIndex = 28;
		this.build_EngineVersion.Text = "UE-.--";
		this.build_EngineVersion.Visible = false;
		this.build_DownloadSizeHeader.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.build_DownloadSizeHeader.AutoSize = true;
		this.build_DownloadSizeHeader.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.build_DownloadSizeHeader.ForeColor = System.Drawing.Color.White;
		this.build_DownloadSizeHeader.Location = new System.Drawing.Point(3, 137);
		this.build_DownloadSizeHeader.Name = "build_DownloadSizeHeader";
		this.build_DownloadSizeHeader.Size = new System.Drawing.Size(137, 19);
		this.build_DownloadSizeHeader.TabIndex = 31;
		this.build_DownloadSizeHeader.Text = "Required Space:";
		this.build_DownloadSizeHeader.Visible = false;
		this.build_TitlePanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.build_TitlePanel.Controls.Add(this.build_TitleLabel);
		this.build_TitlePanel.Location = new System.Drawing.Point(200, 9);
		this.build_TitlePanel.Name = "build_TitlePanel";
		this.build_TitlePanel.Size = new System.Drawing.Size(395, 36);
		this.build_TitlePanel.TabIndex = 30;
		this.build_TitlePanel.Visible = false;
		this.build_TitleLabel.AutoSize = true;
		this.build_TitleLabel.Font = new System.Drawing.Font("Arial", 12.905661f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.build_TitleLabel.ForeColor = System.Drawing.Color.White;
		this.build_TitleLabel.Location = new System.Drawing.Point(96, 9);
		this.build_TitleLabel.Name = "build_TitleLabel";
		this.build_TitleLabel.Size = new System.Drawing.Size(200, 22);
		this.build_TitleLabel.TabIndex = 29;
		this.build_TitleLabel.Text = "Chapter X, Season X";
		this.build_TitleLabel.Visible = false;
		this.buildSplash_PictureBox.Location = new System.Drawing.Point(8, 9);
		this.buildSplash_PictureBox.Name = "buildSplash_PictureBox";
		this.buildSplash_PictureBox.Size = new System.Drawing.Size(186, 238);
		this.buildSplash_PictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.buildSplash_PictureBox.TabIndex = 0;
		this.buildSplash_PictureBox.TabStop = false;
		this.downloadExtractStats_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.downloadExtractStats_Panel.Controls.Add(this.downloadExtractStatus_Label);
		this.downloadExtractStats_Panel.Controls.Add(this.statsLayout_Panel);
		this.downloadExtractStats_Panel.Controls.Add(this.downloadextractProgress_Panel);
		this.downloadExtractStats_Panel.Location = new System.Drawing.Point(12, 178);
		this.downloadExtractStats_Panel.Name = "downloadExtractStats_Panel";
		this.downloadExtractStats_Panel.Size = new System.Drawing.Size(604, 256);
		this.downloadExtractStats_Panel.TabIndex = 117;
		this.downloadExtractStats_Panel.Visible = false;
		this.downloadExtractStatus_Label.AutoSize = true;
		this.downloadExtractStatus_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.downloadExtractStatus_Label.ForeColor = System.Drawing.Color.White;
		this.downloadExtractStatus_Label.Location = new System.Drawing.Point(186, 96);
		this.downloadExtractStatus_Label.Name = "downloadExtractStatus_Label";
		this.downloadExtractStatus_Label.Size = new System.Drawing.Size(214, 24);
		this.downloadExtractStatus_Label.TabIndex = 19;
		this.downloadExtractStatus_Label.Text = "Download Cancelled";
		this.downloadExtractStatus_Label.Visible = false;
		this.statsLayout_Panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.statsLayout_Panel.ColumnCount = 2;
		this.statsLayout_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.statsLayout_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.statsLayout_Panel.Controls.Add(this.progress_Label, 0, 0);
		this.statsLayout_Panel.Controls.Add(this.diskWriteSpeed_Label, 1, 2);
		this.statsLayout_Panel.Controls.Add(this.timeRemaining_Label, 0, 2);
		this.statsLayout_Panel.Controls.Add(this.timeElapsed_Label, 0, 1);
		this.statsLayout_Panel.Controls.Add(this.downloadSpeed_Label, 1, 0);
		this.statsLayout_Panel.Controls.Add(this.diskReadSpeed_Label, 1, 1);
		this.statsLayout_Panel.Location = new System.Drawing.Point(9, 103);
		this.statsLayout_Panel.Name = "statsLayout_Panel";
		this.statsLayout_Panel.RowCount = 3;
		this.statsLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.333332f));
		this.statsLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.333336f));
		this.statsLayout_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.333332f));
		this.statsLayout_Panel.Size = new System.Drawing.Size(587, 145);
		this.statsLayout_Panel.TabIndex = 121;
		this.progress_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.progress_Label.AutoEllipsis = true;
		this.progress_Label.AutoSize = true;
		this.progress_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.progress_Label.ForeColor = System.Drawing.Color.White;
		this.progress_Label.Location = new System.Drawing.Point(3, 15);
		this.progress_Label.Name = "progress_Label";
		this.progress_Label.Size = new System.Drawing.Size(76, 18);
		this.progress_Label.TabIndex = 17;
		this.progress_Label.Text = "Progress:";
		this.progress_Label.Visible = false;
		this.diskWriteSpeed_Label.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.diskWriteSpeed_Label.AutoEllipsis = true;
		this.diskWriteSpeed_Label.AutoSize = true;
		this.diskWriteSpeed_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.diskWriteSpeed_Label.ForeColor = System.Drawing.Color.White;
		this.diskWriteSpeed_Label.Location = new System.Drawing.Point(369, 111);
		this.diskWriteSpeed_Label.Name = "diskWriteSpeed_Label";
		this.diskWriteSpeed_Label.Size = new System.Drawing.Size(215, 18);
		this.diskWriteSpeed_Label.TabIndex = 119;
		this.diskWriteSpeed_Label.Text = "Disk Write Speed: 0.00 MiB/s";
		this.diskWriteSpeed_Label.Visible = false;
		this.timeRemaining_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.timeRemaining_Label.AutoEllipsis = true;
		this.timeRemaining_Label.AutoSize = true;
		this.timeRemaining_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.timeRemaining_Label.ForeColor = System.Drawing.Color.White;
		this.timeRemaining_Label.Location = new System.Drawing.Point(3, 111);
		this.timeRemaining_Label.Name = "timeRemaining_Label";
		this.timeRemaining_Label.Size = new System.Drawing.Size(129, 18);
		this.timeRemaining_Label.TabIndex = 18;
		this.timeRemaining_Label.Text = "Time Remaining: ";
		this.timeRemaining_Label.Visible = false;
		this.timeElapsed_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.timeElapsed_Label.AutoEllipsis = true;
		this.timeElapsed_Label.AutoSize = true;
		this.timeElapsed_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.timeElapsed_Label.ForeColor = System.Drawing.Color.White;
		this.timeElapsed_Label.Location = new System.Drawing.Point(3, 63);
		this.timeElapsed_Label.Name = "timeElapsed_Label";
		this.timeElapsed_Label.Size = new System.Drawing.Size(96, 18);
		this.timeElapsed_Label.TabIndex = 120;
		this.timeElapsed_Label.Text = "Running For:";
		this.timeElapsed_Label.Visible = false;
		this.downloadSpeed_Label.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.downloadSpeed_Label.AutoEllipsis = true;
		this.downloadSpeed_Label.AutoSize = true;
		this.downloadSpeed_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.downloadSpeed_Label.ForeColor = System.Drawing.Color.White;
		this.downloadSpeed_Label.Location = new System.Drawing.Point(372, 15);
		this.downloadSpeed_Label.Name = "downloadSpeed_Label";
		this.downloadSpeed_Label.Size = new System.Drawing.Size(212, 18);
		this.downloadSpeed_Label.TabIndex = 20;
		this.downloadSpeed_Label.Text = "Download Speed: 0.00 MiB/s";
		this.downloadSpeed_Label.Visible = false;
		this.diskReadSpeed_Label.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.diskReadSpeed_Label.AutoEllipsis = true;
		this.diskReadSpeed_Label.AutoSize = true;
		this.diskReadSpeed_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.diskReadSpeed_Label.ForeColor = System.Drawing.Color.White;
		this.diskReadSpeed_Label.Location = new System.Drawing.Point(368, 63);
		this.diskReadSpeed_Label.Name = "diskReadSpeed_Label";
		this.diskReadSpeed_Label.Size = new System.Drawing.Size(216, 18);
		this.diskReadSpeed_Label.TabIndex = 23;
		this.diskReadSpeed_Label.Text = "Disk Read Speed: 0.00 MiB/s";
		this.diskReadSpeed_Label.Visible = false;
		this.downloadextractProgress_Panel.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.downloadextractProgress_Panel.Controls.Add(this.tableLayoutPanel4);
		this.downloadextractProgress_Panel.Location = new System.Drawing.Point(9, 11);
		this.downloadextractProgress_Panel.Name = "downloadextractProgress_Panel";
		this.downloadextractProgress_Panel.Size = new System.Drawing.Size(587, 87);
		this.downloadextractProgress_Panel.TabIndex = 118;
		this.downloadextractProgress_Panel.Visible = false;
		this.tableLayoutPanel4.AutoSize = true;
		this.tableLayoutPanel4.ColumnCount = 1;
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel3, 0, 0);
		this.tableLayoutPanel4.Controls.Add(this.progress_Bar, 0, 1);
		this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 8);
		this.tableLayoutPanel4.Name = "tableLayoutPanel4";
		this.tableLayoutPanel4.RowCount = 2;
		this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel4.Size = new System.Drawing.Size(586, 74);
		this.tableLayoutPanel4.TabIndex = 121;
		this.tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.tableLayoutPanel3.ColumnCount = 2;
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.Controls.Add(this.downloadSizeStatus_Label, 1, 0);
		this.tableLayoutPanel3.Controls.Add(this.downloadExtractHeader_Label, 0, 0);
		this.tableLayoutPanel3.Location = new System.Drawing.Point(12, 3);
		this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		this.tableLayoutPanel3.Name = "tableLayoutPanel3";
		this.tableLayoutPanel3.RowCount = 1;
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel3.Size = new System.Drawing.Size(562, 31);
		this.tableLayoutPanel3.TabIndex = 120;
		this.downloadSizeStatus_Label.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.downloadSizeStatus_Label.AutoSize = true;
		this.downloadSizeStatus_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.downloadSizeStatus_Label.ForeColor = System.Drawing.Color.White;
		this.downloadSizeStatus_Label.Location = new System.Drawing.Point(492, 9);
		this.downloadSizeStatus_Label.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.downloadSizeStatus_Label.Name = "downloadSizeStatus_Label";
		this.downloadSizeStatus_Label.Size = new System.Drawing.Size(70, 17);
		this.downloadSizeStatus_Label.TabIndex = 27;
		this.downloadSizeStatus_Label.Text = "--.---/--.---";
		this.downloadSizeStatus_Label.Visible = false;
		this.downloadExtractHeader_Label.AutoSize = true;
		this.downloadExtractHeader_Label.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.downloadExtractHeader_Label.ForeColor = System.Drawing.Color.White;
		this.downloadExtractHeader_Label.Location = new System.Drawing.Point(0, 5);
		this.downloadExtractHeader_Label.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.downloadExtractHeader_Label.Name = "downloadExtractHeader_Label";
		this.downloadExtractHeader_Label.Size = new System.Drawing.Size(139, 21);
		this.downloadExtractHeader_Label.TabIndex = 26;
		this.downloadExtractHeader_Label.Text = "Downloading...";
		this.downloadExtractHeader_Label.Visible = false;
		this.downloadBuildButton.CustomizableEdges = customizableEdges9;
		this.downloadBuildButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.downloadBuildButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.downloadBuildButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.downloadBuildButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.downloadBuildButton.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.downloadBuildButton.Font = new System.Drawing.Font("Burbank Big Cd Bk", 27.849056f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.downloadBuildButton.ForeColor = System.Drawing.Color.Black;
		this.downloadBuildButton.Location = new System.Drawing.Point(12, 454);
		this.downloadBuildButton.Name = "downloadBuildButton";
		this.downloadBuildButton.ShadowDecoration.CustomizableEdges = customizableEdges10;
		this.downloadBuildButton.Size = new System.Drawing.Size(604, 141);
		this.downloadBuildButton.TabIndex = 118;
		this.downloadBuildButton.Text = "DOWNLOAD";
		this.downloadBuildButton.Click += new System.EventHandler(this.downloadBuildButton_Click);
		this.tableLayoutPanel1.AutoSize = true;
		this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel1.ColumnCount = 1;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 3);
		this.tableLayoutPanel1.Controls.Add(this.versionLabel, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.buildList, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.destinationLabel, 0, 2);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 11);
		this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 4;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.Size = new System.Drawing.Size(604, 155);
		this.tableLayoutPanel1.TabIndex = 119;
		this.tableLayoutPanel2.AutoSize = true;
		this.tableLayoutPanel2.ColumnCount = 2;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Controls.Add(this.downloadLocation, 0, 0);
		this.tableLayoutPanel2.Controls.Add(this.browseButton, 1, 0);
		this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 104);
		this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 1;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel2.Size = new System.Drawing.Size(603, 51);
		this.tableLayoutPanel2.TabIndex = 120;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(630, 614);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Controls.Add(this.downloadBuildButton);
		base.Controls.Add(this.buildStats_Panel);
		base.Controls.Add(this.downloadExtractStats_Panel);
		this.DoubleBuffered = true;
		this.Font = new System.Drawing.Font("Segoe UI", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "DownloadBuildsForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Download Fortnite";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DownloadBuildsClosing);
		base.Load += new System.EventHandler(this.DownloadBuilds_Load);
		this.buildStats_Panel.ResumeLayout(false);
		this.buildStats_Panel.PerformLayout();
		this.buildValuesLayout_Panel.ResumeLayout(false);
		this.buildValuesLayout_Panel.PerformLayout();
		this.build_NotesBox.ResumeLayout(false);
		this.buildDataLayout_Panel.ResumeLayout(false);
		this.buildDataLayout_Panel.PerformLayout();
		this.build_TitlePanel.ResumeLayout(false);
		this.build_TitlePanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.buildSplash_PictureBox).EndInit();
		this.downloadExtractStats_Panel.ResumeLayout(false);
		this.downloadExtractStats_Panel.PerformLayout();
		this.statsLayout_Panel.ResumeLayout(false);
		this.statsLayout_Panel.PerformLayout();
		this.downloadextractProgress_Panel.ResumeLayout(false);
		this.downloadextractProgress_Panel.PerformLayout();
		this.tableLayoutPanel4.ResumeLayout(false);
		this.tableLayoutPanel3.ResumeLayout(false);
		this.tableLayoutPanel3.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
