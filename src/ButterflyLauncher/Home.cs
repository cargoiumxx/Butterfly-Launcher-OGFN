using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AutoUpdaterDotNET;
using ButterflyLauncher.Properties;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace ButterflyLauncher;

public class Home : Form
{
	private static class Gdi32
	{
		[DllImport("gdi32.dll")]
		public static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
	}

	private static string butterflyVersion = "3.0.2.7";

	private ManageProcesses manage_processes;

	private ManageDependencies manage_dependencies;

	private FindBuilds find_builds;

	private PrivateFontCollection customFonts;

	private static bool userCheckedForUpdate = false;

	private static string butterflyLauncherXML = "https://raw.githubusercontent.com/RealProHenis/ButterflyLauncher/main/ButterflyLauncher_UpdateXML.xml";

	public static Version installedVersion;

	public static Version latestVersion;

	private static string versionStr;

	private ClientWebSocket butterflyUsersWebsocket = new ClientWebSocket();

	private CancellationTokenSource butterflyUsersCTS = new CancellationTokenSource();

	private ClientWebSocket prohenisServerWebsocket = new ClientWebSocket();

	private static Uri prohenisServerURI = new Uri("ws://66.94.99.109:6969");

	private static bool checkProHenisServer = false;

	private static readonly SemaphoreSlim getProHenisSemaphore = new SemaphoreSlim(1, 1);

	public static bool proHenisCheckForUpdate = false;

	public static string fortFolder;

	private ToolTip toolTip = new ToolTip();

	private IContainer components = null;

	private PictureBox butterflyLauncherLogo;

	private Label chooseADestination_Label;

	private Label butterflyLauncherTitle_Label;

	private Label welcomeToThe_Label;

	private Label usernameHeader_Label;

	private Label madeByProHenis_Label;

	private Label versionLabel;

	private Guna2Button browseButton;

	private Guna2Button downloadBuildsButton;

	private Guna2Button removeDestinationListItemButton;

	private Guna2Button clearDestinationListButton;

	private Guna2Button settingsButton;

	public Panel homeStatusPanel;

	public Label homeStatusLabel;

	private Label passwordHeader_Label;

	public Guna2ComboBox destinationList;

	public Guna2TextBox clientUsername_Textbox;

	public Guna2TextBox clientPassword_Textbox;

	private Guna2Button showClientPassword_Button;

	private Guna2Button matchmakingButton;

	public Guna2ComboBox gamemode_ComboBox;

	private Label chooseAMode_Label;

	private Guna2Button openFolder_Button;

	private LinkLabel gamemode_Link;

	private TableLayoutPanel chooseAMode_TableLayoutPanel;

	private TableLayoutPanel tableLayoutPanel2;

	private Guna2Button buildInfo_Button;

	private TableLayoutPanel tableLayoutPanel3;

	public Guna2Button playButton;

	private TableLayoutPanel chooseAVersion_TableLayoutPanel;

	private LinkLabel prohenisServerStatus_Link;

	private Label prohenisPlayingBuild_Label;

	private Guna2CheckBox rememberProHenis_Checkbox;

	private Button button1;

	private Guna2Button faqButton;

	[DllImport("User32.dll")]
	public static extern uint GetDpiForSystem();

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	public Home()
	{
		InitializeComponent();
		manage_processes = new ManageProcesses();
		manage_dependencies = new ManageDependencies();
		find_builds = new FindBuilds();
		customFonts = new PrivateFontCollection();
	}

	private void Home_Load(object sender, EventArgs e)
	{
		Task task = Task.Run(() => manage_dependencies.CheckFiles());
		Task task2 = Task.Run(() => manage_dependencies.CheckLawin());
		Task task3 = Task.Run(() => manage_dependencies.CheckRegistry());
		byte[] fortnite_Font = Resources.Fortnite_Font;
		IntPtr intPtr = Marshal.AllocCoTaskMem(fortnite_Font.Length);
		Marshal.Copy(fortnite_Font, 0, intPtr, fortnite_Font.Length);
		uint pcFonts = 0u;
		Gdi32.AddFontMemResourceEx(intPtr, (uint)fortnite_Font.Length, IntPtr.Zero, ref pcFonts);
		customFonts.AddMemoryFont(intPtr, fortnite_Font.Length);
		Font font = new Font(customFonts.Families[0], 36f);
		playButton.Font = font;
		string name = "SOFTWARE\\ButterflyLauncher";
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name))
		{
			if (registryKey != null)
			{
				string text = registryKey.GetValue("ButterflyLauncher_Username") as string;
				if (!string.IsNullOrEmpty(text))
				{
					clientUsername_Textbox.Text = text;
				}
				if (registryKey.GetValue("ButterflyLauncher_InstalledVersions") is string[] array)
				{
					List<string> list = new List<string>();
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						string item = text2.Split(new string[1] { " | " }, StringSplitOptions.None)[0];
						list.Add(item);
					}
					ComboBox.ObjectCollection items = destinationList.Items;
					object[] items2 = list.ToArray();
					items.AddRange(items2);
				}
			}
		}
		destinationList.ForeColor = Color.FromArgb(193, 200, 207);
		destinationList.Items.Insert(0, "Select a version:");
		destinationList.SelectedIndex = 0;
		AdjustObjectHeights();
		AutoUpdater.CheckForUpdateEvent += AutoUpdaterOnCheckForUpdateEvent;
		CheckForUpdate();
		SendButterflyHeartbeat();
	}

	public void CheckForUpdate()
	{
		installedVersion = new Version(butterflyVersion);
		AutoUpdater.RunUpdateAsAdmin = false;
		AutoUpdater.Mandatory = false;
		AutoUpdater.InstalledVersion = installedVersion;
		AutoUpdater.Start(butterflyLauncherXML);
		versionLabel.Text = installedVersion.ToString();
		try
		{
			using HttpClient httpClient = new HttpClient();
			HttpResponseMessage result = httpClient.GetAsync(butterflyLauncherXML).Result;
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().Result;
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(result2);
				versionStr = xmlDocument.GetElementsByTagName("version").Item(0)?.InnerText ?? "";
				latestVersion = new Version(versionStr);
				if (latestVersion > installedVersion)
				{
					versionLabel.Text = $"{installedVersion}❗";
				}
				else if (latestVersion == installedVersion)
				{
					versionLabel.Text = $"{installedVersion} ✔";
				}
				else if (latestVersion < installedVersion)
				{
					versionLabel.Text = $"{installedVersion}";
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void AdjustObjectHeights()
	{
		uint dpiForSystem = GetDpiForSystem();
		float num = (float)dpiForSystem / 96f;
		int num2 = (int)(30f * num);
		matchmakingButton.Height = num2 + 4;
		settingsButton.Height = num2 + 4;
		gamemode_ComboBox.ItemHeight = num2 - 2;
		destinationList.ItemHeight = num2 - 2;
		browseButton.Height = num2 + 4;
		openFolder_Button.Height = num2 + 4;
		downloadBuildsButton.Height = num2 + 4;
		buildInfo_Button.Height = num2 + 4;
		removeDestinationListItemButton.Height = num2 + 4;
		clearDestinationListButton.Height = num2 + 4;
	}

	private async void SendButterflyHeartbeat()
	{
		string machineId = "";
		try
		{
			ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct");
			ManagementObjectCollection collection = searcher.Get();
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = collection.GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject obj = (ManagementObject)managementObjectEnumerator.Current;
					machineId = obj["UUID"].ToString();
				}
			}
			while (true)
			{
				try
				{
					if (butterflyUsersWebsocket.State != WebSocketState.Open)
					{
						try
						{
							await butterflyUsersWebsocket.ConnectAsync(new Uri("ws://66.94.99.109:6969"), butterflyUsersCTS.Token);
							string jsonMessage = "{\"CLIENT_HEARTBEAT\":{\"clientId\":\"" + machineId + "\"}}";
							byte[] bytes = Encoding.UTF8.GetBytes(jsonMessage);
							ArraySegment<byte> arraySegment = new ArraySegment<byte>(bytes);
							await butterflyUsersWebsocket.SendAsync(arraySegment, WebSocketMessageType.Text, endOfMessage: true, butterflyUsersCTS.Token);
						}
						catch (Exception)
						{
						}
					}
					else
					{
						string jsonMessage2 = "{\"CLIENT_HEARTBEAT\":{\"clientId\":\"" + machineId + "\"}}";
						byte[] bytes2 = Encoding.UTF8.GetBytes(jsonMessage2);
						ArraySegment<byte> arraySegment2 = new ArraySegment<byte>(bytes2);
						await butterflyUsersWebsocket.SendAsync(arraySegment2, WebSocketMessageType.Text, endOfMessage: true, butterflyUsersCTS.Token);
					}
				}
				catch
				{
					butterflyUsersWebsocket.Dispose();
					butterflyUsersWebsocket = new ClientWebSocket();
				}
				await Task.Delay(5000);
			}
		}
		catch (COMException)
		{
		}
	}

	private void versionLabel_MouseHover(object sender, EventArgs e)
	{
		versionLabel.Cursor = Cursors.Hand;
		if (versionLabel.Text.Contains("✔"))
		{
			toolTip.SetToolTip(versionLabel, "Up-to-date!");
		}
	}

	private void versionLabel_Click(object sender, EventArgs e)
	{
		userCheckedForUpdate = true;
		CheckForUpdate();
	}

	private void faqButton_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(faqButton, "Open FAQ");
	}

	private void faqButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		bool flag = false;
		FAQForm fAQForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(FAQForm))
			{
				flag = true;
				fAQForm = (FAQForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			fAQForm = new FAQForm();
			fAQForm.StartPosition = FormStartPosition.Manual;
			int num = Location.X + (Width - fAQForm.Width) / 2;
			int num2 = Location.Y + (Height - fAQForm.Height) / 2;
			Screen screen = Screen.FromControl(this);
			if (num + fAQForm.Width > screen.WorkingArea.Right)
			{
				num = screen.WorkingArea.Right - fAQForm.Width;
			}
			if (num2 + fAQForm.Height > screen.WorkingArea.Bottom)
			{
				num2 = screen.WorkingArea.Bottom - fAQForm.Height;
			}
			if (num < screen.WorkingArea.Left)
			{
				num = screen.WorkingArea.Left;
			}
			if (num2 < screen.WorkingArea.Top)
			{
				num2 = screen.WorkingArea.Top;
			}
			fAQForm.Location = new Point(num, num2);
			fAQForm.Show();
		}
		else
		{
			fAQForm.BringToFront();
		}
	}

	private void matchmakingButton_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(matchmakingButton, "Open Multiplayer");
	}

	private void matchmakingButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		bool flag = false;
		MatchmakingForm matchmakingForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(MatchmakingForm))
			{
				flag = true;
				matchmakingForm = (MatchmakingForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			matchmakingForm = new MatchmakingForm();
			matchmakingForm.StartPosition = FormStartPosition.Manual;
			int num = Location.X + (Width - matchmakingForm.Width) / 2;
			int num2 = Location.Y + (Height - matchmakingForm.Height) / 2;
			Screen screen = Screen.FromControl(this);
			if (num + matchmakingForm.Width > screen.WorkingArea.Right)
			{
				num = screen.WorkingArea.Right - matchmakingForm.Width;
			}
			if (num2 + matchmakingForm.Height > screen.WorkingArea.Bottom)
			{
				num2 = screen.WorkingArea.Bottom - matchmakingForm.Height;
			}
			if (num < screen.WorkingArea.Left)
			{
				num = screen.WorkingArea.Left;
			}
			if (num2 < screen.WorkingArea.Top)
			{
				num2 = screen.WorkingArea.Top;
			}
			matchmakingForm.Location = new Point(num, num2);
			matchmakingForm.Show();
		}
		else
		{
			matchmakingForm.BringToFront();
		}
	}

	private void settingsButton_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(settingsButton, "Open Settings");
	}

	private void settingsButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		bool flag = false;
		SettingsForm settingsForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(SettingsForm))
			{
				flag = true;
				settingsForm = (SettingsForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			settingsForm = new SettingsForm();
			settingsForm.StartPosition = FormStartPosition.Manual;
			int num = Location.X + (Width - settingsForm.Width) / 2;
			int num2 = Location.Y + (Height - settingsForm.Height) / 2;
			Screen screen = Screen.FromControl(this);
			if (num + settingsForm.Width > screen.WorkingArea.Right)
			{
				num = screen.WorkingArea.Right - settingsForm.Width;
			}
			if (num2 + settingsForm.Height > screen.WorkingArea.Bottom)
			{
				num2 = screen.WorkingArea.Bottom - settingsForm.Height;
			}
			if (num < screen.WorkingArea.Left)
			{
				num = screen.WorkingArea.Left;
			}
			if (num2 < screen.WorkingArea.Top)
			{
				num2 = screen.WorkingArea.Top;
			}
			settingsForm.Location = new Point(num, num2);
			settingsForm.Show();
		}
		else
		{
			settingsForm.BringToFront();
		}
	}

	private void destinationList_MouseHover(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		toolTip.SetToolTip(comboBox, comboBox.Text);
	}

	private void destinationList_SelectedIndexChanged(object sender, EventArgs e)
	{
		fortFolder = destinationList.SelectedItem.ToString();
		if (destinationList.Text == "Click here to download Fortnite builds!")
		{
			bool flag = false;
			DownloadBuildsForm downloadBuildsForm = null;
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.GetType() == typeof(DownloadBuildsForm))
				{
					flag = true;
					downloadBuildsForm = (DownloadBuildsForm)openForm;
					break;
				}
			}
			if (!flag)
			{
				downloadBuildsForm = new DownloadBuildsForm();
				downloadBuildsForm.StartPosition = FormStartPosition.Manual;
				downloadBuildsForm.Location = new Point(Location.X + (Width - downloadBuildsForm.Width) / 2, Location.Y + (Height - downloadBuildsForm.Height) / 2);
				downloadBuildsForm.Show();
			}
			else
			{
				downloadBuildsForm.BringToFront();
			}
			destinationList.Items.Clear();
			destinationList.ForeColor = Color.FromArgb(193, 200, 207);
			destinationList.Items.Insert(0, "Select a version:");
			destinationList.SelectedIndex = 0;
		}
		else if (destinationList.Text != "Select a version:")
		{
			destinationList.ForeColor = Color.White;
		}
		else if (destinationList.Text == "Select a version:")
		{
			destinationList.ForeColor = Color.FromArgb(193, 200, 207);
		}
	}

	private void destinationList_DropDown(object sender, EventArgs e)
	{
		foreach (string item in destinationList.Items.Cast<string>().ToList())
		{
			if (item == "Select a version:" || item == "Click here to download Fortnite builds!")
			{
				destinationList.Items.Remove(item);
			}
		}
		if (destinationList.Items.Count < 1)
		{
			destinationList.Items.Insert(0, "Click here to download Fortnite builds!");
			destinationList.ForeColor = Color.LightBlue;
		}
		else
		{
			destinationList.ForeColor = Color.White;
			try
			{
				List<string> source = destinationList.Items.Cast<string>().ToList();
				source = source.Distinct().ToList();
				source.Sort((string x, string y) =>
				{
					string text2 = x.Split('\\').Last();
					string text3 = y.Split('\\').Last();
					string[] array = text2.Split('.');
					string[] array2 = text3.Split('.');
					bool flag = char.IsLetter(text2[0]);
					bool flag2 = char.IsLetter(text3[0]);
					bool flag3 = char.IsNumber(text2[0]);
					bool flag4 = char.IsNumber(text3[0]);
					if (!flag && !flag3 && (flag2 | flag4))
					{
						return -1;
					}
					if (!flag2 && !flag4 && (flag | flag3))
					{
						return 1;
					}
					if (flag && !flag2)
					{
						return -1;
					}
					if (!flag & flag2)
					{
						return 1;
					}
					if (flag & flag2)
					{
						string[] array3 = text2.Split(' ');
						string[] array4 = text3.Split(' ');
						if (array3.Length > 1 && array4.Length > 1)
						{
							int num4 = array3[0].CompareTo(array4[0]);
							if (num4 != 0)
							{
								return num4;
							}
							if (double.TryParse(array3[1], out var result) && double.TryParse(array4[1], out var result2))
							{
								return result.CompareTo(result2);
							}
						}
						else
						{
							int num4 = text2.CompareTo(text3);
							if (num4 != 0)
							{
								return num4;
							}
						}
					}
					int num5 = Math.Min(array.Length, array2.Length);
					for (int i = 0; i < num5; i++)
					{
						if (int.TryParse(array[i], out var result3) && int.TryParse(array2[i], out var result4))
						{
							int num6 = result3.CompareTo(result4);
							if (num6 != 0)
							{
								return num6;
							}
						}
						else
						{
							int num7 = array[i].CompareTo(array2[i]);
							if (num7 != 0)
							{
								return num7;
							}
						}
					}
					return array.Length.CompareTo(array2.Length);
				});
				destinationList.Items.Clear();
				ComboBox.ObjectCollection items = destinationList.Items;
				object[] items2 = source.ToArray();
				items.AddRange(items2);
			}
			catch (Exception)
			{
				DialogResult dialogResult = MessageBox.Show("ERROR: A problem occured trying to sort your Fortnite builds\n\nWould you like to reset the drop-down list to fix the problem?", "ERROR", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					destinationList.Items.Clear();
					destinationList.ForeColor = Color.FromArgb(193, 200, 207);
					destinationList.Items.Insert(0, "Select a version:");
					destinationList.SelectedIndex = 0;
					MessageBox.Show("Successfully cleared your build list!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}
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

	private void destinationList_DropDownClosed(object sender, EventArgs e)
	{
		foreach (string item in destinationList.Items.Cast<string>().ToList())
		{
			if (item == "Select a version:")
			{
				destinationList.Items.Remove(item);
			}
		}
		if (destinationList.SelectedItem == null)
		{
			destinationList.ForeColor = Color.FromArgb(193, 200, 207);
			destinationList.Items.Insert(0, "Select a version:");
			destinationList.SelectedIndex = 0;
		}
	}

	private void showClientPassword_Button_MouseHover(object sender, EventArgs e)
	{
		if (clientPassword_Textbox.PasswordChar == '*')
		{
			toolTip.SetToolTip(showClientPassword_Button, "Show Password");
		}
		else if (clientPassword_Textbox.PasswordChar == '\0')
		{
			toolTip.SetToolTip(showClientPassword_Button, "Hide Password");
		}
	}

	private void showClientPassword_Button_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (gamemode_ComboBox.SelectedItem.ToString() != "Singleplayer")
		{
			if (clientPassword_Textbox.PasswordChar == '*')
			{
				showClientPassword_Button.BackgroundImage = Resources.ButterflyLauncher_HideIcon;
				clientPassword_Textbox.PasswordChar = '\0';
			}
			else if (clientPassword_Textbox.PasswordChar == '\0')
			{
				showClientPassword_Button.BackgroundImage = Resources.ButterflyLauncher_ShowIcon;
				clientPassword_Textbox.PasswordChar = '*';
			}
		}
	}

	private async void gamemode_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		Font boldFont = new Font(passwordHeader_Label.Font, FontStyle.Bold);
		Font strikeFont = new Font(passwordHeader_Label.Font, FontStyle.Bold | FontStyle.Strikeout);
		if (gamemode_ComboBox.SelectedItem.ToString() == "Singleplayer")
		{
			string regPath = "SOFTWARE\\ButterflyLauncher";
			RegistryKey regKey = Registry.CurrentUser.OpenSubKey(regPath);
			if (regKey != null)
			{
				string username = regKey.GetValue("ButterflyLauncher_Username") as string;
				if (!string.IsNullOrEmpty(username))
				{
					clientUsername_Textbox.Text = username;
				}
			}
			usernameHeader_Label.Text = "Enter your in-game name:";
			clientUsername_Textbox.PlaceholderText = "What would you like to be called?";
			passwordHeader_Label.Text = "Enter your password:";
			passwordHeader_Label.ForeColor = Color.FromArgb(193, 200, 207);
			passwordHeader_Label.Font = strikeFont;
			clientPassword_Textbox.Enabled = false;
			clientPassword_Textbox.Text = null;
			clientPassword_Textbox.PlaceholderText = "not needed for singleplayer";
			showClientPassword_Button.Enabled = false;
			gamemode_Link.Text = "Manage singleplayer settings";
			gamemode_Link.Visible = true;
			rememberProHenis_Checkbox.Visible = false;
			prohenisServerStatus_Link.Visible = false;
			prohenisPlayingBuild_Label.Visible = false;
			checkProHenisServer = false;
		}
		else if (gamemode_ComboBox.SelectedItem.ToString() == "Multiplayer")
		{
			string regPath2 = "SOFTWARE\\ButterflyLauncher";
			RegistryKey regKey2 = Registry.CurrentUser.OpenSubKey(regPath2);
			if (regKey2 != null)
			{
				string username2 = regKey2.GetValue("ButterflyLauncher_Username") as string;
				if (!string.IsNullOrEmpty(username2))
				{
					clientUsername_Textbox.Text = username2;
				}
			}
			usernameHeader_Label.Text = "Enter your in-game name: (or email if required)";
			clientUsername_Textbox.PlaceholderText = "Username/Email:";
			passwordHeader_Label.Text = "Enter your password:";
			passwordHeader_Label.ForeColor = Color.FromArgb(255, 255, 255);
			passwordHeader_Label.Font = boldFont;
			clientPassword_Textbox.Enabled = true;
			clientPassword_Textbox.Text = null;
			clientPassword_Textbox.PlaceholderText = "leave blank, unless backend requires login";
			showClientPassword_Button.Enabled = true;
			gamemode_Link.Text = "Browse Public Multiplayer Servers";
			gamemode_Link.Visible = true;
			rememberProHenis_Checkbox.Visible = false;
			prohenisServerStatus_Link.Visible = false;
			prohenisPlayingBuild_Label.Visible = false;
			checkProHenisServer = false;
		}
		else
		{
			if (!(gamemode_ComboBox.SelectedItem.ToString() == "ProHenis Servers"))
			{
				return;
			}
			string regPath3 = "SOFTWARE\\ButterflyLauncher";
			RegistryKey regKey3 = Registry.CurrentUser.OpenSubKey(regPath3);
			if (regKey3 != null)
			{
				string prohenisServerUsername = regKey3.GetValue("ButterflyLauncher_ProHenisServerUsername") as string;
				if (!string.IsNullOrEmpty(prohenisServerUsername))
				{
					clientUsername_Textbox.Text = prohenisServerUsername;
					rememberProHenis_Checkbox.Checked = true;
				}
				string prohenisServerPassword = regKey3.GetValue("ButterflyLauncher_ProHenisServerPassword") as string;
				if (!string.IsNullOrEmpty(prohenisServerPassword))
				{
					clientPassword_Textbox.Text = prohenisServerPassword;
					rememberProHenis_Checkbox.Checked = true;
				}
			}
			usernameHeader_Label.Text = "Enter your Butterfly account email:";
			clientUsername_Textbox.PlaceholderText = "Butterfly Email:";
			passwordHeader_Label.Text = "Enter your Butterfly account password:";
			passwordHeader_Label.ForeColor = Color.FromArgb(255, 255, 255);
			passwordHeader_Label.Font = boldFont;
			clientPassword_Textbox.Enabled = true;
			clientPassword_Textbox.PlaceholderText = "Butterfly Password:";
			showClientPassword_Button.Enabled = true;
			gamemode_Link.Text = "Click here to create/manage a Butterfly Account";
			gamemode_Link.Visible = true;
			rememberProHenis_Checkbox.Visible = true;
			prohenisServerStatus_Link.Visible = true;
			prohenisPlayingBuild_Label.Visible = true;
			checkProHenisServer = true;
			GetProHenisServer();
		}
	}

	private async void GetProHenisServer()
	{
		await getProHenisSemaphore.WaitAsync();
		try
		{
			prohenisPlayingBuild_Label.Font = new Font(prohenisPlayingBuild_Label.Font, FontStyle.Bold | FontStyle.Italic);
			prohenisPlayingBuild_Label.ForeColor = Color.FromArgb(193, 200, 207);
			prohenisPlayingBuild_Label.Text = "Fetching...";
			while (checkProHenisServer)
			{
				using (prohenisServerWebsocket = new ClientWebSocket())
				{
					try
					{
						CancellationTokenSource cts = new CancellationTokenSource();
						cts.CancelAfter(3000);
						await prohenisServerWebsocket.ConnectAsync(prohenisServerURI, cts.Token);
						if (prohenisServerWebsocket.State == WebSocketState.Open)
						{
							ArraySegment<byte> bytesReceived = new ArraySegment<byte>(new byte[1024]);
							WebSocketReceiveResult result = await prohenisServerWebsocket.ReceiveAsync(bytesReceived, CancellationToken.None);
							string message = Encoding.UTF8.GetString(bytesReceived.Array, 0, result.Count);
							dynamic json = JsonConvert.DeserializeObject(message);
							if (json.butterflyServerList.ProHenis != null)
							{
								string version = json.butterflyServerList.ProHenis.version;
								int players = json.butterflyServerList.ProHenis.players;
								prohenisPlayingBuild_Label.Font = new Font(prohenisPlayingBuild_Label.Font, FontStyle.Bold);
								prohenisPlayingBuild_Label.ForeColor = Color.White;
								prohenisServerStatus_Link.Text = "ProHenis is Playing:";
								prohenisPlayingBuild_Label.Text = version + " [Players: " + players.ToString("N0") + "]";
							}
							else
							{
								prohenisServerStatus_Link.Text = "ProHenis Server:";
								prohenisPlayingBuild_Label.Font = new Font(prohenisPlayingBuild_Label.Font, FontStyle.Bold);
								prohenisPlayingBuild_Label.ForeColor = Color.White;
								prohenisPlayingBuild_Label.Text = "Online [Not Hosting]";
							}
						}
					}
					catch
					{
						prohenisServerStatus_Link.Text = "ProHenis Server:";
						prohenisPlayingBuild_Label.Font = new Font(prohenisPlayingBuild_Label.Font, FontStyle.Bold);
						prohenisPlayingBuild_Label.ForeColor = Color.FromArgb(193, 200, 207);
						prohenisPlayingBuild_Label.Text = "Offline";
					}
				}
				await Task.Delay(3000);
			}
		}
		finally
		{
			if (prohenisServerWebsocket.State != WebSocketState.Closed)
			{
				await prohenisServerWebsocket.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
			}
			getProHenisSemaphore.Release();
		}
	}

	private void butterflyAccount_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (gamemode_Link.Text == "Manage singleplayer settings")
		{
			bool flag = false;
			SettingsForm settingsForm = null;
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.GetType() == typeof(SettingsForm))
				{
					flag = true;
					settingsForm = (SettingsForm)openForm;
					break;
				}
			}
			if (!flag)
			{
				settingsForm = new SettingsForm();
				settingsForm.StartPosition = FormStartPosition.Manual;
				int num = Location.X + (Width - settingsForm.Width) / 2;
				int num2 = Location.Y + (Height - settingsForm.Height) / 2;
				Screen screen = Screen.FromControl(this);
				if (num + settingsForm.Width > screen.WorkingArea.Right)
				{
					num = screen.WorkingArea.Right - settingsForm.Width;
				}
				if (num2 + settingsForm.Height > screen.WorkingArea.Bottom)
				{
					num2 = screen.WorkingArea.Bottom - settingsForm.Height;
				}
				if (num < screen.WorkingArea.Left)
				{
					num = screen.WorkingArea.Left;
				}
				if (num2 < screen.WorkingArea.Top)
				{
					num2 = screen.WorkingArea.Top;
				}
				settingsForm.Location = new Point(num, num2);
				settingsForm.Show();
			}
			else
			{
				settingsForm.BringToFront();
			}
		}
		else if (gamemode_Link.Text == "Browse Public Multiplayer Servers")
		{
			bool flag2 = false;
			ServerBrowserForm serverBrowserForm = null;
			foreach (Form openForm2 in Application.OpenForms)
			{
				if (openForm2.GetType() == typeof(ServerBrowserForm))
				{
					flag2 = true;
					serverBrowserForm = (ServerBrowserForm)openForm2;
					break;
				}
			}
			if (!flag2)
			{
				serverBrowserForm = new ServerBrowserForm();
				serverBrowserForm.StartPosition = FormStartPosition.Manual;
				int num3 = Location.X + (Width - serverBrowserForm.Width) / 2;
				int num4 = Location.Y + (Height - serverBrowserForm.Height) / 2;
				Screen screen2 = Screen.FromControl(this);
				if (num3 + serverBrowserForm.Width > screen2.WorkingArea.Right)
				{
					num3 = screen2.WorkingArea.Right - serverBrowserForm.Width;
				}
				if (num4 + serverBrowserForm.Height > screen2.WorkingArea.Bottom)
				{
					num4 = screen2.WorkingArea.Bottom - serverBrowserForm.Height;
				}
				if (num3 < screen2.WorkingArea.Left)
				{
					num3 = screen2.WorkingArea.Left;
				}
				if (num4 < screen2.WorkingArea.Top)
				{
					num4 = screen2.WorkingArea.Top;
				}
				serverBrowserForm.Location = new Point(num3, num4);
				serverBrowserForm.Show();
			}
			else
			{
				serverBrowserForm.BringToFront();
			}
		}
		else if (gamemode_Link.Text == "Click here to create/manage a Butterfly Account")
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "cmd",
				Arguments = "/c start https://discord.com/channels/243932738942533633/1109528363036594177",
				CreateNoWindow = true,
				UseShellExecute = false
			});
		}
	}

	private void version_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://www.youtube.com/user/prohenis/live",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private void browseButton_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(browseButton, "Browse for local Fortnite builds");
	}

	private void openFolder_Button_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(openFolder_Button, "Open Fortnite Build folder in Explorer");
	}

	private async void browseButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (playButton.Text == "PLAY!" || playButton.Text == "DISMISS")
		{
			await find_builds.Find_Builds(destinationList, homeStatusPanel, homeStatusLabel, playButton);
		}
	}

	private void openFolder_Button_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		string text = destinationList.Text;
		if (!string.IsNullOrWhiteSpace(text) && destinationList.SelectedItem.ToString() != "Select a version:" && destinationList.SelectedItem.ToString() != "Click here to download Fortnite builds!")
		{
			if (Directory.Exists(text))
			{
				try
				{
					Process.Start("explorer.exe", text);
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show("ERROR: A problem occured trying to open the folder: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
			}
			MessageBox.Show("ERROR: Could not open this Fortnite build location\n\nThis most likely means the Fortnite build has been moved to a new location or has been deleted from your computer", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			MessageBox.Show("ERROR: Please select a Fortnite build to open it's folder", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void downloadBuildsButton_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(downloadBuildsButton, "Download Fortnite builds");
	}

	private void downloadBuildsButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		bool flag = false;
		DownloadBuildsForm downloadBuildsForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(DownloadBuildsForm))
			{
				flag = true;
				downloadBuildsForm = (DownloadBuildsForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			downloadBuildsForm = new DownloadBuildsForm();
			downloadBuildsForm.StartPosition = FormStartPosition.Manual;
			downloadBuildsForm.Location = new Point(Location.X + (Width - downloadBuildsForm.Width) / 2, Location.Y + (Height - downloadBuildsForm.Height) / 2);
			downloadBuildsForm.Show();
		}
		else
		{
			downloadBuildsForm.BringToFront();
		}
	}

	private void buildInfo_Button_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(buildInfo_Button, "Verify the selected folder's Fortnite version, build number, & unreal engine version");
	}

	private async void buildInfo_Button_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (playButton.Text == "PLEASE WAIT..." || playButton.Text == "CLOSE FORTNITE")
		{
			return;
		}
		if (destinationList.Text == "Select a version:" || destinationList.Text == "Click here to download Fortnite builds!")
		{
			MessageBox.Show("ERROR: Please select a Fortnite verison to verify", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		DialogResult runFortniteChecker = MessageBox.Show("This feature will fetch the following information for the selected Fortnite build: \n\nGame Version\nBuild Number\nUnreal Engine Version\n\nThis can be useful if you're unsure which Fortnite version exists in the selected folder.\n\nDo you want to continue?", "Verify Fortnite Build", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (runFortniteChecker == DialogResult.Yes)
		{
			playButton.Text = "PLEASE WAIT...";
			homeStatusLabel.Text = "Fetching Fortnite Version... (please wait)";
			homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
			homeStatusLabel.Visible = true;
			homeStatusPanel.Visible = true;
			await Task.Delay(1000);
			string selectedFolder = destinationList.SelectedItem.ToString();
			string[] files = null;
			await Task.Run(() =>
			{
				files = Directory.GetFiles(selectedFolder, "FortniteClient-Win64-Shipping.exe", SearchOption.AllDirectories);
			});
			string parentFolder = Path.GetDirectoryName(files[0]);
			string checkFortPath = parentFolder + "\\FortniteClient-Win64-Shipping.exe";
			if (File.Exists(checkFortPath))
			{
				Label label = homeStatusLabel;
				label.Text = await manage_processes.FortniteVersionFinder(checkFortPath);
				homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
				homeStatusLabel.Visible = true;
				homeStatusPanel.Visible = true;
				playButton.Text = "DISMISS";
			}
			else
			{
				MessageBox.Show("ERROR: Cannot find any Fortnite executeables to check.\n\nPlease make you selected a proper Fortnite build location.\n\nIf you continue seeing this error, try re-downloading the version you want to check", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}

	private void removeDestinationListItem_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(removeDestinationListItemButton, "Remove the selected Fortnite build from the list");
	}

	private void removeDestinationListItem_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (destinationList.SelectedItem.ToString() == "Select a version:" || destinationList.SelectedItem.ToString() == "Click here to download Fortnite builds!")
		{
			return;
		}
		DialogResult dialogResult = MessageBox.Show("Are you sure you want to remove build '" + destinationList.Text + "' from the drop-down list?\n\nThis will NOT delete the Fortnite build from your computer.\nIt will just remove it from the drop-down list", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		string selectedItem = destinationList.SelectedItem.ToString();
		destinationList.Items.RemoveAt(destinationList.SelectedIndex);
		destinationList.SelectedIndex = 0;
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher", writable: true);
		if (registryKey == null)
		{
			return;
		}
		string[] array = (string[])registryKey.GetValue("ButterflyLauncher_InstalledVersions");
		if (array != null)
		{
			List<string> list = array.Where((string version) => !version.StartsWith(selectedItem)).ToList();
			registryKey.SetValue("ButterflyLauncher_InstalledVersions", list.ToArray(), RegistryValueKind.MultiString);
		}
	}

	private void clearDestinationList_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(clearDestinationListButton, "Clear your list of Fortnite builds");
	}

	private void clearDestinationList_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		DialogResult dialogResult = MessageBox.Show("Are you sure you want to reset your list of Fortnite builds?\n\nThis will NOT delete the Fortnite builds from your computer.\nIt will just clear the drop-down list", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		destinationList.Items.Clear();
		destinationList.ForeColor = Color.FromArgb(193, 200, 207);
		destinationList.Items.Insert(0, "Select a version:");
		destinationList.SelectedIndex = 0;
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher", writable: true))
		{
			if (registryKey != null)
			{
				if (registryKey.GetValue("ButterflyLauncher_DestinationList") != null)
				{
					registryKey.DeleteValue("ButterflyLauncher_DestinationList");
				}
				if (registryKey.GetValue("ButterflyLauncher_InstalledVersions") != null)
				{
					registryKey.DeleteValue("ButterflyLauncher_InstalledVersions");
				}
			}
		}
		MessageBox.Show("Successfully cleared your build list!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void clientPassword_Textbox_MouseDown(object sender, MouseEventArgs e)
	{
		if (gamemode_ComboBox.SelectedItem.ToString() == "Singleplayer")
		{
			passwordHeader_Label.Focus();
		}
	}

	public void JoinServer(string serverVersionPath)
	{
		if (serverVersionPath == "Unknown")
		{
			MessageBox.Show("ERROR: Could not find your " + ServerBrowserForm.joiningServerVersion + " folder.\n\nPlease start it manually", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			if (destinationList == null || gamemode_ComboBox == null || string.IsNullOrEmpty(serverVersionPath))
			{
				return;
			}
			int num = gamemode_ComboBox.Items.IndexOf("Multiplayer");
			if (num != -1)
			{
				gamemode_ComboBox.SelectedIndex = num;
			}
			int num2 = destinationList.Items.IndexOf(serverVersionPath);
			if (num2 != -1)
			{
				destinationList.SelectedIndex = num2;
				destinationList.ForeColor = Color.White;
				if (playButton != null)
				{
					playButton.PerformClick();
				}
			}
		}
	}

	private async void playButton_Click(object sender, EventArgs e)
	{
		butterflyLauncherTitle_Label.Focus();
		if (playButton.Text == "CANCEL SEARCH")
		{
			find_builds.StopFindBuildsSearch();
			homeStatusLabel.Text = "No new Fortnite Builds were added";
			homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
			homeStatusPanel.Visible = true;
			homeStatusLabel.Visible = true;
			playButton.Text = "DISMISS";
		}
		else if (playButton.Text == "CANCEL PROCESSING")
		{
			FindBuilds.cancelProcessing = true;
		}
		else
		{
			if (playButton.Text == "PLEASE WAIT...")
			{
				return;
			}
			if (playButton.Text == "DISMISS")
			{
				playButton.Text = "PLAY!";
				homeStatusLabel.Visible = false;
				homeStatusPanel.Visible = false;
			}
			else if (playButton.Text == "CLOSE FORTNITE")
			{
				ManageProcesses manageProcesses = new ManageProcesses();
				if (gamemode_ComboBox.SelectedItem.ToString() == "Singleplayer")
				{
					manageProcesses.KillProcess(ManageProcesses.fortniteGameID);
					manageProcesses.KillProcess(ManageProcesses.fortniteSingleplayerServerID);
				}
				else
				{
					manageProcesses.KillProcess(ManageProcesses.fortniteGameID);
				}
			}
			else
			{
				if (!(playButton.Text == "PLAY!"))
				{
					return;
				}
				string selectedFolder = destinationList.SelectedItem.ToString();
				if (homeStatusPanel.Visible)
				{
					return;
				}
				string clientLogin;
				string clientPassword;
				if (gamemode_ComboBox.SelectedItem.ToString() == "ProHenis Servers")
				{
					if (string.IsNullOrWhiteSpace(clientUsername_Textbox.Text) || !clientUsername_Textbox.Text.Contains("@") || !clientUsername_Textbox.Text.Contains("."))
					{
						MessageBox.Show("ERROR: Please enter your Butterfly account email", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (string.IsNullOrWhiteSpace(clientPassword_Textbox.Text))
					{
						MessageBox.Show("ERROR: Please enter your Butterfly account password", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (!rememberProHenis_Checkbox.Checked)
					{
						RegistryKey butterflylauncher_prohenisUsernameKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\ButterflyLauncher", writable: true);
						if (butterflylauncher_prohenisUsernameKey != null)
						{
							butterflylauncher_prohenisUsernameKey.DeleteValue("ButterflyLauncher_ProHenisServerUsername", throwOnMissingValue: false);
							butterflylauncher_prohenisUsernameKey.Close();
						}
						RegistryKey butterflylauncher_prohenisPasswordKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\ButterflyLauncher", writable: true);
						if (butterflylauncher_prohenisPasswordKey != null)
						{
							butterflylauncher_prohenisPasswordKey.DeleteValue("ButterflyLauncher_ProHenisServerPassword", throwOnMissingValue: false);
							butterflylauncher_prohenisPasswordKey.Close();
						}
					}
					clientLogin = clientUsername_Textbox.Text;
					clientPassword = clientPassword_Textbox.Text;
				}
				else
				{
					if (string.IsNullOrWhiteSpace(clientUsername_Textbox.Text))
					{
						MessageBox.Show("ERROR: Please enter your in-game name", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					clientLogin = (clientUsername_Textbox.Text.Contains("@") ? clientUsername_Textbox.Text : (clientUsername_Textbox.Text + "@butterflylauncher.gg"));
					clientPassword = ((!string.IsNullOrWhiteSpace(clientPassword_Textbox.Text)) ? clientPassword_Textbox.Text : "butterflylauncher");
					RegistryKey butterflylauncher_usernameKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
					butterflylauncher_usernameKey.SetValue("ButterflyLauncher_Username", clientUsername_Textbox.Text);
				}
				if (string.IsNullOrWhiteSpace(destinationList.Text))
				{
					MessageBox.Show("ERROR: Please select a Fortnite version to play", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				if (destinationList.Text == "Select a version:" || destinationList.Text == "Click here to download Fortnite builds!")
				{
					MessageBox.Show("ERROR: Please select a Fortnite version to play", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				if (!Directory.Exists(selectedFolder))
				{
					MessageBox.Show("ERROR: The folder '" + selectedFolder + "' does not exist. Please verify the location & try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				string[] startEXE = Directory.GetFiles(selectedFolder, "FortniteClient-Win64-Shipping.exe", SearchOption.AllDirectories);
				string parentFolder = Path.GetDirectoryName(startEXE[0]);
				string fortPath = parentFolder + "\\FortniteClient-Win64-Shipping.exe";
				string FLauncherPath = parentFolder + "\\FortniteLauncher.exe";
				string EACPath = parentFolder + "\\FortniteClient-Win64-Shipping_EAC.exe";
				string launchConsoleDLL = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher").GetValue("ButterflyLauncher_ConsoleDLLPath").ToString();
				string launchBackendDLL = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher").GetValue("ButterflyLauncher_BackendDLLPath").ToString();
				string startAdditionalGameArgs = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher").GetValue("ButterflyLauncher_AdditionalGameArgs").ToString();
				string gameClientArgs = $"-AUTH_LOGIN={clientLogin} -AUTH_PASSWORD={clientPassword} -AUTH_TYPE=epic -epicapp=Fortnite -epicenv=Prod -epiclocale=en-us -epicportal -skippatchcheck -nobe -fromfl=eac -fltoken=3db3ba5dcbd2e16703f3978d -caldera=eyJhbGciOiJFUzI1NiIsInR5cCI6IkpXVCJ9.eyJhY2NvdW50X2lkIjoiYmU5ZGE1YzJmYmVhNDQwN2IyZjQwZWJhYWQ4NTlhZDQiLCJnZW5lcmF0ZWQiOjE2Mzg3MTcyNzgsImNhbGRlcmFHdWlkIjoiMzgxMGI4NjMtMmE2NS00NDU3LTliNTgtNGRhYjNiNDgyYTg2IiwiYWNQcm92aWRlciI6IkVhc3lBbnRpQ2hlYXQiLCJub3RlcyI6IiIsImZhbGxiYWNrIjpmYWxzZX0.VAWQB67RTxhiWOxx7DBjnzDnXyyEnX7OljJm-j2d88G_WgwQ9wrE6lwMEHZHjBd1ISJdUO1UVUqkfLdU5nofBQ {startAdditionalGameArgs}";
				string gameMode = gamemode_ComboBox.Text;
				string proHenisVersion = prohenisPlayingBuild_Label.Text;
				if (!Directory.Exists(selectedFolder))
				{
					MessageBox.Show("ERROR: The folder '" + selectedFolder + "' does not exist. Please verify the location & try again.", "Directory Not Found", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!File.Exists(launchConsoleDLL))
				{
					MessageBox.Show("ERROR: The console DLL (" + Path.GetFileName(launchConsoleDLL) + ") cannot be found. Please go to settings & choose a console DLL file", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!File.Exists(launchBackendDLL))
				{
					MessageBox.Show("ERROR: The backend DLL (" + Path.GetFileName(launchBackendDLL) + ") cannot be found. Please go to settings & choose a backend DLL file", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (File.Exists(fortPath))
				{
					Process[] nonButterflyProcesses = Process.GetProcessesByName("FortniteClient-Win64-Shipping");
					int nonButterflyProcessID = -1;
					bool nonButterflyFound = false;
					Process[] array = nonButterflyProcesses;
					foreach (Process process in array)
					{
						if (process.Id != ManageProcesses.fortniteGameID && process.Id != ManageProcesses.fortniteServerID && process.Id != ManageProcesses.fortniteSingleplayerServerID)
						{
							nonButterflyProcessID = process.Id;
							nonButterflyFound = true;
							break;
						}
					}
					if (nonButterflyFound)
					{
						DialogResult nonButterflyFoundResult = MessageBox.Show("WARNING: It looks like another instance of Fortnite is already open\n\nAre you sure you want to continue launching a new Fortnite process?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
						if (nonButterflyFoundResult == DialogResult.No)
						{
							return;
						}
						DialogResult killNonButterflyFoundResult = MessageBox.Show($"Do you want to close the other instance of Fortnite? (Process ID: {nonButterflyProcessID})", "Close?", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
						if (killNonButterflyFoundResult == DialogResult.No)
						{
							return;
						}
						string[] fortniteProcessNames = new string[5] { "FortniteClient-Win64-Shipping", "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server" };
						string[] array2 = fortniteProcessNames;
						foreach (string processName in array2)
						{
							Process[] processes = Process.GetProcessesByName(processName);
							Process[] array3 = processes;
							foreach (Process process2 in array3)
							{
								process2.Kill();
							}
						}
					}
					playButton.Text = "PLEASE WAIT...";
					string[] folderFiles = Directory.GetFiles(selectedFolder, "FortniteClient-Win64-Shipping.exe", SearchOption.AllDirectories);
					if (folderFiles.Length < 0)
					{
						MessageBox.Show("ERROR: Cannot find executables for launch. \n\nPlease make you selected a proper Fortnite build location. \n\nIf you continue seeing this error, try re-downloading the version you're trying to launch", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					switch (gameMode)
					{
					case "Singleplayer":
					{
						homeStatusLabel.Text = "Preparing Fortnite Singleplayer... (please wait)";
						homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						homeStatusLabel.Visible = true;
						homeStatusPanel.Visible = true;
						await Task.Delay(1000);
						string singleplayerServerArgs = "-AUTH_LOGIN=ButterflyBot -AUTH_PASSWORD=butterflylauncher -AUTH_TYPE=epic -epicapp=Fortnite -epicenv=Prod -epiclocale=en-us -epicportal -skippatchcheck -nobe -fromfl=eac -fltoken=3db3ba5dcbd2e16703f3978d -nosplash -nosound -nullrhi -useolditemcards";
						string singleplayerServerDLL = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "singleplayer.dll");
						manage_processes.LaunchSingleplayer(fortPath, FLauncherPath, EACPath, gameClientArgs, singleplayerServerArgs, launchConsoleDLL, launchBackendDLL, singleplayerServerDLL, homeStatusPanel, homeStatusLabel, playButton, gameMode);
						break;
					}
					case "Multiplayer":
						homeStatusLabel.Text = "Preparing Fortnite... (please wait)";
						homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						homeStatusLabel.Visible = true;
						homeStatusPanel.Visible = true;
						await Task.Delay(1000);
						manage_processes.LaunchFortnite(fortPath, FLauncherPath, EACPath, gameClientArgs, clientLogin, clientPassword, homeStatusPanel, homeStatusLabel, playButton, gameMode, proHenisVersion);
						break;
					case "ProHenis Servers":
						homeStatusLabel.Text = "Preparing to join ProHenis Servers...";
						homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						homeStatusPanel.Visible = true;
						homeStatusLabel.Visible = true;
						await Task.Delay(1000);
						homeStatusLabel.Text = "Checking for Butterfly Launcher updates...";
						homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						await Task.Delay(1000);
						proHenisCheckForUpdate = true;
						CheckForUpdate();
						await Task.Delay(1000);
						if (latestVersion > installedVersion)
						{
							MessageBox.Show("ERROR: You are using an outdated version of the Butterfly Launcher\n\nPlease update to the latest version of the Butterfly Launcher to connect to ProHenis Servers", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							homeStatusLabel.Text = "ERROR: Outdated Butterfly Launcher. Please update to the latest version";
							homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
							homeStatusPanel.Visible = true;
							homeStatusLabel.Visible = true;
							playButton.Text = "DISMISS";
						}
						else
						{
							homeStatusLabel.Text = "Your Butterfly Launcher is up-to-date!";
							homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
							homeStatusPanel.Visible = true;
							homeStatusLabel.Visible = true;
							await Task.Delay(1000);
							manage_processes.LaunchFortnite(fortPath, FLauncherPath, EACPath, gameClientArgs, clientLogin, clientPassword, homeStatusPanel, homeStatusLabel, playButton, gameMode, proHenisVersion);
						}
						break;
					}
				}
				else if (!File.Exists(fortPath))
				{
					MessageBox.Show("ERROR: Cannot find executables for launch. \n\nPlease make you selected a proper Fortnite build location. \n\nIf you continue seeing this error, try re-downloading the version you're trying to launch", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}
	}

	private void AutoUpdaterOnCheckForUpdateEvent(UpdateInfoEventArgs args)
	{
		if (args.Error == null)
		{
			if (args.IsUpdateAvailable)
			{
				if (proHenisCheckForUpdate)
				{
					return;
				}
				DialogResult dialogResult = ((!args.Mandatory.Value) ? MessageBox.Show("A new version of the Butterfly Launcher is available! Do you want to update now?", "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) : MessageBox.Show($"A new version of the Butterfly Launcher is required! You are using version {args.InstalledVersion} & version {args.CurrentVersion} is available. Press Ok to begin updating.", "Update Available", MessageBoxButtons.OK, MessageBoxIcon.Asterisk));
				if (!dialogResult.Equals(DialogResult.Yes) && !dialogResult.Equals(DialogResult.OK))
				{
					return;
				}
				try
				{
					if (AutoUpdater.DownloadUpdate(args))
					{
						Application.Exit();
						manage_dependencies.ResetFiles();
						manage_dependencies.ResetLawin();
					}
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, ex.GetType().ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
			}
			if (userCheckedForUpdate)
			{
				if (latestVersion < installedVersion)
				{
					MessageBox.Show("You're running an un-released version of the Butterfly Launcher!", "No update available", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("You're running the latest version of the Butterfly Launcher!", "No update available", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				userCheckedForUpdate = false;
			}
		}
		else if (args.Error is WebException)
		{
			MessageBox.Show("ERROR: There was a problem checking for updates.\n\nPlease check your internet connection and try again.", "Update Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			MessageBox.Show(args.Error.Message, args.Error.GetType().ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		if (DwmSetWindowAttribute(Handle, 19, new int[1] { 1 }, 4) != 0)
		{
			DwmSetWindowAttribute(Handle, 20, new int[1] { 1 }, 4);
		}
	}

	private int ScaleWidth(int width)
	{
		return (int)((float)width * GetDpiScaling());
	}

	private int ScaleHeight(int height)
	{
		return (int)((float)height * GetDpiScaling());
	}

	private float GetDpiScaling()
	{
		using Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
		return graphics.DpiX / 96f;
	}

	private async void butterflyLauncherClosing(object sender, FormClosingEventArgs e)
	{
		Process[] fortniteProcess = Process.GetProcessesByName("FortniteClient-Win64-Shipping");
		string shouldAskAgain = "0";
		RegistryKey butterflylauncher_askAgain = Registry.CurrentUser.OpenSubKey("SOFTWARE\\ButterflyLauncher");
		if (butterflylauncher_askAgain != null)
		{
			string askAgain = (string)butterflylauncher_askAgain?.GetValue("ButterflyLauncher_AskBeforeClosing");
			if (!string.IsNullOrEmpty(askAgain))
			{
				shouldAskAgain = askAgain;
			}
		}
		if (fortniteProcess.Length != 0 && shouldAskAgain == "0")
		{
			bool userHasConfirmed = false;
			Form prompt = new Form();
			prompt.Font = SystemFonts.MessageBoxFont;
			prompt.AutoScaleDimensions = new SizeF(96f, 96f);
			prompt.AutoScaleMode = AutoScaleMode.Dpi;
			prompt.Width = ScaleWidth(400);
			prompt.Height = ScaleHeight(200);
			prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
			prompt.Text = "Confirmation";
			prompt.StartPosition = FormStartPosition.CenterScreen;
			prompt.FormClosing += (object? s, FormClosingEventArgs e2) =>
			{
				if (!userHasConfirmed)
				{
					e2.Cancel = true;
				}
			};
			Label textLabel = new Label
			{
				Top = ScaleHeight(20),
				Left = ScaleWidth(50),
				Height = ScaleHeight(50),
				Width = ScaleWidth(400),
				Text = "An instance of Fortnite is still open...\nDo you want to close all instances of Fortnite?"
			};
			CheckBox checkbox = new CheckBox
			{
				Top = ScaleHeight(80),
				Left = ScaleWidth(50),
				Width = ScaleWidth(250),
				Text = "Don't ask again"
			};
			Button yesButton = new Button
			{
				Top = ScaleHeight(120),
				Left = ScaleWidth(50),
				Height = ScaleHeight(23),
				Width = ScaleWidth(100),
				Text = "Yes"
			};
			Button noButton = new Button
			{
				Top = ScaleHeight(120),
				Left = ScaleWidth(170),
				Height = ScaleHeight(23),
				Width = ScaleWidth(100),
				Text = "No"
			};
			yesButton.Click += (object? obj, EventArgs e2) =>
			{
				userHasConfirmed = true;
				if (ManageProcesses.fortniteServerID != -1 && ManageProcesses.bServerStartMessageSent)
				{
					manage_processes.KillProcess(ManageProcesses.fortniteServerID);
					ManageProcesses.fnCheckDiscoverableServer = false;
				}
				if (checkbox.Checked)
				{
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
					registryKey.SetValue("ButterflyLauncher_AskBeforeClosing", "1");
					string[] array3 = new string[6] { "FortniteClient-Win64-Shipping", "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server", "parser" };
					try
					{
						string[] array4 = array3;
						foreach (string processName in array4)
						{
							Process[] processesByName = Process.GetProcessesByName(processName);
							Process[] array5 = processesByName;
							foreach (Process process2 in array5)
							{
								process2.Kill();
							}
						}
					}
					catch (Exception)
					{
					}
				}
				else
				{
					string[] array6 = new string[6] { "FortniteClient-Win64-Shipping", "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server", "parser" };
					try
					{
						string[] array7 = array6;
						foreach (string processName2 in array7)
						{
							Process[] processesByName2 = Process.GetProcessesByName(processName2);
							Process[] array8 = processesByName2;
							foreach (Process process3 in array8)
							{
								process3.Kill();
							}
						}
					}
					catch (Exception)
					{
					}
				}
				prompt.Close();
			};
			noButton.Click += (object? obj, EventArgs e2) =>
			{
				userHasConfirmed = true;
				if (ManageProcesses.fortniteServerID != -1 && ManageProcesses.bServerStartMessageSent)
				{
					manage_processes.KillProcess(ManageProcesses.fortniteServerID);
					ManageProcesses.fnCheckDiscoverableServer = false;
				}
				if (checkbox.Checked)
				{
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
					registryKey.SetValue("ButterflyLauncher_AskBeforeClosing", "2");
				}
				prompt.Close();
			};
			prompt.Controls.Add(yesButton);
			prompt.Controls.Add(noButton);
			prompt.Controls.Add(textLabel);
			prompt.Controls.Add(checkbox);
			prompt.ShowDialog();
		}
		else if (shouldAskAgain == "1")
		{
			string[] processNames = new string[6] { "FortniteClient-Win64-Shipping", "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server", "parser" };
			try
			{
				string[] array = processNames;
				foreach (string name in array)
				{
					Process[] processes = Process.GetProcessesByName(name);
					Process[] array2 = processes;
					foreach (Process process in array2)
					{
						process.Kill();
					}
				}
			}
			catch (Exception)
			{
			}
		}
		else if (!(shouldAskAgain == "2"))
		{
		}
		KillProcess("FortniteClient-Win64-Shipping_EAC", "[HOME] - FORM_CLOSE: Fortnite_EAC Process Killed");
		KillProcess("FortniteClient-Win64-Shipping_BE", "[HOME] - FORM_CLOSE: Fortnite_BE Process Killed");
		KillProcess("FortniteLauncher", "[HOME] - FORM_CLOSE: Fortnite Launcher Process Killed");
		KillProcess("parser", "[HOME] - FORM_CLOSE: Parser Process Killed");
		KillProcess("lawin_server", "[HOME] - FORM_CLOSE: Lawin Server Killed");
		ManageProcesses.fnCheckClient = false;
		ManageProcesses.fnCheckProcesses = false;
		List<Form> formsToClose = new List<Form>();
		foreach (Form form in Application.OpenForms)
		{
			if (form is DownloadBuildsForm || form is MatchmakingForm || form is SettingsForm || form is ServerBrowserForm)
			{
				formsToClose.Add(form);
			}
		}
		foreach (Form form2 in formsToClose)
		{
			form2.Close();
		}
		await Task.Delay(1000);
		static void KillProcess(string processName, string message)
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			Process[] array3 = processesByName;
			foreach (Process process2 in array3)
			{
				process2.Kill();
			}
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.Home));
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges25 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges26 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges27 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges28 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges29 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges30 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		this.butterflyLauncherLogo = new System.Windows.Forms.PictureBox();
		this.chooseADestination_Label = new System.Windows.Forms.Label();
		this.butterflyLauncherTitle_Label = new System.Windows.Forms.Label();
		this.welcomeToThe_Label = new System.Windows.Forms.Label();
		this.usernameHeader_Label = new System.Windows.Forms.Label();
		this.madeByProHenis_Label = new System.Windows.Forms.Label();
		this.versionLabel = new System.Windows.Forms.Label();
		this.clientUsername_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.browseButton = new Guna.UI2.WinForms.Guna2Button();
		this.downloadBuildsButton = new Guna.UI2.WinForms.Guna2Button();
		this.removeDestinationListItemButton = new Guna.UI2.WinForms.Guna2Button();
		this.clearDestinationListButton = new Guna.UI2.WinForms.Guna2Button();
		this.settingsButton = new Guna.UI2.WinForms.Guna2Button();
		this.homeStatusPanel = new System.Windows.Forms.Panel();
		this.homeStatusLabel = new System.Windows.Forms.Label();
		this.clientPassword_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.passwordHeader_Label = new System.Windows.Forms.Label();
		this.destinationList = new Guna.UI2.WinForms.Guna2ComboBox();
		this.showClientPassword_Button = new Guna.UI2.WinForms.Guna2Button();
		this.playButton = new Guna.UI2.WinForms.Guna2Button();
		this.matchmakingButton = new Guna.UI2.WinForms.Guna2Button();
		this.gamemode_ComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.chooseAMode_Label = new System.Windows.Forms.Label();
		this.openFolder_Button = new Guna.UI2.WinForms.Guna2Button();
		this.gamemode_Link = new System.Windows.Forms.LinkLabel();
		this.chooseAMode_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.rememberProHenis_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.prohenisPlayingBuild_Label = new System.Windows.Forms.Label();
		this.prohenisServerStatus_Link = new System.Windows.Forms.LinkLabel();
		this.buildInfo_Button = new Guna.UI2.WinForms.Guna2Button();
		this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.chooseAVersion_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.faqButton = new Guna.UI2.WinForms.Guna2Button();
		((System.ComponentModel.ISupportInitialize)this.butterflyLauncherLogo).BeginInit();
		this.homeStatusPanel.SuspendLayout();
		this.chooseAMode_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		this.tableLayoutPanel3.SuspendLayout();
		this.chooseAVersion_TableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		this.butterflyLauncherLogo.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_Logo;
		this.butterflyLauncherLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.butterflyLauncherLogo.Location = new System.Drawing.Point(115, 15);
		this.butterflyLauncherLogo.Name = "butterflyLauncherLogo";
		this.butterflyLauncherLogo.Size = new System.Drawing.Size(61, 60);
		this.butterflyLauncherLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.butterflyLauncherLogo.TabIndex = 35;
		this.butterflyLauncherLogo.TabStop = false;
		this.chooseADestination_Label.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.chooseADestination_Label.AutoSize = true;
		this.chooseADestination_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.chooseADestination_Label.ForeColor = System.Drawing.Color.White;
		this.chooseADestination_Label.Location = new System.Drawing.Point(0, 7);
		this.chooseADestination_Label.Margin = new System.Windows.Forms.Padding(0);
		this.chooseADestination_Label.Name = "chooseADestination_Label";
		this.chooseADestination_Label.Size = new System.Drawing.Size(149, 19);
		this.chooseADestination_Label.TabIndex = 34;
		this.chooseADestination_Label.Text = "Choose a version:";
		this.butterflyLauncherTitle_Label.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.butterflyLauncherTitle_Label.AutoSize = true;
		this.butterflyLauncherTitle_Label.Font = new System.Drawing.Font("Arial", 19.698112f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.butterflyLauncherTitle_Label.ForeColor = System.Drawing.Color.White;
		this.butterflyLauncherTitle_Label.Location = new System.Drawing.Point(0, 28);
		this.butterflyLauncherTitle_Label.Margin = new System.Windows.Forms.Padding(0);
		this.butterflyLauncherTitle_Label.Name = "butterflyLauncherTitle_Label";
		this.butterflyLauncherTitle_Label.Size = new System.Drawing.Size(274, 34);
		this.butterflyLauncherTitle_Label.TabIndex = 1;
		this.butterflyLauncherTitle_Label.Text = "Butterfly Launcher";
		this.welcomeToThe_Label.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.welcomeToThe_Label.AutoSize = true;
		this.welcomeToThe_Label.Font = new System.Drawing.Font("Arial", 16.301888f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.welcomeToThe_Label.ForeColor = System.Drawing.Color.White;
		this.welcomeToThe_Label.Location = new System.Drawing.Point(41, 0);
		this.welcomeToThe_Label.Margin = new System.Windows.Forms.Padding(0);
		this.welcomeToThe_Label.Name = "welcomeToThe_Label";
		this.welcomeToThe_Label.Size = new System.Drawing.Size(191, 28);
		this.welcomeToThe_Label.TabIndex = 31;
		this.welcomeToThe_Label.Text = "Welcome to the";
		this.usernameHeader_Label.AutoSize = true;
		this.usernameHeader_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.usernameHeader_Label.ForeColor = System.Drawing.Color.White;
		this.usernameHeader_Label.Location = new System.Drawing.Point(14, 129);
		this.usernameHeader_Label.Name = "usernameHeader_Label";
		this.usernameHeader_Label.Size = new System.Drawing.Size(206, 19);
		this.usernameHeader_Label.TabIndex = 30;
		this.usernameHeader_Label.Text = "Enter your in-game name:";
		this.madeByProHenis_Label.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.madeByProHenis_Label.AutoSize = true;
		this.madeByProHenis_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.madeByProHenis_Label.ForeColor = System.Drawing.Color.White;
		this.madeByProHenis_Label.Location = new System.Drawing.Point(68, 65);
		this.madeByProHenis_Label.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
		this.madeByProHenis_Label.Name = "madeByProHenis_Label";
		this.madeByProHenis_Label.Size = new System.Drawing.Size(137, 18);
		this.madeByProHenis_Label.TabIndex = 402;
		this.madeByProHenis_Label.Text = "Made by ProHenis";
		this.versionLabel.AutoSize = true;
		this.versionLabel.Font = new System.Drawing.Font("Arial", 8.150944f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.versionLabel.ForeColor = System.Drawing.Color.White;
		this.versionLabel.Location = new System.Drawing.Point(4, 8);
		this.versionLabel.Name = "versionLabel";
		this.versionLabel.Size = new System.Drawing.Size(47, 16);
		this.versionLabel.TabIndex = 403;
		this.versionLabel.Text = "1.0.0.0";
		this.versionLabel.Click += new System.EventHandler(this.versionLabel_Click);
		this.versionLabel.MouseHover += new System.EventHandler(this.versionLabel_MouseHover);
		this.clientUsername_Textbox.BorderThickness = 0;
		this.clientUsername_Textbox.CustomizableEdges = customizableEdges;
		this.clientUsername_Textbox.DefaultText = "";
		this.clientUsername_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.clientUsername_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.clientUsername_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.clientUsername_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.clientUsername_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.clientUsername_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.clientUsername_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.clientUsername_Textbox.ForeColor = System.Drawing.Color.White;
		this.clientUsername_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.clientUsername_Textbox.Location = new System.Drawing.Point(14, 151);
		this.clientUsername_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.clientUsername_Textbox.Name = "clientUsername_Textbox";
		this.clientUsername_Textbox.PasswordChar = '\0';
		this.clientUsername_Textbox.PlaceholderText = "What would you like to be called?";
		this.clientUsername_Textbox.SelectedText = "";
		this.clientUsername_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges2;
		this.clientUsername_Textbox.Size = new System.Drawing.Size(566, 36);
		this.clientUsername_Textbox.TabIndex = 10;
		this.browseButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.browseButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_BrowseIcon;
		this.browseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.browseButton.BorderColor = System.Drawing.Color.FromArgb(19, 19, 22);
		this.browseButton.BorderRadius = 3;
		this.browseButton.CustomBorderColor = System.Drawing.Color.White;
		this.browseButton.CustomizableEdges = customizableEdges3;
		this.browseButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.browseButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.browseButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.browseButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.browseButton.FillColor = System.Drawing.Color.Transparent;
		this.browseButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.browseButton.ForeColor = System.Drawing.Color.White;
		this.browseButton.Location = new System.Drawing.Point(334, 388);
		this.browseButton.Name = "browseButton";
		this.browseButton.ShadowDecoration.CustomizableEdges = customizableEdges4;
		this.browseButton.Size = new System.Drawing.Size(36, 36);
		this.browseButton.TabIndex = 1;
		this.browseButton.TabStop = false;
		this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
		this.browseButton.MouseHover += new System.EventHandler(this.browseButton_MouseHover);
		this.downloadBuildsButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.downloadBuildsButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_DownloadIcon;
		this.downloadBuildsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.downloadBuildsButton.BorderColor = System.Drawing.Color.Transparent;
		this.downloadBuildsButton.CustomizableEdges = customizableEdges5;
		this.downloadBuildsButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.downloadBuildsButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.downloadBuildsButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.downloadBuildsButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.downloadBuildsButton.FillColor = System.Drawing.Color.Transparent;
		this.downloadBuildsButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.downloadBuildsButton.ForeColor = System.Drawing.Color.White;
		this.downloadBuildsButton.Location = new System.Drawing.Point(418, 388);
		this.downloadBuildsButton.Name = "downloadBuildsButton";
		this.downloadBuildsButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
		this.downloadBuildsButton.Size = new System.Drawing.Size(36, 36);
		this.downloadBuildsButton.TabIndex = 407;
		this.downloadBuildsButton.TabStop = false;
		this.downloadBuildsButton.Click += new System.EventHandler(this.downloadBuildsButton_Click);
		this.downloadBuildsButton.MouseHover += new System.EventHandler(this.downloadBuildsButton_MouseHover);
		this.removeDestinationListItemButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.removeDestinationListItemButton.BackgroundImage = (System.Drawing.Image)resources.GetObject("removeDestinationListItemButton.BackgroundImage");
		this.removeDestinationListItemButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.removeDestinationListItemButton.BorderColor = System.Drawing.Color.Transparent;
		this.removeDestinationListItemButton.CustomizableEdges = customizableEdges7;
		this.removeDestinationListItemButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.removeDestinationListItemButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.removeDestinationListItemButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.removeDestinationListItemButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.removeDestinationListItemButton.FillColor = System.Drawing.Color.Transparent;
		this.removeDestinationListItemButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.removeDestinationListItemButton.ForeColor = System.Drawing.Color.White;
		this.removeDestinationListItemButton.Location = new System.Drawing.Point(502, 388);
		this.removeDestinationListItemButton.Name = "removeDestinationListItemButton";
		this.removeDestinationListItemButton.ShadowDecoration.CustomizableEdges = customizableEdges8;
		this.removeDestinationListItemButton.Size = new System.Drawing.Size(36, 36);
		this.removeDestinationListItemButton.TabIndex = 408;
		this.removeDestinationListItemButton.TabStop = false;
		this.removeDestinationListItemButton.Click += new System.EventHandler(this.removeDestinationListItem_Click);
		this.removeDestinationListItemButton.MouseHover += new System.EventHandler(this.removeDestinationListItem_MouseHover);
		this.clearDestinationListButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.clearDestinationListButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_ResetIcon;
		this.clearDestinationListButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.clearDestinationListButton.BorderColor = System.Drawing.Color.Transparent;
		this.clearDestinationListButton.CustomizableEdges = customizableEdges9;
		this.clearDestinationListButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.clearDestinationListButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.clearDestinationListButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.clearDestinationListButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.clearDestinationListButton.FillColor = System.Drawing.Color.Transparent;
		this.clearDestinationListButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.clearDestinationListButton.ForeColor = System.Drawing.Color.White;
		this.clearDestinationListButton.Location = new System.Drawing.Point(544, 388);
		this.clearDestinationListButton.Name = "clearDestinationListButton";
		this.clearDestinationListButton.ShadowDecoration.CustomizableEdges = customizableEdges10;
		this.clearDestinationListButton.Size = new System.Drawing.Size(36, 36);
		this.clearDestinationListButton.TabIndex = 409;
		this.clearDestinationListButton.TabStop = false;
		this.clearDestinationListButton.Click += new System.EventHandler(this.clearDestinationList_Click);
		this.clearDestinationListButton.MouseHover += new System.EventHandler(this.clearDestinationList_MouseHover);
		this.settingsButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.settingsButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_SettingsIcon;
		this.settingsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.settingsButton.BorderColor = System.Drawing.Color.Transparent;
		this.settingsButton.CustomizableEdges = customizableEdges11;
		this.settingsButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.settingsButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.settingsButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.settingsButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.settingsButton.FillColor = System.Drawing.Color.Transparent;
		this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.settingsButton.ForeColor = System.Drawing.Color.White;
		this.settingsButton.Location = new System.Drawing.Point(544, 12);
		this.settingsButton.Name = "settingsButton";
		this.settingsButton.ShadowDecoration.CustomizableEdges = customizableEdges12;
		this.settingsButton.Size = new System.Drawing.Size(36, 36);
		this.settingsButton.TabIndex = 410;
		this.settingsButton.Click += new System.EventHandler(this.settingsButton_Click);
		this.settingsButton.MouseHover += new System.EventHandler(this.settingsButton_MouseHover);
		this.homeStatusPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.homeStatusPanel.Controls.Add(this.homeStatusLabel);
		this.homeStatusPanel.Location = new System.Drawing.Point(14, 443);
		this.homeStatusPanel.Name = "homeStatusPanel";
		this.homeStatusPanel.Size = new System.Drawing.Size(566, 36);
		this.homeStatusPanel.TabIndex = 412;
		this.homeStatusPanel.Visible = false;
		this.homeStatusLabel.AutoSize = true;
		this.homeStatusLabel.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.homeStatusLabel.ForeColor = System.Drawing.Color.White;
		this.homeStatusLabel.Location = new System.Drawing.Point(156, 11);
		this.homeStatusLabel.Name = "homeStatusLabel";
		this.homeStatusLabel.Size = new System.Drawing.Size(292, 17);
		this.homeStatusLabel.TabIndex = 0;
		this.homeStatusLabel.Text = "Locating Your Fortnite Builds... (please wait)";
		this.homeStatusLabel.Visible = false;
		this.clientPassword_Textbox.BorderThickness = 0;
		this.clientPassword_Textbox.CustomizableEdges = customizableEdges13;
		this.clientPassword_Textbox.DefaultText = "";
		this.clientPassword_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.clientPassword_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(4, 4, 4);
		this.clientPassword_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.clientPassword_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.clientPassword_Textbox.Enabled = false;
		this.clientPassword_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.clientPassword_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.clientPassword_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.clientPassword_Textbox.ForeColor = System.Drawing.Color.White;
		this.clientPassword_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.clientPassword_Textbox.Location = new System.Drawing.Point(14, 228);
		this.clientPassword_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.clientPassword_Textbox.Name = "clientPassword_Textbox";
		this.clientPassword_Textbox.PasswordChar = '*';
		this.clientPassword_Textbox.PlaceholderText = "not needed for singleplayer";
		this.clientPassword_Textbox.SelectedText = "";
		this.clientPassword_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges14;
		this.clientPassword_Textbox.Size = new System.Drawing.Size(524, 36);
		this.clientPassword_Textbox.TabIndex = 11;
		this.clientPassword_Textbox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.clientPassword_Textbox_MouseDown);
		this.passwordHeader_Label.AutoSize = true;
		this.passwordHeader_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Point);
		this.passwordHeader_Label.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.passwordHeader_Label.Location = new System.Drawing.Point(14, 206);
		this.passwordHeader_Label.Name = "passwordHeader_Label";
		this.passwordHeader_Label.Size = new System.Drawing.Size(175, 19);
		this.passwordHeader_Label.TabIndex = 413;
		this.passwordHeader_Label.Text = "Enter your password:";
		this.destinationList.BackColor = System.Drawing.Color.Transparent;
		this.destinationList.BorderThickness = 0;
		this.destinationList.CustomizableEdges = customizableEdges15;
		this.destinationList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.destinationList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.destinationList.DropDownWidth = 400;
		this.destinationList.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.destinationList.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.destinationList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.destinationList.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.destinationList.ForeColor = System.Drawing.Color.White;
		this.destinationList.IntegralHeight = false;
		this.destinationList.ItemHeight = 30;
		this.destinationList.Location = new System.Drawing.Point(14, 388);
		this.destinationList.MaxDropDownItems = 12;
		this.destinationList.Name = "destinationList";
		this.destinationList.ShadowDecoration.CustomizableEdges = customizableEdges16;
		this.destinationList.Size = new System.Drawing.Size(314, 36);
		this.destinationList.TabIndex = 13;
		this.destinationList.DropDown += new System.EventHandler(this.destinationList_DropDown);
		this.destinationList.SelectedIndexChanged += new System.EventHandler(this.destinationList_SelectedIndexChanged);
		this.destinationList.DropDownClosed += new System.EventHandler(this.destinationList_DropDownClosed);
		this.destinationList.MouseHover += new System.EventHandler(this.destinationList_MouseHover);
		this.showClientPassword_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.showClientPassword_Button.BackgroundImage = (System.Drawing.Image)resources.GetObject("showClientPassword_Button.BackgroundImage");
		this.showClientPassword_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.showClientPassword_Button.BorderColor = System.Drawing.Color.Transparent;
		this.showClientPassword_Button.CustomizableEdges = customizableEdges17;
		this.showClientPassword_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.showClientPassword_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.showClientPassword_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(4, 4, 4);
		this.showClientPassword_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.showClientPassword_Button.Enabled = false;
		this.showClientPassword_Button.FillColor = System.Drawing.Color.Transparent;
		this.showClientPassword_Button.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.showClientPassword_Button.ForeColor = System.Drawing.Color.White;
		this.showClientPassword_Button.Location = new System.Drawing.Point(544, 228);
		this.showClientPassword_Button.Name = "showClientPassword_Button";
		this.showClientPassword_Button.ShadowDecoration.CustomizableEdges = customizableEdges18;
		this.showClientPassword_Button.Size = new System.Drawing.Size(36, 36);
		this.showClientPassword_Button.TabIndex = 2;
		this.showClientPassword_Button.Click += new System.EventHandler(this.showClientPassword_Button_Click);
		this.showClientPassword_Button.MouseHover += new System.EventHandler(this.showClientPassword_Button_MouseHover);
		this.playButton.CustomizableEdges = customizableEdges19;
		this.playButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.playButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.playButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.playButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.playButton.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.playButton.Font = new System.Drawing.Font("Burbank Big Cd Bk", 36f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.playButton.ForeColor = System.Drawing.Color.Black;
		this.playButton.Location = new System.Drawing.Point(14, 485);
		this.playButton.Name = "playButton";
		this.playButton.ShadowDecoration.CustomizableEdges = customizableEdges20;
		this.playButton.Size = new System.Drawing.Size(566, 145);
		this.playButton.TabIndex = 500;
		this.playButton.TabStop = false;
		this.playButton.Text = "PLAY!";
		this.playButton.Click += new System.EventHandler(this.playButton_Click);
		this.matchmakingButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.matchmakingButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_Matchmaking;
		this.matchmakingButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.matchmakingButton.BorderColor = System.Drawing.Color.Transparent;
		this.matchmakingButton.CustomizableEdges = customizableEdges21;
		this.matchmakingButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.matchmakingButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.matchmakingButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.matchmakingButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.matchmakingButton.FillColor = System.Drawing.Color.Transparent;
		this.matchmakingButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.matchmakingButton.ForeColor = System.Drawing.Color.White;
		this.matchmakingButton.Location = new System.Drawing.Point(503, 12);
		this.matchmakingButton.Name = "matchmakingButton";
		this.matchmakingButton.ShadowDecoration.CustomizableEdges = customizableEdges22;
		this.matchmakingButton.Size = new System.Drawing.Size(36, 36);
		this.matchmakingButton.TabIndex = 1;
		this.matchmakingButton.Click += new System.EventHandler(this.matchmakingButton_Click);
		this.matchmakingButton.MouseHover += new System.EventHandler(this.matchmakingButton_MouseHover);
		this.gamemode_ComboBox.BackColor = System.Drawing.Color.Transparent;
		this.gamemode_ComboBox.BorderThickness = 0;
		this.gamemode_ComboBox.CustomizableEdges = customizableEdges23;
		this.gamemode_ComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.gamemode_ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.gamemode_ComboBox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.gamemode_ComboBox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.gamemode_ComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.gamemode_ComboBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.gamemode_ComboBox.ForeColor = System.Drawing.Color.White;
		this.gamemode_ComboBox.IntegralHeight = false;
		this.gamemode_ComboBox.ItemHeight = 30;
		this.gamemode_ComboBox.Items.AddRange(new object[2] { "Singleplayer", "Multiplayer" });
		this.gamemode_ComboBox.Location = new System.Drawing.Point(14, 308);
		this.gamemode_ComboBox.MaxDropDownItems = 3;
		this.gamemode_ComboBox.Name = "gamemode_ComboBox";
		this.gamemode_ComboBox.ShadowDecoration.CustomizableEdges = customizableEdges24;
		this.gamemode_ComboBox.Size = new System.Drawing.Size(566, 36);
		this.gamemode_ComboBox.StartIndex = 0;
		this.gamemode_ComboBox.TabIndex = 12;
		this.gamemode_ComboBox.SelectedIndexChanged += new System.EventHandler(this.gamemode_ComboBox_SelectedIndexChanged);
		this.chooseAMode_Label.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.chooseAMode_Label.AutoSize = true;
		this.chooseAMode_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.chooseAMode_Label.ForeColor = System.Drawing.Color.White;
		this.chooseAMode_Label.Location = new System.Drawing.Point(0, 6);
		this.chooseAMode_Label.Margin = new System.Windows.Forms.Padding(0);
		this.chooseAMode_Label.Name = "chooseAMode_Label";
		this.chooseAMode_Label.Size = new System.Drawing.Size(135, 19);
		this.chooseAMode_Label.TabIndex = 421;
		this.chooseAMode_Label.Text = "Choose a mode:\r\n";
		this.openFolder_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.openFolder_Button.BackgroundImage = (System.Drawing.Image)resources.GetObject("openFolder_Button.BackgroundImage");
		this.openFolder_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.openFolder_Button.BorderColor = System.Drawing.Color.FromArgb(19, 19, 22);
		this.openFolder_Button.BorderRadius = 3;
		this.openFolder_Button.CustomBorderColor = System.Drawing.Color.White;
		this.openFolder_Button.CustomizableEdges = customizableEdges25;
		this.openFolder_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.openFolder_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.openFolder_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.openFolder_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.openFolder_Button.FillColor = System.Drawing.Color.Transparent;
		this.openFolder_Button.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.openFolder_Button.ForeColor = System.Drawing.Color.White;
		this.openFolder_Button.Location = new System.Drawing.Point(376, 388);
		this.openFolder_Button.Name = "openFolder_Button";
		this.openFolder_Button.ShadowDecoration.CustomizableEdges = customizableEdges26;
		this.openFolder_Button.Size = new System.Drawing.Size(36, 36);
		this.openFolder_Button.TabIndex = 422;
		this.openFolder_Button.TabStop = false;
		this.openFolder_Button.Click += new System.EventHandler(this.openFolder_Button_Click);
		this.openFolder_Button.MouseHover += new System.EventHandler(this.openFolder_Button_MouseHover);
		this.gamemode_Link.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.gamemode_Link.AutoSize = true;
		this.gamemode_Link.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.gamemode_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.gamemode_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.gamemode_Link.Location = new System.Drawing.Point(351, 4);
		this.gamemode_Link.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
		this.gamemode_Link.Name = "gamemode_Link";
		this.gamemode_Link.Size = new System.Drawing.Size(215, 18);
		this.gamemode_Link.TabIndex = 1008;
		this.gamemode_Link.TabStop = true;
		this.gamemode_Link.Text = "Manage singleplayer settings";
		this.gamemode_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.butterflyAccount_Link_LinkClicked);
		this.chooseAMode_TableLayoutPanel.ColumnCount = 2;
		this.chooseAMode_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.chooseAMode_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.chooseAMode_TableLayoutPanel.Controls.Add(this.chooseAMode_Label, 0, 0);
		this.chooseAMode_TableLayoutPanel.Controls.Add(this.gamemode_Link, 1, 0);
		this.chooseAMode_TableLayoutPanel.Location = new System.Drawing.Point(14, 280);
		this.chooseAMode_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.chooseAMode_TableLayoutPanel.Name = "chooseAMode_TableLayoutPanel";
		this.chooseAMode_TableLayoutPanel.RowCount = 1;
		this.chooseAMode_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.chooseAMode_TableLayoutPanel.Size = new System.Drawing.Size(566, 25);
		this.chooseAMode_TableLayoutPanel.TabIndex = 1009;
		this.tableLayoutPanel2.ColumnCount = 1;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tableLayoutPanel2.Controls.Add(this.rememberProHenis_Checkbox, 0, 0);
		this.tableLayoutPanel2.Location = new System.Drawing.Point(14, 456);
		this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 1;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel2.Size = new System.Drawing.Size(566, 26);
		this.tableLayoutPanel2.TabIndex = 1011;
		this.rememberProHenis_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.rememberProHenis_Checkbox.AutoSize = true;
		this.rememberProHenis_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.rememberProHenis_Checkbox.CheckedState.BorderRadius = 0;
		this.rememberProHenis_Checkbox.CheckedState.BorderThickness = 0;
		this.rememberProHenis_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.rememberProHenis_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.rememberProHenis_Checkbox.ForeColor = System.Drawing.Color.White;
		this.rememberProHenis_Checkbox.Location = new System.Drawing.Point(429, 1);
		this.rememberProHenis_Checkbox.Margin = new System.Windows.Forms.Padding(0);
		this.rememberProHenis_Checkbox.Name = "rememberProHenis_Checkbox";
		this.rememberProHenis_Checkbox.Size = new System.Drawing.Size(137, 23);
		this.rememberProHenis_Checkbox.TabIndex = 1010;
		this.rememberProHenis_Checkbox.Text = "Remember Me";
		this.rememberProHenis_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.rememberProHenis_Checkbox.UncheckedState.BorderRadius = 0;
		this.rememberProHenis_Checkbox.UncheckedState.BorderThickness = 0;
		this.rememberProHenis_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.rememberProHenis_Checkbox.Visible = false;
		this.prohenisPlayingBuild_Label.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.prohenisPlayingBuild_Label.AutoSize = true;
		this.prohenisPlayingBuild_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.prohenisPlayingBuild_Label.ForeColor = System.Drawing.Color.White;
		this.prohenisPlayingBuild_Label.Location = new System.Drawing.Point(438, 5);
		this.prohenisPlayingBuild_Label.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
		this.prohenisPlayingBuild_Label.Name = "prohenisPlayingBuild_Label";
		this.prohenisPlayingBuild_Label.Size = new System.Drawing.Size(128, 18);
		this.prohenisPlayingBuild_Label.TabIndex = 1015;
		this.prohenisPlayingBuild_Label.Text = "X.XX [123456789]";
		this.prohenisPlayingBuild_Label.Visible = false;
		this.prohenisServerStatus_Link.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.prohenisServerStatus_Link.AutoSize = true;
		this.prohenisServerStatus_Link.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.prohenisServerStatus_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.prohenisServerStatus_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.prohenisServerStatus_Link.Location = new System.Drawing.Point(299, 5);
		this.prohenisServerStatus_Link.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
		this.prohenisServerStatus_Link.Name = "prohenisServerStatus_Link";
		this.prohenisServerStatus_Link.Size = new System.Drawing.Size(139, 18);
		this.prohenisServerStatus_Link.TabIndex = 1015;
		this.prohenisServerStatus_Link.TabStop = true;
		this.prohenisServerStatus_Link.Text = "ProHenis Servers:";
		this.prohenisServerStatus_Link.Visible = false;
		this.prohenisServerStatus_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.version_Link_LinkClicked);
		this.buildInfo_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.buildInfo_Button.BackgroundImage = (System.Drawing.Image)resources.GetObject("buildInfo_Button.BackgroundImage");
		this.buildInfo_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.buildInfo_Button.BorderColor = System.Drawing.Color.Transparent;
		this.buildInfo_Button.CustomizableEdges = customizableEdges27;
		this.buildInfo_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.buildInfo_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.buildInfo_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.buildInfo_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.buildInfo_Button.FillColor = System.Drawing.Color.Transparent;
		this.buildInfo_Button.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.buildInfo_Button.ForeColor = System.Drawing.Color.White;
		this.buildInfo_Button.Location = new System.Drawing.Point(460, 388);
		this.buildInfo_Button.Name = "buildInfo_Button";
		this.buildInfo_Button.ShadowDecoration.CustomizableEdges = customizableEdges28;
		this.buildInfo_Button.Size = new System.Drawing.Size(36, 36);
		this.buildInfo_Button.TabIndex = 1012;
		this.buildInfo_Button.TabStop = false;
		this.buildInfo_Button.Click += new System.EventHandler(this.buildInfo_Button_Click);
		this.buildInfo_Button.MouseHover += new System.EventHandler(this.buildInfo_Button_MouseHover);
		this.tableLayoutPanel3.AutoSize = true;
		this.tableLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel3.ColumnCount = 1;
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel3.Controls.Add(this.welcomeToThe_Label, 0, 0);
		this.tableLayoutPanel3.Controls.Add(this.butterflyLauncherTitle_Label, 0, 1);
		this.tableLayoutPanel3.Controls.Add(this.madeByProHenis_Label, 0, 2);
		this.tableLayoutPanel3.Location = new System.Drawing.Point(167, 15);
		this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
		this.tableLayoutPanel3.Name = "tableLayoutPanel3";
		this.tableLayoutPanel3.RowCount = 3;
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.Size = new System.Drawing.Size(274, 83);
		this.tableLayoutPanel3.TabIndex = 1013;
		this.chooseAVersion_TableLayoutPanel.ColumnCount = 3;
		this.chooseAVersion_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.chooseAVersion_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.chooseAVersion_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.chooseAVersion_TableLayoutPanel.Controls.Add(this.prohenisPlayingBuild_Label, 2, 0);
		this.chooseAVersion_TableLayoutPanel.Controls.Add(this.prohenisServerStatus_Link, 1, 0);
		this.chooseAVersion_TableLayoutPanel.Controls.Add(this.chooseADestination_Label, 0, 0);
		this.chooseAVersion_TableLayoutPanel.Location = new System.Drawing.Point(14, 359);
		this.chooseAVersion_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.chooseAVersion_TableLayoutPanel.Name = "chooseAVersion_TableLayoutPanel";
		this.chooseAVersion_TableLayoutPanel.RowCount = 1;
		this.chooseAVersion_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.chooseAVersion_TableLayoutPanel.Size = new System.Drawing.Size(566, 26);
		this.chooseAVersion_TableLayoutPanel.TabIndex = 1014;
		this.faqButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.faqButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_FAQ;
		this.faqButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.faqButton.BorderColor = System.Drawing.Color.Transparent;
		this.faqButton.CustomizableEdges = customizableEdges29;
		this.faqButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.faqButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.faqButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.faqButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.faqButton.FillColor = System.Drawing.Color.Transparent;
		this.faqButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.faqButton.ForeColor = System.Drawing.Color.White;
		this.faqButton.Location = new System.Drawing.Point(461, 12);
		this.faqButton.Name = "faqButton";
		this.faqButton.ShadowDecoration.CustomizableEdges = customizableEdges30;
		this.faqButton.Size = new System.Drawing.Size(36, 36);
		this.faqButton.TabIndex = 1015;
		this.faqButton.Click += new System.EventHandler(this.faqButton_Click);
		this.faqButton.MouseHover += new System.EventHandler(this.faqButton_MouseHover);
		base.AcceptButton = this.showClientPassword_Button;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(594, 646);
		base.Controls.Add(this.homeStatusPanel);
		base.Controls.Add(this.tableLayoutPanel2);
		base.Controls.Add(this.faqButton);
		base.Controls.Add(this.chooseAVersion_TableLayoutPanel);
		base.Controls.Add(this.tableLayoutPanel3);
		base.Controls.Add(this.buildInfo_Button);
		base.Controls.Add(this.chooseAMode_TableLayoutPanel);
		base.Controls.Add(this.openFolder_Button);
		base.Controls.Add(this.gamemode_ComboBox);
		base.Controls.Add(this.matchmakingButton);
		base.Controls.Add(this.playButton);
		base.Controls.Add(this.showClientPassword_Button);
		base.Controls.Add(this.destinationList);
		base.Controls.Add(this.clientPassword_Textbox);
		base.Controls.Add(this.passwordHeader_Label);
		base.Controls.Add(this.settingsButton);
		base.Controls.Add(this.clearDestinationListButton);
		base.Controls.Add(this.removeDestinationListItemButton);
		base.Controls.Add(this.downloadBuildsButton);
		base.Controls.Add(this.browseButton);
		base.Controls.Add(this.clientUsername_Textbox);
		base.Controls.Add(this.versionLabel);
		base.Controls.Add(this.butterflyLauncherLogo);
		base.Controls.Add(this.usernameHeader_Label);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Home";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Butterfly Launcher";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.butterflyLauncherClosing);
		base.Load += new System.EventHandler(this.Home_Load);
		((System.ComponentModel.ISupportInitialize)this.butterflyLauncherLogo).EndInit();
		this.homeStatusPanel.ResumeLayout(false);
		this.homeStatusPanel.PerformLayout();
		this.chooseAMode_TableLayoutPanel.ResumeLayout(false);
		this.chooseAMode_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		this.tableLayoutPanel3.ResumeLayout(false);
		this.tableLayoutPanel3.PerformLayout();
		this.chooseAVersion_TableLayoutPanel.ResumeLayout(false);
		this.chooseAVersion_TableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
