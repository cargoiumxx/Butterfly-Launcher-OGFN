using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ButterflyLauncher.Properties;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;

namespace ButterflyLauncher;

public class MatchmakingForm : Form
{
	private static class Gdi32
	{
		[DllImport("gdi32.dll")]
		public static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
	}

	public static string serverDLLPath = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ServerDLLPath")?.ToString() ?? "";

	public static string projectrebootDLLPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "projectreboot.dll");

	public static string serverHostUsername = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ServerHostUsername")?.ToString() ?? "";

	public static string serverHostPassword = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ServerHostPassword")?.ToString() ?? "";

	public static string backendHostURL = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_BackendURL")?.ToString() ?? "127.0.0.1";

	public static string backendHostPort = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_BackendPort")?.ToString() ?? "3551";

	public static string matchmakingHostIP = null;

	public static string matchmakingHostPort = null;

	private Home home_form;

	private ManageProcesses manage_processes;

	private ManageDependencies manage_dependencies;

	public static Thread FortniteServerThread;

	public static bool fnCheckServer = true;

	private ToolTip toolTip = new ToolTip();

	private PrivateFontCollection customFonts;

	public static string serverBuild;

	public static string serverDLL;

	public static string serverType;

	public static string serverName;

	public static string serverPort;

	public static string serverRestartGamemode;

	public static string serverRestartPlayersRequired;

	public static bool serverRestartInfiniteMaterials;

	public static bool serverRestartInfiniteAmmo;

	public static bool thisServerDiscoverable;

	private IContainer components = null;

	private Guna2Button showServerPassword_Button;

	public Guna2TextBox serverHostPassword_Textbox;

	private PictureBox ServerType_InfoPic;

	private PictureBox GameServerDLL_InfoPic;

	private PictureBox ServerHostCredentials_InfoPic;

	public Guna2TextBox serverHostUsername_Textbox;

	private Guna2Button gameserver_browseButton;

	private Label enterServerCredentials_Label;

	private Label host_serverStep3;

	private Label matchmakingHostIPLabel;

	private Label matchmakingHostPortLabel;

	private Label host_serverStep1;

	private Label JoinAServer_Label;

	private Label host_serverStep2;

	private Label host_serverStep5;

	public Label serverStatusLabel;

	private Guna2Button saveMatchmakingSettings_Button;

	private Label backendURLPort_Label;

	private Label backendURLHost_Label;

	public Guna2TextBox backendURLPort_Textbox;

	public Guna2TextBox backendURLHost_Textbox;

	private Label CustomBackend_Header_Label;

	public Guna2TextBox matchmakingHostIPText;

	public Guna2TextBox matchmakingHostPortText;

	public Guna2ComboBox serverDestinationList;

	public Guna2TextBox game_serverDLL;

	private Guna2Button resetBackendSettings_Button;

	private Guna2Button resetMatchmakingSettings_Button;

	private Panel panel1;

	public Panel serverStatus_Panel;

	public Guna2ComboBox serverTypeList;

	private TableLayoutPanel GameServer_TableLayoutPanel;

	private TableLayoutPanel tableLayoutPanel5;

	private TableLayoutPanel tableLayoutPanel6;

	private TableLayoutPanel serverDetails_TableLayoutPanel;

	private Label serverName_Label;

	private Guna2CheckBox discoverable_Checkbox;

	private Label serverWarning_Label;

	private TableLayoutPanel serverBrowser_TableLayoutPanel;

	private TableLayoutPanel tableLayoutPanel8;

	private PictureBox Discoverability_InfoPic;

	private TableLayoutPanel tableLayoutPanel9;

	private Label serverPort_Label;

	private PictureBox DiscoverabilityServerPort_InfoPic;

	public Guna2TextBox serverName_Textbox;

	public Guna2TextBox serverPort_Textbox;

	private LinkLabel seeServerList_Link;

	private Guna2CheckBox autoRestartServer_Checkbox;

	public Guna2Button startServer;

	private Panel Matchmaking_Header_Panel;

	private Label label1;

	private Label Matchmaking_Header_Label;

	private TableLayoutPanel autoRestartSettings_TableLayoutPanel;

	private TableLayoutPanel tableLayoutPanel2;

	private Label label5;

	private TableLayoutPanel tableLayoutPanel3;

	public Guna2ComboBox numPlayersRequired_Combobox;

	private Label label4;

	public Guna2ComboBox autoRestart_Gamemode_Combobox;

	private Label label6;

	private TableLayoutPanel manualUpdateServer_TabelLayoutPanel;

	private TableLayoutPanel tableLayoutPanel7;

	private Guna2CheckBox autoRestart_InfiniteAmmo_Checkbox;

	private Guna2CheckBox autoRestart_InfiniteMaterials_Checkbox;

	private Label label2;

	private Label label8;

	private Label label9;

	private TableLayoutPanel tableLayoutPanel11;

	public Guna2ComboBox manual_Gamemode_Combobox;

	private Label label10;

	public Guna2ComboBox manual_Status_Combobox;

	private Label label3;

	private Guna2Button updateManualServer_Button;

	private Label label11;

	private LinkLabel serverBrowserButterflyAccount_Link;

	private Panel butterflyServer_Stats_Panel;

	private Label butterflyServerStatsSoon_Label;

	private TableLayoutPanel allDiscoverableServerSettings_TableLayoutPanel;

	private Label label12;

	private Label label7;

	public Guna2TextBox butterflyPassword_Textbox;

	public Guna2TextBox butterflyUsername_Textbox;

	private Label label13;

	private Label label14;

	private TableLayoutPanel tableLayoutPanel4;

	private PictureBox CustomIP_InfoPic;

	private TableLayoutPanel tableLayoutPanel1;

	private Label label17;

	private PictureBox pictureBox1;

	private Guna2CheckBox butterflyUseCustomIP_Checkbox;

	public Guna2TextBox butterflyCustomIP_Textbox;

	private Guna2CheckBox autoRestart_Respawning_Checkbox;

	private Guna2CheckBox autoRestart_GliderRedeploy_Checkbox;

	private Label label18;

	private Label label19;

	public Guna2ComboBox autoRestart_AutoParachute_Combobox;

	public Guna2ComboBox autoRestart_Siphon_Combobox;

	private TableLayoutPanel tableLayoutPanel10;

	private PictureBox autoRestart_Parachute_InfoPic;

	private Panel panel2;

	private Label MultiplayerHeader_Label;

	private Label MultiplayerHeaderMessage_Label;

	private Panel panel3;

	private Label HostServerHeading_Label;

	private Label HostServerHeaderMessage_Label;

	private Guna2Button saveBackendSettings_Button;

	[DllImport("User32.dll")]
	public static extern uint GetDpiForSystem();

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	public MatchmakingForm()
	{
		InitializeComponent();
		home_form = (Home)Application.OpenForms["Home"];
		manage_dependencies = new ManageDependencies();
		manage_processes = new ManageProcesses();
		customFonts = new PrivateFontCollection();
		foreach (object item in home_form.destinationList.Items)
		{
			serverDestinationList.Items.Add(item);
		}
	}

	private async void MatchmakingForm_Load(object sender, EventArgs e)
	{
		Task.Run(() => manage_dependencies.CheckFiles());
		Task.Run(() => manage_dependencies.CheckLawin());
		Task.Run(() => manage_dependencies.CheckRegistry());
		serverDestinationList.ForeColor = Color.FromArgb(193, 200, 207);
		serverDestinationList.Items.Insert(0, "Select a version:");
		serverDestinationList.SelectedIndex = 0;
		serverTypeList.ForeColor = Color.FromArgb(193, 200, 207);
		serverTypeList.Items.Insert(0, "Select a server type:");
		serverTypeList.SelectedIndex = 0;
		AdjustObjectHeights();
		serverStatusLabel.Text = "Ready to start server!";
		serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
		butterflyServerStatsSoon_Label.Left = (butterflyServer_Stats_Panel.Width - butterflyServerStatsSoon_Label.Width) / 2;
		butterflyServerStatsSoon_Label.Top = (butterflyServer_Stats_Panel.Height - butterflyServerStatsSoon_Label.Height) / 2;
		byte[] fontData = Resources.Fortnite_Font;
		IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
		Marshal.Copy(fontData, 0, fontPtr, fontData.Length);
		uint dummy = 0u;
		Gdi32.AddFontMemResourceEx(fontPtr, (uint)fontData.Length, IntPtr.Zero, ref dummy);
		customFonts.AddMemoryFont(fontPtr, fontData.Length);
		Font fortnite14Font = new Font(customFonts.Families[0], 14f);
		Font fortnite24Font = new Font(customFonts.Families[0], 24f);
		startServer.Font = fortnite24Font;
		updateManualServer_Button.Font = fortnite14Font;
		LoadMatchmakingHostIP();
		LoadMatchmakingHostPort();
		backendURLHost_Textbox.Text = backendHostURL;
		backendURLPort_Textbox.Text = backendHostPort;
		if (!string.IsNullOrWhiteSpace(serverBuild))
		{
			serverDestinationList.SelectedItem = serverBuild;
		}
		if (File.Exists(serverDLLPath))
		{
			ManageProcesses.bUsingButterflyProjectReboot = await manage_dependencies.VerifyFileHash(serverDLLPath, ManageDependencies.projectrebootDLLHash);
			game_serverDLL.Text = Path.GetFileName(serverDLLPath);
		}
		else
		{
			serverDLLPath = ManageDependencies.projectrebootDLLPath;
			ManageProcesses.bUsingButterflyProjectReboot = await manage_dependencies.VerifyFileHash(serverDLLPath, ManageDependencies.projectrebootDLLHash);
			game_serverDLL.Text = Path.GetFileName(serverDLLPath);
		}
		if (ManageProcesses.bServerDiscoverable)
		{
			discoverable_Checkbox.Checked = true;
			if (ManageProcesses.bUseCustomIP)
			{
				butterflyUseCustomIP_Checkbox.Checked = true;
				butterflyCustomIP_Textbox.Text = ManageProcesses.serverCustomIP;
			}
			if (ManageProcesses.bUsingButterflyProjectReboot)
			{
				autoRestartServer_Checkbox.Enabled = true;
				if (ManageProcesses.bAutoRestartServer)
				{
					autoRestartServer_Checkbox.Checked = true;
					autoRestartSettings_TableLayoutPanel.Enabled = true;
					if (!string.IsNullOrWhiteSpace(serverRestartGamemode))
					{
						autoRestart_Gamemode_Combobox.SelectedItem = serverRestartGamemode;
					}
					if (!string.IsNullOrWhiteSpace(serverRestartPlayersRequired))
					{
						numPlayersRequired_Combobox.SelectedItem = serverRestartPlayersRequired;
					}
					if (ManageProcesses.bServerInfiniteMaterials)
					{
						autoRestart_InfiniteMaterials_Checkbox.Checked = true;
					}
					else
					{
						autoRestart_InfiniteMaterials_Checkbox.Checked = false;
					}
					if (ManageProcesses.bServerInfiniteAmmo)
					{
						autoRestart_InfiniteAmmo_Checkbox.Checked = true;
					}
					else
					{
						autoRestart_InfiniteAmmo_Checkbox.Checked = false;
					}
					if (ManageProcesses.bServerRedeploy)
					{
						autoRestart_GliderRedeploy_Checkbox.Checked = true;
					}
					if (ManageProcesses.bServerRespawning)
					{
						autoRestart_Respawning_Checkbox.Checked = true;
					}
				}
				else
				{
					autoRestartServer_Checkbox.Checked = false;
				}
			}
			else
			{
				autoRestartServer_Checkbox.Enabled = false;
			}
		}
		else
		{
			discoverable_Checkbox.Checked = false;
			autoRestartServer_Checkbox.Checked = false;
		}
		if (!string.IsNullOrWhiteSpace(serverType))
		{
			serverTypeList.SelectedItem = serverType;
		}
		serverHostUsername_Textbox.Text = serverHostUsername;
		serverHostPassword_Textbox.Text = serverHostPassword;
		serverName_Textbox.Text = serverName;
		serverPort_Textbox.Text = serverPort;
		if (ManageProcesses.bServerIsStarting)
		{
			startServer.Invoke((MethodInvoker)(() =>
			{
				startServer.Text = "PLEASE WAIT...";
				serverStatusLabel.Text = "Launching Server... (please wait)";
				serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
			}));
		}
		else if (ManageProcesses.bServerIsRestarting)
		{
			startServer.Invoke((MethodInvoker)(() =>
			{
				startServer.Text = "PLEASE WAIT...";
				serverStatusLabel.Text = "Restarting server in 10 seconds...";
				serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
			}));
		}
		FortniteServerThread = new Thread(CheckServer);
		fnCheckServer = true;
		FortniteServerThread.Start();
		seeServerList_Link.TabStop = false;
		serverBrowserButterflyAccount_Link.TabStop = false;
	}

	private void AdjustObjectHeights()
	{
		uint dpiForSystem = GetDpiForSystem();
		float num = (float)dpiForSystem / 96f;
		int num2 = (int)(30f * num);
		matchmakingHostIPText.Height = num2 + 4;
		matchmakingHostPortText.Height = num2 + 4;
		resetMatchmakingSettings_Button.Height = num2 + 4;
		saveMatchmakingSettings_Button.Height = num2 + 4;
		resetBackendSettings_Button.Height = num2 + 4;
		saveBackendSettings_Button.Height = num2 + 4;
		serverDestinationList.ItemHeight = num2 - 2;
		game_serverDLL.Height = num2 + 4;
		gameserver_browseButton.Height = num2 + 4;
		serverTypeList.ItemHeight = num2 - 2;
		serverHostUsername_Textbox.Height = num2 + 4;
		serverHostPassword_Textbox.Height = num2 + 4;
		showServerPassword_Button.Height = num2 + 4;
	}

	private void serverDestinationList_MouseHover(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		toolTip.SetToolTip(comboBox, comboBox.Text);
	}

	private void serverDestinationList_DropDown(object sender, EventArgs e)
	{
		if (startServer.Text == "PLEASE WAIT...")
		{
			return;
		}
		foreach (string item in serverDestinationList.Items.Cast<string>().ToList())
		{
			if (item == "Select a version:" || item == "Click here to download Fortnite builds!")
			{
				serverDestinationList.Items.Remove(item);
			}
		}
		if (serverDestinationList.Items.Count < 1)
		{
			serverDestinationList.Items.Insert(0, "Click here to download Fortnite builds!");
			serverDestinationList.ForeColor = Color.LightBlue;
		}
		else
		{
			serverDestinationList.ForeColor = Color.White;
			try
			{
				List<string> source = serverDestinationList.Items.Cast<string>().ToList();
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
				serverDestinationList.Items.Clear();
				ComboBox.ObjectCollection items = serverDestinationList.Items;
				object[] items2 = source.ToArray();
				items.AddRange(items2);
			}
			catch (Exception)
			{
				DialogResult dialogResult = MessageBox.Show("ERROR: A problem occured trying to sort your Fortnite builds\n\nWould you like to reset the drop-down list to fix the problem?", "ERROR", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					serverDestinationList.Items.Clear();
					serverDestinationList.ForeColor = Color.FromArgb(193, 200, 207);
					serverDestinationList.Items.Insert(0, "Select a version:");
					serverDestinationList.SelectedIndex = 0;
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
		fnCheckServer = false;
	}

	private void serverDestinationList_DropDownClosed(object sender, EventArgs e)
	{
		foreach (string item in serverDestinationList.Items.Cast<string>().ToList())
		{
			if (item == "Select a version:")
			{
				serverDestinationList.Items.Remove(item);
			}
		}
		if (serverDestinationList.SelectedItem == null)
		{
			serverDestinationList.ForeColor = Color.FromArgb(193, 200, 207);
			serverDestinationList.Items.Insert(0, "Select a version:");
			serverDestinationList.SelectedIndex = 0;
		}
		if (serverDestinationList.Text == "Select a version:")
		{
		}
		if (FortniteServerThread == null || FortniteServerThread.ThreadState == System.Threading.ThreadState.Stopped)
		{
			FortniteServerThread = new Thread(CheckServer);
			fnCheckServer = true;
			FortniteServerThread.Start();
		}
		else
		{
			fnCheckServer = true;
		}
	}

	private void serverDestinationList_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (serverDestinationList.Text == "Click here to download Fortnite builds!")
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
				Close();
				downloadBuildsForm = new DownloadBuildsForm();
				downloadBuildsForm.StartPosition = FormStartPosition.Manual;
				downloadBuildsForm.Location = new Point(Location.X + (Width - downloadBuildsForm.Width) / 2, Location.Y + (Height - downloadBuildsForm.Height) / 2);
				downloadBuildsForm.Show();
			}
			else
			{
				Close();
				downloadBuildsForm.BringToFront();
			}
		}
		else if (serverDestinationList.Text != "Select a version:")
		{
			serverDestinationList.ForeColor = Color.White;
		}
		else if (serverDestinationList.Text == "Select a version:")
		{
			serverDestinationList.ForeColor = Color.FromArgb(193, 200, 207);
		}
	}

	private void GameServerDLL_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(GameServerDLL_InfoPic, "This file is injected into the Fortnite server client\r\nin order to enable server functionality\r\n\nThe latest Project Reboot DLL is provided by default");
	}

	private async void gameserver_browseButton_Click(object sender, EventArgs e)
	{
		host_serverStep2.Focus();
		if (startServer.Text == "PLEASE WAIT...")
		{
			return;
		}
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "DLL Files (*.dll)|*.dll",
			InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher")
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			serverDLLPath = openFileDialog.FileName;
			game_serverDLL.Text = Path.GetFileName(serverDLLPath);
			RegistryKey butterflylauncher_ServerDLLPathKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
			butterflylauncher_ServerDLLPathKey.SetValue("ButterflyLauncher_ServerDLLPath", serverDLLPath);
			ManageDependencies manage_dependencies = new ManageDependencies();
			ManageProcesses.bUsingButterflyProjectReboot = await manage_dependencies.VerifyFileHash(serverDLLPath, ManageDependencies.projectrebootDLLHash);
			if (!ManageProcesses.bUsingButterflyProjectReboot)
			{
				autoRestartServer_Checkbox.Enabled = false;
			}
			else if (discoverable_Checkbox.Checked)
			{
				autoRestartServer_Checkbox.Enabled = true;
			}
		}
	}

	private void game_serverDLL_MouseDown(object sender, MouseEventArgs e)
	{
		host_serverStep2.Focus();
	}

	private void showServerPassword_Button_MouseHover(object sender, EventArgs e)
	{
		if (serverHostPassword_Textbox.PasswordChar == '*')
		{
			toolTip.SetToolTip(showServerPassword_Button, "Show Password");
		}
		else if (serverHostPassword_Textbox.PasswordChar == '\0')
		{
			toolTip.SetToolTip(showServerPassword_Button, "Hide Password");
		}
	}

	private void showServerPassword_Button_Click(object sender, EventArgs e)
	{
		enterServerCredentials_Label.Focus();
		if (serverHostPassword_Textbox.PasswordChar == '*')
		{
			showServerPassword_Button.BackgroundImage = Resources.ButterflyLauncher_HideIcon;
			serverHostPassword_Textbox.PasswordChar = '\0';
		}
		else if (serverHostPassword_Textbox.PasswordChar == '\0')
		{
			showServerPassword_Button.BackgroundImage = Resources.ButterflyLauncher_ShowIcon;
			serverHostPassword_Textbox.PasswordChar = '*';
		}
	}

	private void ServerType_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(ServerType_InfoPic, "A 'Game Server' will launch a Fortnite server client just like a normal Fortnite game instance\r\nA 'Headless Game Server' will launch a Fortnite server client with no graphical user interface.\r\nThis will result in significantly better performance, especially if you're hosting a game server & playing on the same computer");
	}

	private void serverTypeList_DropDown(object sender, EventArgs e)
	{
		serverTypeList.Items.Remove("Select a server type:");
		serverTypeList.ForeColor = Color.White;
	}

	private void serverTypeList_DropDownClosed(object sender, EventArgs e)
	{
		if (serverTypeList.SelectedItem == null)
		{
			serverTypeList.ForeColor = Color.FromArgb(193, 200, 207);
			serverTypeList.Items.Insert(0, "Select a server type:");
			serverTypeList.SelectedIndex = 0;
		}
		if (!(serverTypeList.Text == "Select a server type:"))
		{
		}
	}

	private void ServerHostCredentials_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(ServerHostCredentials_InfoPic, "If connecting to a backend that requires credentials, enter the username & password for the server host\r\nDefault server host username is 'ButterflyHost'\r\nDefault server host password is 'butterflylauncher'");
	}

	private void serverHostUsername_Textbox_Leave(object sender, EventArgs e)
	{
		serverHostUsername_Textbox.SelectionStart = 0;
	}

	private void serverHostPassword_Textbox_Leave(object sender, EventArgs e)
	{
		serverHostPassword_Textbox.SelectionStart = 0;
	}

	public void LoadMatchmakingHostIP()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "Config", "config.ini");
		if (File.Exists(path))
		{
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].StartsWith("hostip="))
				{
					matchmakingHostIPText.Text = array[i].Split('=')[1];
					matchmakingHostIP = matchmakingHostIPText.Text;
					break;
				}
			}
		}
		else
		{
			matchmakingHostIPText.Text = "ERROR: Try resetting";
		}
	}

	public void LoadMatchmakingHostPort()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "Config", "config.ini");
		if (File.Exists(path))
		{
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].StartsWith("hostport="))
				{
					matchmakingHostPortText.Text = array[i].Split('=')[1];
					matchmakingHostPort = matchmakingHostPortText.Text;
					break;
				}
			}
		}
		else
		{
			matchmakingHostPortText.Text = "ERROR: try resetting";
		}
	}

	private void resetMatchmakingSettings_Button_Click(object sender, EventArgs e)
	{
		JoinAServer_Label.Focus();
		resetMatchmakingSettings();
	}

	private void saveMatchmakingSettings_Button_Click(object sender, EventArgs e)
	{
		JoinAServer_Label.Focus();
		saveMatchmakingSettings();
		MessageBox.Show("Successfully Saved Matchmaking Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void resetBackendSettings_Button_Click(object sender, EventArgs e)
	{
		CustomBackend_Header_Label.Focus();
		resetBackendSettings();
	}

	private void saveBackendSettings_Button_Click(object sender, EventArgs e)
	{
		CustomBackend_Header_Label.Focus();
		saveBackendSettings();
		backendHostURL = backendURLHost_Textbox.Text;
		backendHostPort = backendURLPort_Textbox.Text;
		MessageBox.Show("Successfully Saved Backend Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	public void saveMatchmakingSettings()
	{
		string text = matchmakingHostIPText.Text;
		string text2 = matchmakingHostPortText.Text;
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "Config", "config.ini");
		if (!int.TryParse(matchmakingHostPortText.Text, out var _))
		{
			MessageBox.Show("ERROR: The Backend Host Port must be a number", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (!File.Exists(path))
		{
			MessageBox.Show("ERROR: Backend files could not be found.\nPlease try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			manage_dependencies.CheckLawin();
			return;
		}
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].StartsWith("hostip="))
			{
				array[i] = "hostip=" + text;
				break;
			}
			if (array[i].StartsWith("hostport="))
			{
				array[i] = "hostport=" + text2;
				break;
			}
		}
		File.WriteAllLines(path, array);
	}

	public void saveBackendSettings()
	{
		backendHostURL = backendURLHost_Textbox.Text;
		backendHostPort = backendURLPort_Textbox.Text;
		if (!int.TryParse(backendHostPort, out var _))
		{
			MessageBox.Show("ERROR: The Backend Host Port must be a number", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey.SetValue("ButterflyLauncher_BackendURL", backendHostURL);
		RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey2.SetValue("ButterflyLauncher_BackendPort", backendHostPort);
	}

	public void resetMatchmakingSettings()
	{
		matchmakingHostIPText.Text = "127.0.0.1";
		matchmakingHostPortText.Text = "7777";
		saveMatchmakingSettings();
		MessageBox.Show("Successfully Reset Matchmaking Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	public void resetBackendSettings()
	{
		backendHostURL = "127.0.0.1";
		backendHostPort = "3551";
		backendURLHost_Textbox.Text = backendHostURL;
		backendURLPort_Textbox.Text = backendHostPort;
		saveBackendSettings();
		MessageBox.Show("Successfully Reset Backend Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private async void startServer_Click(object sender, EventArgs e)
	{
		host_serverStep5.Focus();
		if (startServer.Text == "STOP SERVER")
		{
			if (ManageProcesses.fortniteServerID == -1)
			{
				if (!serverStatusLabel.IsHandleCreated)
				{
					return;
				}
				serverStatusLabel.BeginInvoke(async () =>
				{
					serverStatusLabel.Text = "Ready to start server!";
					serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
					startServer.Text = "START SERVER";
					discoverable_Checkbox.Enabled = true;
					serverDestinationList.Enabled = true;
					if (serverDestinationList.Text != "Select a version:")
					{
						serverDestinationList.ForeColor = Color.White;
					}
					if (serverTypeList.Text != "Select a server type:")
					{
						serverTypeList.ForeColor = Color.White;
					}
					game_serverDLL.Enabled = true;
					gameserver_browseButton.Enabled = true;
					serverTypeList.Enabled = true;
					serverHostUsername_Textbox.Enabled = true;
					serverHostPassword_Textbox.Enabled = true;
					showServerPassword_Button.Enabled = true;
					ManageProcesses.bServerIsStarting = false;
					ManageProcesses.bServerWasStarted = false;
				});
			}
			else
			{
				manage_processes.KillProcess(ManageProcesses.fortniteServerID);
			}
		}
		else
		{
			if (startServer.Text == "PLEASE WAIT...")
			{
				return;
			}
			if (startServer.Text == "DISMISS")
			{
				if (serverStatusLabel.IsHandleCreated)
				{
					serverStatusLabel.BeginInvoke(async () =>
					{
						serverStatusLabel.Text = "Ready to start server!";
						serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
						startServer.Text = "START SERVER";
					});
				}
			}
			else
			{
				if (!(startServer.Text == "START SERVER") || ManageProcesses.bServerIsStarting || ManageProcesses.bServerWasStarted)
				{
					return;
				}
				SettingsForm settings_form = new SettingsForm();
				if (discoverable_Checkbox.Checked)
				{
					if (string.IsNullOrWhiteSpace(butterflyUsername_Textbox.Text) || string.IsNullOrWhiteSpace(butterflyPassword_Textbox.Text))
					{
						MessageBox.Show("ERROR: You must login to your Butterfly account in order to make your server discoverable.\n\nPlease enter your Butterfly account credentials & try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					RegistryKey butterflylauncher_prohenisUsernameKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
					butterflylauncher_prohenisUsernameKey.SetValue("ButterflyLauncher_ProHenisServerUsername", butterflyUsername_Textbox.Text);
					ManageProcesses.serverButterflyUsername = butterflyUsername_Textbox.Text;
					RegistryKey butterflylauncher_prohenisPasswordKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
					butterflylauncher_prohenisPasswordKey.SetValue("ButterflyLauncher_ProHenisServerPassword", butterflyPassword_Textbox.Text);
					ManageProcesses.serverButterflyPassword = butterflyPassword_Textbox.Text;
					if (string.IsNullOrWhiteSpace(serverName_Textbox.Text))
					{
						MessageBox.Show("ERROR: Please enter a name for your discoverable server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (butterflyUseCustomIP_Checkbox.Checked && string.IsNullOrWhiteSpace(butterflyCustomIP_Textbox.Text))
					{
						MessageBox.Show("ERROR: Please set the IP address for your server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (string.IsNullOrWhiteSpace(serverPort_Textbox.Text) || !int.TryParse(serverPort_Textbox.Text, out var _))
					{
						MessageBox.Show("ERROR: Please enter a valid port number that your game server DLL uses", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
				}
				if (serverHostUsername_Textbox.Text == null || serverHostUsername_Textbox.Text == "")
				{
					serverHostUsername = "ButterflyHost@butterflylauncher.gg";
				}
				else
				{
					serverHostUsername = serverHostUsername_Textbox.Text;
				}
				if (serverHostPassword_Textbox.Text == null || serverHostPassword_Textbox.Text == "")
				{
					serverHostPassword = "butterflylauncher";
				}
				else
				{
					serverHostPassword = serverHostPassword_Textbox.Text;
				}
				SettingsForm.ServerArgs = settings_form.ServerArgs_TextBox.Text;
				RegistryKey butterflylauncher_serverHostUsernameKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
				butterflylauncher_serverHostUsernameKey.SetValue("ButterflyLauncher_ServerHostUsername", serverHostUsername_Textbox.Text);
				RegistryKey butterflylauncher_serverHostPasswordKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
				butterflylauncher_serverHostPasswordKey.SetValue("ButterflyLauncher_ServerHostPassword", serverHostPassword_Textbox.Text);
				string fortPath = serverDestinationList.Text + "\\FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe";
				string FLauncherPath = serverDestinationList.Text + "\\FortniteGame\\Binaries\\Win64\\FortniteLauncher.exe";
				string EACPath = serverDestinationList.Text + "\\FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping_EAC.exe";
				string launchConsoleDLL = SettingsForm.ConsoleDLLPath;
				string launchBackendDLL = SettingsForm.BackendDLLPath;
				string launchAdditionalServerArguments = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_AdditionalServerArgs")?.ToString() ?? "";
				string headlessServerArgs = $"-AUTH_LOGIN={serverHostUsername} -AUTH_PASSWORD={serverHostPassword} -AUTH_TYPE=epic -epicapp=Fortnite -epicenv=Prod -epiclocale=en-us -epicportal -skippatchcheck -nobe -fromfl=eac -fltoken=3db3ba5dcbd2e16703f3978d -caldera=eyJhbGciOiJFUzI1NiIsInR5cCI6IkpXVCJ9.eyJhY2NvdW50X2lkIjoiYmU5ZGE1YzJmYmVhNDQwN2IyZjQwZWJhYWQ4NTlhZDQiLCJnZW5lcmF0ZWQiOjE2Mzg3MTcyNzgsImNhbGRlcmFHdWlkIjoiMzgxMGI4NjMtMmE2NS00NDU3LTliNTgtNGRhYjNiNDgyYTg2IiwiYWNQcm92aWRlciI6IkVhc3lBbnRpQ2hlYXQiLCJub3RlcyI6IiIsImZhbGxiYWNrIjpmYWxzZX0.VAWQB67RTxhiWOxx7DBjnzDnXyyEnX7OljJm-j2d88G_WgwQ9wrE6lwMEHZHjBd1ISJdUO1UVUqkfLdU5nofBQ -nosplash -nosound -nullrhi -useolditemcards {launchAdditionalServerArguments}";
				string normalServerArgs = $"-AUTH_LOGIN={serverHostUsername} -AUTH_PASSWORD={serverHostPassword} -AUTH_TYPE=epic -epicapp=Fortnite -epicenv=Prod -epiclocale=en-us -epicportal -skippatchcheck -nobe -fromfl=eac -fltoken=3db3ba5dcbd2e16703f3978d -caldera=eyJhbGciOiJFUzI1NiIsInR5cCI6IkpXVCJ9.eyJhY2NvdW50X2lkIjoiYmU5ZGE1YzJmYmVhNDQwN2IyZjQwZWJhYWQ4NTlhZDQiLCJnZW5lcmF0ZWQiOjE2Mzg3MTcyNzgsImNhbGRlcmFHdWlkIjoiMzgxMGI4NjMtMmE2NS00NDU3LTliNTgtNGRhYjNiNDgyYTg2IiwiYWNQcm92aWRlciI6IkVhc3lBbnRpQ2hlYXQiLCJub3RlcyI6IiIsImZhbGxiYWNrIjpmYWxzZX0.VAWQB67RTxhiWOxx7DBjnzDnXyyEnX7OljJm-j2d88G_WgwQ9wrE6lwMEHZHjBd1ISJdUO1UVUqkfLdU5nofBQ {launchAdditionalServerArguments}";
				if (string.IsNullOrWhiteSpace(serverDestinationList.Text) || serverDestinationList.Text == "Select a version:")
				{
					MessageBox.Show("ERROR: Please select a Fortnite version to host", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (string.IsNullOrWhiteSpace(game_serverDLL.Text))
				{
					MessageBox.Show("ERROR: Please choose a game server DLL", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!File.Exists(serverDLLPath))
				{
					MessageBox.Show("ERROR: The game server DLL could not be found. Please select a new game server DLL", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (string.IsNullOrWhiteSpace(serverTypeList.Text) || serverTypeList.Text == "Select a server type:")
				{
					MessageBox.Show("ERROR: Please choose a server type", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!File.Exists(launchConsoleDLL))
				{
					MessageBox.Show("ERROR: The console DLL (" + Path.GetFileName(launchConsoleDLL) + " cannot be found. Please go to settings & choose a console DLL file", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
					startServer.Text = "PLEASE WAIT...";
					ManageProcesses.bServerIsStarting = true;
					string serverArgs = "";
					if (serverTypeList.SelectedItem.ToString() == "Game Server")
					{
						serverType = "Game Server";
						serverArgs = normalServerArgs;
					}
					else if (serverTypeList.SelectedItem.ToString() == "Headless Game Server")
					{
						serverType = "Headless Game Server";
						serverArgs = headlessServerArgs;
					}
					serverBuild = serverDestinationList.Text;
					serverDLL = game_serverDLL.Text;
					serverName = serverName_Textbox.Text;
					serverPort = serverPort_Textbox.Text;
					serverRestartGamemode = autoRestart_Gamemode_Combobox.Text;
					serverRestartPlayersRequired = numPlayersRequired_Combobox.Text;
					serverRestartInfiniteMaterials = autoRestart_InfiniteMaterials_Checkbox.Checked;
					serverRestartInfiniteAmmo = autoRestart_InfiniteAmmo_Checkbox.Checked;
					thisServerDiscoverable = discoverable_Checkbox.Checked;
					ManageProcesses.serverCustomIP = butterflyCustomIP_Textbox.Text;
					bool bIsThisARestart = false;
					manage_processes.LaunchServer(fortPath, FLauncherPath, EACPath, serverArgs, serverTypeList.SelectedItem.ToString(), serverHostUsername, serverHostPassword, serverName, serverPort, thisServerDiscoverable, bIsThisARestart, serverStatus_Panel, serverStatusLabel, startServer);
				}
				else
				{
					MessageBox.Show("ERROR: Cannot find executables for launch. \n\nPlease make you selected a proper Fortnite build location. \n\nIf you continue seeing this error, try re-downloading the version you're trying to launch", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}
	}

	public void CheckServer()
	{
		while (fnCheckServer)
		{
			try
			{
				if (ManageProcesses.fortniteServerID != -1 && Process.GetProcessById(ManageProcesses.fortniteServerID) != null && !Process.GetProcessById(ManageProcesses.fortniteServerID).HasExited)
				{
					ManageProcesses.bServerWasStarted = true;
					startServer.Invoke((MethodInvoker)(() =>
					{
						startServer.Text = "STOP SERVER";
						serverStatusLabel.Text = "Launching Server... (please wait)";
						serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
						serverDestinationList.Text = serverBuild;
						game_serverDLL.Text = serverDLL;
						serverTypeList.Text = serverType;
						serverDestinationList.Enabled = false;
						game_serverDLL.Enabled = false;
						gameserver_browseButton.Enabled = false;
						serverTypeList.Enabled = false;
						serverHostUsername_Textbox.Enabled = false;
						serverHostPassword_Textbox.Enabled = false;
						showServerPassword_Button.Enabled = false;
						discoverable_Checkbox.Enabled = false;
						serverName_Textbox.Enabled = false;
						serverPort_Textbox.Enabled = false;
						butterflyUsername_Textbox.Enabled = false;
						butterflyPassword_Textbox.Enabled = false;
						butterflyUseCustomIP_Checkbox.Enabled = false;
						butterflyCustomIP_Textbox.Enabled = false;
						if (discoverable_Checkbox.Checked)
						{
							if (ManageProcesses.bUsingButterflyProjectReboot)
							{
								serverPort_Textbox.Text = "7777";
								serverPort_Textbox.Enabled = false;
								autoRestartServer_Checkbox.Enabled = true;
								if (autoRestartServer_Checkbox.Checked)
								{
									autoRestartSettings_TableLayoutPanel.Enabled = true;
								}
								else
								{
									autoRestart_Gamemode_Combobox.SelectedIndex = 0;
									numPlayersRequired_Combobox.SelectedIndex = 0;
									autoRestart_Siphon_Combobox.SelectedIndex = 0;
									autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
									autoRestart_InfiniteMaterials_Checkbox.Checked = false;
									autoRestart_InfiniteAmmo_Checkbox.Checked = false;
									autoRestart_GliderRedeploy_Checkbox.Checked = false;
									autoRestart_Respawning_Checkbox.Checked = false;
									autoRestartSettings_TableLayoutPanel.Enabled = false;
								}
							}
							else
							{
								autoRestartServer_Checkbox.Checked = false;
								autoRestartServer_Checkbox.Enabled = false;
								autoRestart_Gamemode_Combobox.SelectedIndex = 0;
								numPlayersRequired_Combobox.SelectedIndex = 0;
								autoRestart_Siphon_Combobox.SelectedIndex = 0;
								autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
								autoRestart_InfiniteMaterials_Checkbox.Checked = false;
								autoRestart_InfiniteAmmo_Checkbox.Checked = false;
								autoRestart_GliderRedeploy_Checkbox.Checked = false;
								autoRestart_Respawning_Checkbox.Checked = false;
								autoRestartSettings_TableLayoutPanel.Enabled = false;
							}
						}
						else
						{
							autoRestart_Gamemode_Combobox.SelectedIndex = 0;
							numPlayersRequired_Combobox.SelectedIndex = 0;
							autoRestart_Siphon_Combobox.SelectedIndex = 0;
							autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
							autoRestart_InfiniteMaterials_Checkbox.Checked = false;
							autoRestart_InfiniteAmmo_Checkbox.Checked = false;
							autoRestart_GliderRedeploy_Checkbox.Checked = false;
							autoRestart_Respawning_Checkbox.Checked = false;
							autoRestartSettings_TableLayoutPanel.Enabled = false;
						}
					}));
					if (ManageProcesses.bServerInjected)
					{
						serverStatusLabel.Invoke((MethodInvoker)(() =>
						{
							if (thisServerDiscoverable)
							{
								serverStatusLabel.Text = "Server is running and discoverable...";
								serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
								if (!ManageProcesses.bUsingButterflyProjectReboot)
								{
									manualUpdateServer_TabelLayoutPanel.Enabled = true;
								}
							}
							else
							{
								serverStatusLabel.Text = "Server is running...";
								serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
							}
						}));
					}
				}
				else
				{
					serverStatusLabel.Invoke((MethodInvoker)(() =>
					{
						serverDestinationList.Enabled = true;
						if (serverDestinationList.Text != "Select a version:")
						{
							serverDestinationList.ForeColor = Color.White;
						}
						game_serverDLL.Enabled = true;
						gameserver_browseButton.Enabled = true;
						serverTypeList.Enabled = true;
						if (serverTypeList.Text != "Select a server type:")
						{
							serverTypeList.ForeColor = Color.White;
						}
						serverHostUsername_Textbox.Enabled = true;
						serverHostPassword_Textbox.Enabled = true;
						showServerPassword_Button.Enabled = true;
						manualUpdateServer_TabelLayoutPanel.Enabled = false;
						ManageProcesses.fortniteServerID = -1;
						ManageProcesses.bServerInjected = false;
						if (ManageProcesses.bUsingButterflyProjectReboot)
						{
							discoverable_Checkbox.Enabled = true;
							serverPort_Textbox.Text = "7777";
							serverPort_Textbox.Enabled = false;
						}
						if (discoverable_Checkbox.Checked)
						{
							serverName_Textbox.Enabled = true;
							if (!ManageProcesses.bUsingButterflyProjectReboot)
							{
								serverPort_Textbox.Enabled = true;
							}
							butterflyUsername_Textbox.Enabled = true;
							butterflyPassword_Textbox.Enabled = true;
							butterflyUseCustomIP_Checkbox.Enabled = true;
							if (butterflyUseCustomIP_Checkbox.Checked)
							{
								butterflyCustomIP_Textbox.Enabled = true;
							}
							else
							{
								butterflyCustomIP_Textbox.Enabled = false;
							}
							if (ManageProcesses.bUsingButterflyProjectReboot)
							{
								autoRestartServer_Checkbox.Enabled = true;
								if (autoRestartServer_Checkbox.Checked)
								{
									autoRestartSettings_TableLayoutPanel.Enabled = true;
								}
								else
								{
									autoRestart_Gamemode_Combobox.SelectedIndex = 0;
									numPlayersRequired_Combobox.SelectedIndex = 0;
									autoRestart_Siphon_Combobox.SelectedIndex = 0;
									autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
									autoRestart_InfiniteMaterials_Checkbox.Checked = false;
									autoRestart_InfiniteAmmo_Checkbox.Checked = false;
									autoRestart_GliderRedeploy_Checkbox.Checked = false;
									autoRestart_Respawning_Checkbox.Checked = false;
									autoRestartSettings_TableLayoutPanel.Enabled = false;
								}
							}
							else
							{
								autoRestartServer_Checkbox.Checked = false;
								autoRestartServer_Checkbox.Enabled = false;
								autoRestart_Gamemode_Combobox.SelectedIndex = 0;
								numPlayersRequired_Combobox.SelectedIndex = 0;
								autoRestart_Siphon_Combobox.SelectedIndex = 0;
								autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
								autoRestart_InfiniteMaterials_Checkbox.Checked = false;
								autoRestart_InfiniteAmmo_Checkbox.Checked = false;
								autoRestart_GliderRedeploy_Checkbox.Checked = false;
								autoRestart_Respawning_Checkbox.Checked = false;
								autoRestartSettings_TableLayoutPanel.Enabled = false;
							}
						}
						else
						{
							autoRestart_Gamemode_Combobox.SelectedIndex = 0;
							numPlayersRequired_Combobox.SelectedIndex = 0;
							autoRestart_Siphon_Combobox.SelectedIndex = 0;
							autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
							autoRestart_InfiniteMaterials_Checkbox.Checked = false;
							autoRestart_InfiniteAmmo_Checkbox.Checked = false;
							autoRestart_GliderRedeploy_Checkbox.Checked = false;
							autoRestart_Respawning_Checkbox.Checked = false;
							autoRestartSettings_TableLayoutPanel.Enabled = false;
						}
					}));
					if (ManageProcesses.bServerWasStarted)
					{
						if (!ManageProcesses.bAutoRestartServer)
						{
							serverStatusLabel.Invoke((MethodInvoker)(() =>
							{
								serverStatusLabel.Text = "Server Stopped";
								serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
								startServer.Text = "DISMISS";
							}));
							ManageProcesses.fortniteServerID = -1;
							ManageProcesses.bServerInjected = false;
							ManageProcesses.bServerWasStarted = false;
						}
						else
						{
							serverStatusLabel.Invoke((MethodInvoker)(() =>
							{
								serverStatusLabel.Text = "Restarting server in 10 seconds...";
								serverStatusLabel.Left = (serverStatus_Panel.Width - serverStatusLabel.Width) / 2;
								startServer.Text = "PLEASE WAIT...";
							}));
							ManageProcesses.fortniteServerID = -1;
							ManageProcesses.bServerInjected = false;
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

	protected override void OnHandleCreated(EventArgs e)
	{
		if (DwmSetWindowAttribute(Handle, 19, new int[1] { 1 }, 4) != 0)
		{
			DwmSetWindowAttribute(Handle, 20, new int[1] { 1 }, 4);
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
		home_form.Location = new Point(Location.X - (home_form.Width - Width) / 2, Location.Y - (home_form.Height - Height) / 2);
		bool flag = false;
		ServerBrowserForm serverBrowserForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(ServerBrowserForm))
			{
				flag = true;
				serverBrowserForm = (ServerBrowserForm)openForm;
				break;
			}
		}
		if (flag)
		{
			serverBrowserForm.Location = new Point(Location.X - (serverBrowserForm.Width - Width) / 2, Location.Y - (serverBrowserForm.Height - Height) / 2);
		}
	}

	private void MatchmakingForm_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			e.Handled = true;
		}
	}

	private void MatchmakingForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		fnCheckServer = false;
		bool flag = false;
		ServerBrowserForm serverBrowserForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(ServerBrowserForm))
			{
				flag = true;
				serverBrowserForm = (ServerBrowserForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			home_form.BringToFront();
		}
		else
		{
			serverBrowserForm.BringToFront();
		}
	}

	private void serverTypeList_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (serverTypeList.Text != "Select a server type:")
		{
			serverTypeList.ForeColor = Color.White;
		}
		else if (serverTypeList.Text == "Select a server type:")
		{
			serverTypeList.ForeColor = Color.FromArgb(193, 200, 207);
		}
	}

	private void discoverable_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (discoverable_Checkbox.Checked)
		{
			ManageProcesses.bServerDiscoverable = true;
			serverName_Textbox.Enabled = true;
			butterflyUsername_Textbox.Enabled = true;
			butterflyPassword_Textbox.Enabled = true;
			butterflyUseCustomIP_Checkbox.Enabled = true;
			string name = "SOFTWARE\\ButterflyLauncher";
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name);
			if (registryKey != null)
			{
				string text = registryKey.GetValue("ButterflyLauncher_ProHenisServerUsername") as string;
				if (!string.IsNullOrEmpty(text))
				{
					butterflyUsername_Textbox.Text = text;
				}
				string text2 = registryKey.GetValue("ButterflyLauncher_ProHenisServerPassword") as string;
				if (!string.IsNullOrEmpty(text2))
				{
					butterflyPassword_Textbox.Text = text2;
				}
			}
		}
		else
		{
			ManageProcesses.bServerDiscoverable = false;
			serverName_Textbox.Text = "";
			serverName_Textbox.Enabled = false;
			serverPort_Textbox.Text = "";
			serverPort_Textbox.Enabled = false;
			butterflyUsername_Textbox.Enabled = false;
			butterflyPassword_Textbox.Enabled = false;
			butterflyUsername_Textbox.Text = "";
			butterflyPassword_Textbox.Text = "";
			butterflyUseCustomIP_Checkbox.Checked = false;
			butterflyUseCustomIP_Checkbox.Enabled = false;
			butterflyCustomIP_Textbox.Text = "";
			butterflyCustomIP_Textbox.Enabled = false;
			autoRestartServer_Checkbox.Checked = false;
			autoRestartServer_Checkbox.Enabled = false;
			autoRestart_Gamemode_Combobox.SelectedIndex = 0;
			numPlayersRequired_Combobox.SelectedIndex = 0;
			autoRestart_Siphon_Combobox.SelectedIndex = 0;
			autoRestart_AutoParachute_Combobox.SelectedIndex = 0;
			autoRestart_InfiniteMaterials_Checkbox.Checked = false;
			autoRestart_InfiniteAmmo_Checkbox.Checked = false;
			autoRestart_GliderRedeploy_Checkbox.Checked = false;
			autoRestart_Respawning_Checkbox.Checked = false;
			autoRestartSettings_TableLayoutPanel.Enabled = false;
		}
	}

	private void autoRestartServer_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (autoRestartServer_Checkbox.Checked)
		{
			ManageProcesses.bAutoRestartServer = true;
			return;
		}
		ManageProcesses.bAutoRestartServer = false;
		ManageProcesses.bServerIsRestarting = false;
	}

	private void Discoverability_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(Discoverability_InfoPic, "If you check this box, your server will be added to a list\r\nwith other publically available servers so anyone can join your game\r\n\r\nIMPORTANT: Check the FAQ section to learn how to port forward your game server");
	}

	private void DiscoverabilityServerPort_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(DiscoverabilityServerPort_InfoPic, "Enter the port that your game server DLL uses\r\n(Project Reboot DLL uses port 7777)");
	}

	private void serverBrowserButterflyAccount_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://discord.com/channels/243932738942533633/1109528363036594177",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private void seeServerList_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		bool flag = false;
		ServerBrowserForm serverBrowserForm = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.GetType() == typeof(ServerBrowserForm))
			{
				flag = true;
				serverBrowserForm = (ServerBrowserForm)openForm;
				break;
			}
		}
		if (!flag)
		{
			serverBrowserForm = new ServerBrowserForm();
			serverBrowserForm.StartPosition = FormStartPosition.Manual;
			int num = Location.X + (Width - serverBrowserForm.Width) / 2;
			int num2 = Location.Y + (Height - serverBrowserForm.Height) / 2;
			Screen screen = Screen.FromControl(this);
			if (num + serverBrowserForm.Width > screen.WorkingArea.Right)
			{
				num = screen.WorkingArea.Right - serverBrowserForm.Width;
			}
			if (num2 + serverBrowserForm.Height > screen.WorkingArea.Bottom)
			{
				num2 = screen.WorkingArea.Bottom - serverBrowserForm.Height;
			}
			if (num < screen.WorkingArea.Left)
			{
				num = screen.WorkingArea.Left;
			}
			if (num2 < screen.WorkingArea.Top)
			{
				num2 = screen.WorkingArea.Top;
			}
			Close();
			serverBrowserForm.Location = new Point(num, num2);
			serverBrowserForm.Show();
		}
		else
		{
			Close();
			serverBrowserForm.BringToFront();
		}
	}

	private void updateManualServer_Button_Click(object sender, EventArgs e)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		string path = Path.Combine(folderPath, "ButterflyLauncher", "Logs", "butterfly_serverStatus.json");
		string json = File.ReadAllText(path);
		JObject jObject = JObject.Parse(json);
		jObject["FORTNITE_SERVER_UPDATE"]["serverStatus"] = manual_Status_Combobox.Text;
		jObject["FORTNITE_SERVER_UPDATE"]["serverMode"] = manual_Gamemode_Combobox.Text;
		File.WriteAllText(path, jObject.ToString());
	}

	private void autoRestart_Gamemode_Combobox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ManageProcesses.userGamemode = autoRestart_Gamemode_Combobox.Text;
	}

	private void numPlayersRequired_Combobox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ManageProcesses.serverPlayersRequired = numPlayersRequired_Combobox.Text;
	}

	private void autoRestart_InfiniteBuilds_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (autoRestart_InfiniteMaterials_Checkbox.Checked)
		{
			ManageProcesses.bServerInfiniteMaterials = true;
		}
		else
		{
			ManageProcesses.bServerInfiniteMaterials = false;
		}
	}

	private void autoRestart_InfiniteAmmo_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (autoRestart_InfiniteAmmo_Checkbox.Checked)
		{
			ManageProcesses.bServerInfiniteAmmo = true;
		}
		else
		{
			ManageProcesses.bServerInfiniteAmmo = false;
		}
	}

	private void butterflyUseCustomIP_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (discoverable_Checkbox.Checked)
		{
			if (butterflyUseCustomIP_Checkbox.Checked)
			{
				butterflyCustomIP_Textbox.Enabled = true;
				ManageProcesses.bUseCustomIP = true;
			}
			else
			{
				butterflyCustomIP_Textbox.Text = "";
				butterflyCustomIP_Textbox.Enabled = false;
				ManageProcesses.bUseCustomIP = false;
			}
		}
	}

	private void CustomIP_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(CustomIP_InfoPic, "Check this box if you want to set the IP address for players to connect to your server\r\nUncheck this box if you want players to connect to your server using this device's public IP address\r\n\r\nThis can be useful for people using playit.gg or other tunneling services");
	}

	private void autoRestart_GliderRedeploy_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (autoRestart_GliderRedeploy_Checkbox.Checked)
		{
			ManageProcesses.bServerRedeploy = true;
		}
		else
		{
			ManageProcesses.bServerRedeploy = false;
		}
	}

	private void autoRestart_Respawning_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (autoRestart_Respawning_Checkbox.Checked)
		{
			ManageProcesses.bServerRespawning = true;
		}
		else
		{
			ManageProcesses.bServerRespawning = false;
		}
	}

	private void autoRestart_Siphon_Combobox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ManageProcesses.serverSiphon = autoRestart_Siphon_Combobox.Text;
	}

	private void autoRestart_AutoParachute_Combobox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ManageProcesses.serverParachute = autoRestart_AutoParachute_Combobox.Text;
	}

	private void autoRestart_Parachute_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(autoRestart_Parachute_InfoPic, "This is the distance above the ground that you're forced to pullout your parachute\r\n\r\n10,000 is the default Fortnite height value\r\n0 is the lowest allowed value, allowing you to glide all the way to the ground");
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
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges31 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges32 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges33 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges34 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges35 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges36 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges37 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges38 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges39 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges40 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges41 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges42 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges43 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges44 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges45 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges46 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges47 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges48 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges49 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges50 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges51 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges52 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges53 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges54 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.MatchmakingForm));
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges55 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges56 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
		this.startServer = new Guna.UI2.WinForms.Guna2Button();
		this.showServerPassword_Button = new Guna.UI2.WinForms.Guna2Button();
		this.serverHostPassword_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.ServerType_InfoPic = new System.Windows.Forms.PictureBox();
		this.GameServerDLL_InfoPic = new System.Windows.Forms.PictureBox();
		this.ServerHostCredentials_InfoPic = new System.Windows.Forms.PictureBox();
		this.game_serverDLL = new Guna.UI2.WinForms.Guna2TextBox();
		this.matchmakingHostIPText = new Guna.UI2.WinForms.Guna2TextBox();
		this.serverHostUsername_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.gameserver_browseButton = new Guna.UI2.WinForms.Guna2Button();
		this.serverDestinationList = new Guna.UI2.WinForms.Guna2ComboBox();
		this.matchmakingHostPortText = new Guna.UI2.WinForms.Guna2TextBox();
		this.enterServerCredentials_Label = new System.Windows.Forms.Label();
		this.host_serverStep3 = new System.Windows.Forms.Label();
		this.matchmakingHostIPLabel = new System.Windows.Forms.Label();
		this.matchmakingHostPortLabel = new System.Windows.Forms.Label();
		this.host_serverStep1 = new System.Windows.Forms.Label();
		this.JoinAServer_Label = new System.Windows.Forms.Label();
		this.host_serverStep2 = new System.Windows.Forms.Label();
		this.host_serverStep5 = new System.Windows.Forms.Label();
		this.serverStatus_Panel = new System.Windows.Forms.Panel();
		this.serverStatusLabel = new System.Windows.Forms.Label();
		this.serverTypeList = new Guna.UI2.WinForms.Guna2ComboBox();
		this.saveMatchmakingSettings_Button = new Guna.UI2.WinForms.Guna2Button();
		this.backendURLPort_Label = new System.Windows.Forms.Label();
		this.backendURLHost_Label = new System.Windows.Forms.Label();
		this.backendURLPort_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.backendURLHost_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.CustomBackend_Header_Label = new System.Windows.Forms.Label();
		this.resetBackendSettings_Button = new Guna.UI2.WinForms.Guna2Button();
		this.resetMatchmakingSettings_Button = new Guna.UI2.WinForms.Guna2Button();
		this.panel1 = new System.Windows.Forms.Panel();
		this.manualUpdateServer_TabelLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
		this.label8 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
		this.manual_Gamemode_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.label10 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.manual_Status_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.updateManualServer_Button = new Guna.UI2.WinForms.Guna2Button();
		this.autoRestartSettings_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.label9 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
		this.autoRestart_Parachute_InfoPic = new System.Windows.Forms.PictureBox();
		this.label19 = new System.Windows.Forms.Label();
		this.autoRestart_AutoParachute_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.autoRestart_Siphon_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.label18 = new System.Windows.Forms.Label();
		this.autoRestart_Respawning_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.autoRestart_GliderRedeploy_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.autoRestart_Gamemode_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.numPlayersRequired_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.label6 = new System.Windows.Forms.Label();
		this.autoRestart_InfiniteMaterials_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.autoRestart_InfiniteAmmo_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.serverBrowser_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.label11 = new System.Windows.Forms.Label();
		this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
		this.Discoverability_InfoPic = new System.Windows.Forms.PictureBox();
		this.discoverable_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.seeServerList_Link = new System.Windows.Forms.LinkLabel();
		this.serverBrowserButterflyAccount_Link = new System.Windows.Forms.LinkLabel();
		this.serverDetails_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.butterflyCustomIP_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
		this.CustomIP_InfoPic = new System.Windows.Forms.PictureBox();
		this.butterflyUseCustomIP_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.butterflyPassword_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
		this.serverPort_Label = new System.Windows.Forms.Label();
		this.DiscoverabilityServerPort_InfoPic = new System.Windows.Forms.PictureBox();
		this.serverPort_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.serverName_Label = new System.Windows.Forms.Label();
		this.serverName_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.butterflyUsername_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.serverWarning_Label = new System.Windows.Forms.Label();
		this.autoRestartServer_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.GameServer_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
		this.Matchmaking_Header_Panel = new System.Windows.Forms.Panel();
		this.label1 = new System.Windows.Forms.Label();
		this.Matchmaking_Header_Label = new System.Windows.Forms.Label();
		this.butterflyServer_Stats_Panel = new System.Windows.Forms.Panel();
		this.butterflyServerStatsSoon_Label = new System.Windows.Forms.Label();
		this.allDiscoverableServerSettings_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.label13 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.label17 = new System.Windows.Forms.Label();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.panel2 = new System.Windows.Forms.Panel();
		this.MultiplayerHeaderMessage_Label = new System.Windows.Forms.Label();
		this.MultiplayerHeader_Label = new System.Windows.Forms.Label();
		this.panel3 = new System.Windows.Forms.Panel();
		this.HostServerHeaderMessage_Label = new System.Windows.Forms.Label();
		this.HostServerHeading_Label = new System.Windows.Forms.Label();
		this.saveBackendSettings_Button = new Guna.UI2.WinForms.Guna2Button();
		((System.ComponentModel.ISupportInitialize)this.ServerType_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GameServerDLL_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ServerHostCredentials_InfoPic).BeginInit();
		this.serverStatus_Panel.SuspendLayout();
		this.manualUpdateServer_TabelLayoutPanel.SuspendLayout();
		this.tableLayoutPanel7.SuspendLayout();
		this.tableLayoutPanel11.SuspendLayout();
		this.autoRestartSettings_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		this.tableLayoutPanel3.SuspendLayout();
		this.tableLayoutPanel10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.autoRestart_Parachute_InfoPic).BeginInit();
		this.serverBrowser_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Discoverability_InfoPic).BeginInit();
		this.serverDetails_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.CustomIP_InfoPic).BeginInit();
		this.tableLayoutPanel9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DiscoverabilityServerPort_InfoPic).BeginInit();
		this.GameServer_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel5.SuspendLayout();
		this.tableLayoutPanel6.SuspendLayout();
		this.Matchmaking_Header_Panel.SuspendLayout();
		this.butterflyServer_Stats_Panel.SuspendLayout();
		this.allDiscoverableServerSettings_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		base.SuspendLayout();
		this.startServer.CustomizableEdges = customizableEdges;
		this.startServer.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.startServer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.startServer.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.startServer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.startServer.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.startServer.Font = new System.Drawing.Font("Burbank Big Cd Bk", 23.773584f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.startServer.ForeColor = System.Drawing.Color.Black;
		this.startServer.Location = new System.Drawing.Point(15, 724);
		this.startServer.Name = "startServer";
		this.startServer.ShadowDecoration.CustomizableEdges = customizableEdges2;
		this.startServer.Size = new System.Drawing.Size(432, 103);
		this.startServer.TabIndex = 42;
		this.startServer.Text = "START SERVER";
		this.startServer.Click += new System.EventHandler(this.startServer_Click);
		this.showServerPassword_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.showServerPassword_Button.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_ShowIcon;
		this.showServerPassword_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.showServerPassword_Button.CustomizableEdges = customizableEdges3;
		this.showServerPassword_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.showServerPassword_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.showServerPassword_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.showServerPassword_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.showServerPassword_Button.FillColor = System.Drawing.Color.Transparent;
		this.showServerPassword_Button.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.showServerPassword_Button.ForeColor = System.Drawing.Color.White;
		this.showServerPassword_Button.Location = new System.Drawing.Point(412, 641);
		this.showServerPassword_Button.Name = "showServerPassword_Button";
		this.showServerPassword_Button.ShadowDecoration.CustomizableEdges = customizableEdges4;
		this.showServerPassword_Button.Size = new System.Drawing.Size(35, 36);
		this.showServerPassword_Button.TabIndex = 1;
		this.showServerPassword_Button.TabStop = false;
		this.showServerPassword_Button.Click += new System.EventHandler(this.showServerPassword_Button_Click);
		this.showServerPassword_Button.MouseHover += new System.EventHandler(this.showServerPassword_Button_MouseHover);
		this.serverHostPassword_Textbox.BorderThickness = 0;
		this.serverHostPassword_Textbox.CustomizableEdges = customizableEdges5;
		this.serverHostPassword_Textbox.DefaultText = "";
		this.serverHostPassword_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.serverHostPassword_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverHostPassword_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverHostPassword_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverHostPassword_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverHostPassword_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverHostPassword_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverHostPassword_Textbox.ForeColor = System.Drawing.Color.White;
		this.serverHostPassword_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverHostPassword_Textbox.Location = new System.Drawing.Point(214, 641);
		this.serverHostPassword_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.serverHostPassword_Textbox.Name = "serverHostPassword_Textbox";
		this.serverHostPassword_Textbox.PasswordChar = '*';
		this.serverHostPassword_Textbox.PlaceholderText = "Server Password:";
		this.serverHostPassword_Textbox.SelectedText = "";
		this.serverHostPassword_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges6;
		this.serverHostPassword_Textbox.Size = new System.Drawing.Size(191, 36);
		this.serverHostPassword_Textbox.TabIndex = 31;
		this.serverHostPassword_Textbox.Leave += new System.EventHandler(this.serverHostPassword_Textbox_Leave);
		this.ServerType_InfoPic.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.ServerType_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.ServerType_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ServerType_InfoPic.Location = new System.Drawing.Point(181, 0);
		this.ServerType_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.ServerType_InfoPic.Name = "ServerType_InfoPic";
		this.ServerType_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.ServerType_InfoPic.TabIndex = 160;
		this.ServerType_InfoPic.TabStop = false;
		this.ServerType_InfoPic.MouseHover += new System.EventHandler(this.ServerType_InfoPic_MouseHover);
		this.GameServerDLL_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.GameServerDLL_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.GameServerDLL_InfoPic.Location = new System.Drawing.Point(239, 0);
		this.GameServerDLL_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.GameServerDLL_InfoPic.Name = "GameServerDLL_InfoPic";
		this.GameServerDLL_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.GameServerDLL_InfoPic.TabIndex = 159;
		this.GameServerDLL_InfoPic.TabStop = false;
		this.GameServerDLL_InfoPic.MouseHover += new System.EventHandler(this.GameServerDLL_InfoPic_MouseHover);
		this.ServerHostCredentials_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.ServerHostCredentials_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ServerHostCredentials_InfoPic.Location = new System.Drawing.Point(339, 0);
		this.ServerHostCredentials_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.ServerHostCredentials_InfoPic.Name = "ServerHostCredentials_InfoPic";
		this.ServerHostCredentials_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.ServerHostCredentials_InfoPic.TabIndex = 162;
		this.ServerHostCredentials_InfoPic.TabStop = false;
		this.ServerHostCredentials_InfoPic.MouseHover += new System.EventHandler(this.ServerHostCredentials_InfoPic_MouseHover);
		this.game_serverDLL.BorderThickness = 0;
		this.game_serverDLL.CustomizableEdges = customizableEdges7;
		this.game_serverDLL.DefaultText = "";
		this.game_serverDLL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.game_serverDLL.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.game_serverDLL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.game_serverDLL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.game_serverDLL.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.game_serverDLL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.game_serverDLL.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.game_serverDLL.ForeColor = System.Drawing.Color.White;
		this.game_serverDLL.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.game_serverDLL.Location = new System.Drawing.Point(15, 482);
		this.game_serverDLL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.game_serverDLL.Name = "game_serverDLL";
		this.game_serverDLL.PasswordChar = '\0';
		this.game_serverDLL.PlaceholderText = "Select a game server DLL file:";
		this.game_serverDLL.ReadOnly = true;
		this.game_serverDLL.SelectedText = "";
		this.game_serverDLL.ShadowDecoration.CustomizableEdges = customizableEdges8;
		this.game_serverDLL.Size = new System.Drawing.Size(390, 41);
		this.game_serverDLL.TabIndex = 1;
		this.game_serverDLL.TabStop = false;
		this.game_serverDLL.MouseDown += new System.Windows.Forms.MouseEventHandler(this.game_serverDLL_MouseDown);
		this.matchmakingHostIPText.BorderThickness = 0;
		this.matchmakingHostIPText.CustomizableEdges = customizableEdges9;
		this.matchmakingHostIPText.DefaultText = "";
		this.matchmakingHostIPText.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.matchmakingHostIPText.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.matchmakingHostIPText.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.matchmakingHostIPText.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.matchmakingHostIPText.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.matchmakingHostIPText.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.matchmakingHostIPText.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.matchmakingHostIPText.ForeColor = System.Drawing.Color.White;
		this.matchmakingHostIPText.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.matchmakingHostIPText.Location = new System.Drawing.Point(17, 115);
		this.matchmakingHostIPText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.matchmakingHostIPText.Name = "matchmakingHostIPText";
		this.matchmakingHostIPText.PasswordChar = '\0';
		this.matchmakingHostIPText.PlaceholderText = "";
		this.matchmakingHostIPText.SelectedText = "";
		this.matchmakingHostIPText.ShadowDecoration.CustomizableEdges = customizableEdges10;
		this.matchmakingHostIPText.Size = new System.Drawing.Size(430, 41);
		this.matchmakingHostIPText.TabIndex = 10;
		this.serverHostUsername_Textbox.BorderThickness = 0;
		this.serverHostUsername_Textbox.CustomizableEdges = customizableEdges11;
		this.serverHostUsername_Textbox.DefaultText = "";
		this.serverHostUsername_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.serverHostUsername_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverHostUsername_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverHostUsername_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverHostUsername_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverHostUsername_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverHostUsername_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverHostUsername_Textbox.ForeColor = System.Drawing.Color.White;
		this.serverHostUsername_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverHostUsername_Textbox.Location = new System.Drawing.Point(15, 641);
		this.serverHostUsername_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.serverHostUsername_Textbox.Name = "serverHostUsername_Textbox";
		this.serverHostUsername_Textbox.PasswordChar = '\0';
		this.serverHostUsername_Textbox.PlaceholderText = "Server Username:";
		this.serverHostUsername_Textbox.SelectedText = "";
		this.serverHostUsername_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges12;
		this.serverHostUsername_Textbox.Size = new System.Drawing.Size(191, 36);
		this.serverHostUsername_Textbox.TabIndex = 30;
		this.serverHostUsername_Textbox.Leave += new System.EventHandler(this.serverHostUsername_Textbox_Leave);
		this.gameserver_browseButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.gameserver_browseButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_BrowseIcon;
		this.gameserver_browseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.gameserver_browseButton.CustomizableEdges = customizableEdges13;
		this.gameserver_browseButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.gameserver_browseButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.gameserver_browseButton.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.gameserver_browseButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.gameserver_browseButton.FillColor = System.Drawing.Color.Transparent;
		this.gameserver_browseButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.gameserver_browseButton.ForeColor = System.Drawing.Color.White;
		this.gameserver_browseButton.Location = new System.Drawing.Point(412, 482);
		this.gameserver_browseButton.Name = "gameserver_browseButton";
		this.gameserver_browseButton.ShadowDecoration.CustomizableEdges = customizableEdges14;
		this.gameserver_browseButton.Size = new System.Drawing.Size(35, 41);
		this.gameserver_browseButton.TabIndex = 1;
		this.gameserver_browseButton.TabStop = false;
		this.gameserver_browseButton.Click += new System.EventHandler(this.gameserver_browseButton_Click);
		this.serverDestinationList.BackColor = System.Drawing.Color.Transparent;
		this.serverDestinationList.BorderThickness = 0;
		this.serverDestinationList.CustomizableEdges = customizableEdges15;
		this.serverDestinationList.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverDestinationList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverDestinationList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.serverDestinationList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.serverDestinationList.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverDestinationList.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverDestinationList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverDestinationList.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverDestinationList.ForeColor = System.Drawing.Color.White;
		this.serverDestinationList.IntegralHeight = false;
		this.serverDestinationList.ItemHeight = 30;
		this.serverDestinationList.Location = new System.Drawing.Point(15, 406);
		this.serverDestinationList.MaxDropDownItems = 12;
		this.serverDestinationList.Name = "serverDestinationList";
		this.serverDestinationList.ShadowDecoration.CustomizableEdges = customizableEdges16;
		this.serverDestinationList.Size = new System.Drawing.Size(432, 36);
		this.serverDestinationList.TabIndex = 1;
		this.serverDestinationList.TabStop = false;
		this.serverDestinationList.DropDown += new System.EventHandler(this.serverDestinationList_DropDown);
		this.serverDestinationList.SelectedIndexChanged += new System.EventHandler(this.serverDestinationList_SelectedIndexChanged);
		this.serverDestinationList.DropDownClosed += new System.EventHandler(this.serverDestinationList_DropDownClosed);
		this.serverDestinationList.MouseHover += new System.EventHandler(this.serverDestinationList_MouseHover);
		this.matchmakingHostPortText.BorderThickness = 0;
		this.matchmakingHostPortText.CustomizableEdges = customizableEdges17;
		this.matchmakingHostPortText.DefaultText = "";
		this.matchmakingHostPortText.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.matchmakingHostPortText.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.matchmakingHostPortText.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.matchmakingHostPortText.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.matchmakingHostPortText.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.matchmakingHostPortText.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.matchmakingHostPortText.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.matchmakingHostPortText.ForeColor = System.Drawing.Color.White;
		this.matchmakingHostPortText.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.matchmakingHostPortText.Location = new System.Drawing.Point(17, 190);
		this.matchmakingHostPortText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.matchmakingHostPortText.Name = "matchmakingHostPortText";
		this.matchmakingHostPortText.PasswordChar = '\0';
		this.matchmakingHostPortText.PlaceholderText = "";
		this.matchmakingHostPortText.SelectedText = "";
		this.matchmakingHostPortText.ShadowDecoration.CustomizableEdges = customizableEdges18;
		this.matchmakingHostPortText.Size = new System.Drawing.Size(430, 41);
		this.matchmakingHostPortText.TabIndex = 11;
		this.enterServerCredentials_Label.AutoSize = true;
		this.enterServerCredentials_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.enterServerCredentials_Label.ForeColor = System.Drawing.Color.White;
		this.enterServerCredentials_Label.Location = new System.Drawing.Point(0, 0);
		this.enterServerCredentials_Label.Margin = new System.Windows.Forms.Padding(0);
		this.enterServerCredentials_Label.Name = "enterServerCredentials_Label";
		this.enterServerCredentials_Label.Size = new System.Drawing.Size(339, 19);
		this.enterServerCredentials_Label.TabIndex = 161;
		this.enterServerCredentials_Label.Text = "4. Enter Server Credentials: (only if needed)";
		this.host_serverStep3.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.host_serverStep3.AutoSize = true;
		this.host_serverStep3.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.host_serverStep3.ForeColor = System.Drawing.Color.White;
		this.host_serverStep3.Location = new System.Drawing.Point(0, 0);
		this.host_serverStep3.Margin = new System.Windows.Forms.Padding(0);
		this.host_serverStep3.Name = "host_serverStep3";
		this.host_serverStep3.Size = new System.Drawing.Size(181, 19);
		this.host_serverStep3.TabIndex = 153;
		this.host_serverStep3.Text = "3. Choose server type:";
		this.matchmakingHostIPLabel.AutoSize = true;
		this.matchmakingHostIPLabel.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.matchmakingHostIPLabel.ForeColor = System.Drawing.Color.Transparent;
		this.matchmakingHostIPLabel.Location = new System.Drawing.Point(12, -445);
		this.matchmakingHostIPLabel.Name = "matchmakingHostIPLabel";
		this.matchmakingHostIPLabel.Size = new System.Drawing.Size(176, 19);
		this.matchmakingHostIPLabel.TabIndex = 999;
		this.matchmakingHostIPLabel.Text = "Matchmaking Host IP:";
		this.matchmakingHostPortLabel.AutoSize = true;
		this.matchmakingHostPortLabel.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.matchmakingHostPortLabel.ForeColor = System.Drawing.Color.White;
		this.matchmakingHostPortLabel.Location = new System.Drawing.Point(15, 168);
		this.matchmakingHostPortLabel.Name = "matchmakingHostPortLabel";
		this.matchmakingHostPortLabel.Size = new System.Drawing.Size(193, 19);
		this.matchmakingHostPortLabel.TabIndex = 999;
		this.matchmakingHostPortLabel.Text = "Matchmaking Host Port:";
		this.host_serverStep1.AutoSize = true;
		this.host_serverStep1.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.host_serverStep1.ForeColor = System.Drawing.Color.White;
		this.host_serverStep1.Location = new System.Drawing.Point(15, 384);
		this.host_serverStep1.Name = "host_serverStep1";
		this.host_serverStep1.Size = new System.Drawing.Size(223, 19);
		this.host_serverStep1.TabIndex = 145;
		this.host_serverStep1.Text = "1. Choose a version to host:\r\n";
		this.JoinAServer_Label.AutoSize = true;
		this.JoinAServer_Label.Font = new System.Drawing.Font("Arial", 18.33962f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.JoinAServer_Label.ForeColor = System.Drawing.Color.White;
		this.JoinAServer_Label.Location = new System.Drawing.Point(9, -485);
		this.JoinAServer_Label.Margin = new System.Windows.Forms.Padding(0);
		this.JoinAServer_Label.Name = "JoinAServer_Label";
		this.JoinAServer_Label.Size = new System.Drawing.Size(199, 32);
		this.JoinAServer_Label.TabIndex = 999;
		this.JoinAServer_Label.Text = "Matchmaking:";
		this.host_serverStep2.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.host_serverStep2.AutoSize = true;
		this.host_serverStep2.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.host_serverStep2.ForeColor = System.Drawing.Color.White;
		this.host_serverStep2.Location = new System.Drawing.Point(0, 0);
		this.host_serverStep2.Margin = new System.Windows.Forms.Padding(0);
		this.host_serverStep2.Name = "host_serverStep2";
		this.host_serverStep2.Size = new System.Drawing.Size(239, 19);
		this.host_serverStep2.TabIndex = 146;
		this.host_serverStep2.Text = "2. Choose a game server DLL:";
		this.host_serverStep5.AutoSize = true;
		this.host_serverStep5.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.host_serverStep5.ForeColor = System.Drawing.Color.White;
		this.host_serverStep5.Location = new System.Drawing.Point(14, 698);
		this.host_serverStep5.Name = "host_serverStep5";
		this.host_serverStep5.Size = new System.Drawing.Size(148, 19);
		this.host_serverStep5.TabIndex = 147;
		this.host_serverStep5.Text = "5. Start the server:";
		this.serverStatus_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverStatus_Panel.Controls.Add(this.serverStatusLabel);
		this.serverStatus_Panel.Location = new System.Drawing.Point(14, 833);
		this.serverStatus_Panel.Name = "serverStatus_Panel";
		this.serverStatus_Panel.Size = new System.Drawing.Size(433, 35);
		this.serverStatus_Panel.TabIndex = 999;
		this.serverStatusLabel.AutoSize = true;
		this.serverStatusLabel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverStatusLabel.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverStatusLabel.ForeColor = System.Drawing.Color.White;
		this.serverStatusLabel.Location = new System.Drawing.Point(139, 10);
		this.serverStatusLabel.Name = "serverStatusLabel";
		this.serverStatusLabel.Size = new System.Drawing.Size(149, 17);
		this.serverStatusLabel.TabIndex = 999;
		this.serverStatusLabel.Text = "Ready to start server!";
		this.serverTypeList.BackColor = System.Drawing.Color.Transparent;
		this.serverTypeList.BorderThickness = 0;
		this.serverTypeList.CustomizableEdges = customizableEdges19;
		this.serverTypeList.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverTypeList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverTypeList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.serverTypeList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.serverTypeList.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverTypeList.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverTypeList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverTypeList.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverTypeList.ForeColor = System.Drawing.Color.White;
		this.serverTypeList.ItemHeight = 30;
		this.serverTypeList.Items.AddRange(new object[2] { "Headless Game Server", "Game Server" });
		this.serverTypeList.Location = new System.Drawing.Point(16, 563);
		this.serverTypeList.Name = "serverTypeList";
		this.serverTypeList.ShadowDecoration.CustomizableEdges = customizableEdges20;
		this.serverTypeList.Size = new System.Drawing.Size(432, 36);
		this.serverTypeList.TabIndex = 1;
		this.serverTypeList.TabStop = false;
		this.serverTypeList.DropDown += new System.EventHandler(this.serverTypeList_DropDown);
		this.serverTypeList.SelectedIndexChanged += new System.EventHandler(this.serverTypeList_SelectedIndexChanged);
		this.serverTypeList.DropDownClosed += new System.EventHandler(this.serverTypeList_DropDownClosed);
		this.saveMatchmakingSettings_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.saveMatchmakingSettings_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.saveMatchmakingSettings_Button.CustomizableEdges = customizableEdges21;
		this.saveMatchmakingSettings_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.saveMatchmakingSettings_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.saveMatchmakingSettings_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.saveMatchmakingSettings_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.saveMatchmakingSettings_Button.FillColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.saveMatchmakingSettings_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.saveMatchmakingSettings_Button.ForeColor = System.Drawing.Color.White;
		this.saveMatchmakingSettings_Button.Location = new System.Drawing.Point(235, 245);
		this.saveMatchmakingSettings_Button.Name = "saveMatchmakingSettings_Button";
		this.saveMatchmakingSettings_Button.ShadowDecoration.CustomizableEdges = customizableEdges22;
		this.saveMatchmakingSettings_Button.Size = new System.Drawing.Size(212, 36);
		this.saveMatchmakingSettings_Button.TabIndex = 999;
		this.saveMatchmakingSettings_Button.TabStop = false;
		this.saveMatchmakingSettings_Button.Text = "Save Matchmaking";
		this.saveMatchmakingSettings_Button.Click += new System.EventHandler(this.saveMatchmakingSettings_Button_Click);
		this.backendURLPort_Label.AutoSize = true;
		this.backendURLPort_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.backendURLPort_Label.ForeColor = System.Drawing.Color.White;
		this.backendURLPort_Label.Location = new System.Drawing.Point(460, 168);
		this.backendURLPort_Label.Name = "backendURLPort_Label";
		this.backendURLPort_Label.Size = new System.Drawing.Size(159, 19);
		this.backendURLPort_Label.TabIndex = 192;
		this.backendURLPort_Label.Text = "Backend Host Port:";
		this.backendURLHost_Label.AutoSize = true;
		this.backendURLHost_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.backendURLHost_Label.ForeColor = System.Drawing.Color.White;
		this.backendURLHost_Label.Location = new System.Drawing.Point(414, -445);
		this.backendURLHost_Label.Name = "backendURLHost_Label";
		this.backendURLHost_Label.Size = new System.Drawing.Size(142, 19);
		this.backendURLHost_Label.TabIndex = 191;
		this.backendURLHost_Label.Text = "Backend Host IP:";
		this.backendURLPort_Textbox.BorderThickness = 0;
		this.backendURLPort_Textbox.CustomizableEdges = customizableEdges23;
		this.backendURLPort_Textbox.DefaultText = "";
		this.backendURLPort_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.backendURLPort_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.backendURLPort_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.backendURLPort_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.backendURLPort_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.backendURLPort_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.backendURLPort_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.backendURLPort_Textbox.ForeColor = System.Drawing.Color.White;
		this.backendURLPort_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.backendURLPort_Textbox.Location = new System.Drawing.Point(460, 190);
		this.backendURLPort_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.backendURLPort_Textbox.Name = "backendURLPort_Textbox";
		this.backendURLPort_Textbox.PasswordChar = '\0';
		this.backendURLPort_Textbox.PlaceholderText = "";
		this.backendURLPort_Textbox.SelectedText = "";
		this.backendURLPort_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges24;
		this.backendURLPort_Textbox.Size = new System.Drawing.Size(433, 41);
		this.backendURLPort_Textbox.TabIndex = 21;
		this.backendURLHost_Textbox.BorderThickness = 0;
		this.backendURLHost_Textbox.CustomizableEdges = customizableEdges25;
		this.backendURLHost_Textbox.DefaultText = "";
		this.backendURLHost_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.backendURLHost_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.backendURLHost_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.backendURLHost_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.backendURLHost_Textbox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.backendURLHost_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.backendURLHost_Textbox.Font = new System.Drawing.Font("Arial", 10.86792f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.backendURLHost_Textbox.ForeColor = System.Drawing.Color.White;
		this.backendURLHost_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.backendURLHost_Textbox.Location = new System.Drawing.Point(460, 115);
		this.backendURLHost_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.backendURLHost_Textbox.Name = "backendURLHost_Textbox";
		this.backendURLHost_Textbox.PasswordChar = '\0';
		this.backendURLHost_Textbox.PlaceholderText = "";
		this.backendURLHost_Textbox.SelectedText = "";
		this.backendURLHost_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges26;
		this.backendURLHost_Textbox.Size = new System.Drawing.Size(432, 41);
		this.backendURLHost_Textbox.TabIndex = 20;
		this.CustomBackend_Header_Label.AutoSize = true;
		this.CustomBackend_Header_Label.Font = new System.Drawing.Font("Arial", 18.33962f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.CustomBackend_Header_Label.ForeColor = System.Drawing.Color.White;
		this.CustomBackend_Header_Label.Location = new System.Drawing.Point(410, -484);
		this.CustomBackend_Header_Label.Margin = new System.Windows.Forms.Padding(0);
		this.CustomBackend_Header_Label.Name = "CustomBackend_Header_Label";
		this.CustomBackend_Header_Label.Size = new System.Drawing.Size(138, 32);
		this.CustomBackend_Header_Label.TabIndex = 193;
		this.CustomBackend_Header_Label.Text = "Backend:";
		this.resetBackendSettings_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.resetBackendSettings_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.resetBackendSettings_Button.CustomizableEdges = customizableEdges27;
		this.resetBackendSettings_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.resetBackendSettings_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.resetBackendSettings_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.resetBackendSettings_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.resetBackendSettings_Button.FillColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.resetBackendSettings_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.resetBackendSettings_Button.ForeColor = System.Drawing.Color.White;
		this.resetBackendSettings_Button.Location = new System.Drawing.Point(460, 245);
		this.resetBackendSettings_Button.Name = "resetBackendSettings_Button";
		this.resetBackendSettings_Button.ShadowDecoration.CustomizableEdges = customizableEdges28;
		this.resetBackendSettings_Button.Size = new System.Drawing.Size(212, 36);
		this.resetBackendSettings_Button.TabIndex = 999;
		this.resetBackendSettings_Button.TabStop = false;
		this.resetBackendSettings_Button.Text = "Reset Backend";
		this.resetBackendSettings_Button.Click += new System.EventHandler(this.resetBackendSettings_Button_Click);
		this.resetMatchmakingSettings_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.resetMatchmakingSettings_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.resetMatchmakingSettings_Button.CustomizableEdges = customizableEdges29;
		this.resetMatchmakingSettings_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.resetMatchmakingSettings_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.resetMatchmakingSettings_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.resetMatchmakingSettings_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.resetMatchmakingSettings_Button.FillColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.resetMatchmakingSettings_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.resetMatchmakingSettings_Button.ForeColor = System.Drawing.Color.White;
		this.resetMatchmakingSettings_Button.Location = new System.Drawing.Point(17, 245);
		this.resetMatchmakingSettings_Button.Name = "resetMatchmakingSettings_Button";
		this.resetMatchmakingSettings_Button.ShadowDecoration.CustomizableEdges = customizableEdges30;
		this.resetMatchmakingSettings_Button.Size = new System.Drawing.Size(212, 36);
		this.resetMatchmakingSettings_Button.TabIndex = 1;
		this.resetMatchmakingSettings_Button.Text = "Reset Matchmaking";
		this.resetMatchmakingSettings_Button.Click += new System.EventHandler(this.resetMatchmakingSettings_Button_Click);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new System.Drawing.Point(0, 1336);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(893, 15);
		this.panel1.TabIndex = 999;
		this.manualUpdateServer_TabelLayoutPanel.AutoSize = true;
		this.manualUpdateServer_TabelLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.manualUpdateServer_TabelLayoutPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.manualUpdateServer_TabelLayoutPanel.ColumnCount = 1;
		this.manualUpdateServer_TabelLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.manualUpdateServer_TabelLayoutPanel.Controls.Add(this.tableLayoutPanel7, 0, 0);
		this.manualUpdateServer_TabelLayoutPanel.Controls.Add(this.tableLayoutPanel11, 0, 1);
		this.manualUpdateServer_TabelLayoutPanel.Controls.Add(this.updateManualServer_Button, 0, 2);
		this.manualUpdateServer_TabelLayoutPanel.Enabled = false;
		this.manualUpdateServer_TabelLayoutPanel.Location = new System.Drawing.Point(0, 704);
		this.manualUpdateServer_TabelLayoutPanel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
		this.manualUpdateServer_TabelLayoutPanel.Name = "manualUpdateServer_TabelLayoutPanel";
		this.manualUpdateServer_TabelLayoutPanel.RowCount = 3;
		this.manualUpdateServer_TabelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.manualUpdateServer_TabelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.manualUpdateServer_TabelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.manualUpdateServer_TabelLayoutPanel.Size = new System.Drawing.Size(434, 248);
		this.manualUpdateServer_TabelLayoutPanel.TabIndex = 1001;
		this.tableLayoutPanel7.ColumnCount = 1;
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.Controls.Add(this.label8, 0, 0);
		this.tableLayoutPanel7.Controls.Add(this.label2, 0, 1);
		this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel7.Location = new System.Drawing.Point(12, 15);
		this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(12, 15, 12, 0);
		this.tableLayoutPanel7.Name = "tableLayoutPanel7";
		this.tableLayoutPanel7.RowCount = 2;
		this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel7.Size = new System.Drawing.Size(410, 89);
		this.tableLayoutPanel7.TabIndex = 999;
		this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label8.ForeColor = System.Drawing.Color.White;
		this.label8.Location = new System.Drawing.Point(65, 0);
		this.label8.Margin = new System.Windows.Forms.Padding(0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(279, 21);
		this.label8.TabIndex = 1014;
		this.label8.Text = "Manually Update Server Status";
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label2.ForeColor = System.Drawing.Color.White;
		this.label2.Location = new System.Drawing.Point(36, 29);
		this.label2.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(337, 51);
		this.label2.TabIndex = 1013;
		this.label2.Text = "If you're not using the provided projectreboot.dll file \r\nto host your server, you can manually update \r\nthe status of your server here";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tableLayoutPanel11.AutoSize = true;
		this.tableLayoutPanel11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel11.ColumnCount = 2;
		this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel11.Controls.Add(this.manual_Gamemode_Combobox, 1, 1);
		this.tableLayoutPanel11.Controls.Add(this.label10, 0, 1);
		this.tableLayoutPanel11.Controls.Add(this.label3, 0, 0);
		this.tableLayoutPanel11.Controls.Add(this.manual_Status_Combobox, 1, 0);
		this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel11.Location = new System.Drawing.Point(12, 104);
		this.tableLayoutPanel11.Margin = new System.Windows.Forms.Padding(12, 0, 12, 5);
		this.tableLayoutPanel11.Name = "tableLayoutPanel11";
		this.tableLayoutPanel11.RowCount = 2;
		this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tableLayoutPanel11.Size = new System.Drawing.Size(410, 72);
		this.tableLayoutPanel11.TabIndex = 999;
		this.manual_Gamemode_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.manual_Gamemode_Combobox.BorderThickness = 0;
		this.manual_Gamemode_Combobox.CustomizableEdges = customizableEdges31;
		this.manual_Gamemode_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.manual_Gamemode_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.manual_Gamemode_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.manual_Gamemode_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.manual_Gamemode_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.manual_Gamemode_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.manual_Gamemode_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.manual_Gamemode_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.manual_Gamemode_Combobox.ForeColor = System.Drawing.Color.White;
		this.manual_Gamemode_Combobox.IntegralHeight = false;
		this.manual_Gamemode_Combobox.ItemHeight = 24;
		this.manual_Gamemode_Combobox.Items.AddRange(new object[6] { "Solos", "Duos", "Late Game", "Playground", "Creative", "Event" });
		this.manual_Gamemode_Combobox.Location = new System.Drawing.Point(159, 39);
		this.manual_Gamemode_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.manual_Gamemode_Combobox.MaxDropDownItems = 12;
		this.manual_Gamemode_Combobox.Name = "manual_Gamemode_Combobox";
		this.manual_Gamemode_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges32;
		this.manual_Gamemode_Combobox.Size = new System.Drawing.Size(251, 30);
		this.manual_Gamemode_Combobox.StartIndex = 0;
		this.manual_Gamemode_Combobox.TabIndex = 1014;
		this.manual_Gamemode_Combobox.TabStop = false;
		this.label10.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label10.ForeColor = System.Drawing.Color.White;
		this.label10.Location = new System.Drawing.Point(0, 44);
		this.label10.Margin = new System.Windows.Forms.Padding(0);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(102, 19);
		this.label10.TabIndex = 1013;
		this.label10.Text = "Gamemode:";
		this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label3.ForeColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(0, 8);
		this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 95, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(64, 19);
		this.label3.TabIndex = 999;
		this.label3.Text = "Status:";
		this.manual_Status_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.manual_Status_Combobox.BorderThickness = 0;
		this.manual_Status_Combobox.CustomizableEdges = customizableEdges33;
		this.manual_Status_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.manual_Status_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.manual_Status_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.manual_Status_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.manual_Status_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.manual_Status_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.manual_Status_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.manual_Status_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.manual_Status_Combobox.ForeColor = System.Drawing.Color.White;
		this.manual_Status_Combobox.IntegralHeight = false;
		this.manual_Status_Combobox.ItemHeight = 24;
		this.manual_Status_Combobox.Items.AddRange(new object[3] { "Starting Server...", "Joinable", "Game In-Progress" });
		this.manual_Status_Combobox.Location = new System.Drawing.Point(159, 3);
		this.manual_Status_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.manual_Status_Combobox.MaxDropDownItems = 12;
		this.manual_Status_Combobox.Name = "manual_Status_Combobox";
		this.manual_Status_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges34;
		this.manual_Status_Combobox.Size = new System.Drawing.Size(251, 30);
		this.manual_Status_Combobox.StartIndex = 0;
		this.manual_Status_Combobox.TabIndex = 1013;
		this.manual_Status_Combobox.TabStop = false;
		this.updateManualServer_Button.CustomizableEdges = customizableEdges35;
		this.updateManualServer_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.updateManualServer_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.updateManualServer_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.updateManualServer_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.updateManualServer_Button.Dock = System.Windows.Forms.DockStyle.Fill;
		this.updateManualServer_Button.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.updateManualServer_Button.Font = new System.Drawing.Font("Burbank Big Cd Bk", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.updateManualServer_Button.ForeColor = System.Drawing.Color.Black;
		this.updateManualServer_Button.Location = new System.Drawing.Point(12, 186);
		this.updateManualServer_Button.Margin = new System.Windows.Forms.Padding(12, 5, 10, 12);
		this.updateManualServer_Button.Name = "updateManualServer_Button";
		this.updateManualServer_Button.ShadowDecoration.CustomizableEdges = customizableEdges36;
		this.updateManualServer_Button.Size = new System.Drawing.Size(412, 50);
		this.updateManualServer_Button.TabIndex = 1000;
		this.updateManualServer_Button.Text = "UPDATE SERVER";
		this.updateManualServer_Button.Click += new System.EventHandler(this.updateManualServer_Button_Click);
		this.autoRestartSettings_TableLayoutPanel.AutoSize = true;
		this.autoRestartSettings_TableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.autoRestartSettings_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestartSettings_TableLayoutPanel.ColumnCount = 1;
		this.autoRestartSettings_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.autoRestartSettings_TableLayoutPanel.Controls.Add(this.tableLayoutPanel2, 0, 0);
		this.autoRestartSettings_TableLayoutPanel.Controls.Add(this.tableLayoutPanel3, 0, 1);
		this.autoRestartSettings_TableLayoutPanel.Enabled = false;
		this.autoRestartSettings_TableLayoutPanel.Location = new System.Drawing.Point(0, 366);
		this.autoRestartSettings_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
		this.autoRestartSettings_TableLayoutPanel.Name = "autoRestartSettings_TableLayoutPanel";
		this.autoRestartSettings_TableLayoutPanel.RowCount = 2;
		this.autoRestartSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.autoRestartSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.autoRestartSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.autoRestartSettings_TableLayoutPanel.Size = new System.Drawing.Size(432, 328);
		this.autoRestartSettings_TableLayoutPanel.TabIndex = 1000;
		this.tableLayoutPanel2.AutoSize = true;
		this.tableLayoutPanel2.ColumnCount = 1;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Controls.Add(this.label9, 0, 1);
		this.tableLayoutPanel2.Controls.Add(this.label5, 0, 0);
		this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 12);
		this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(12, 12, 12, 0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 2;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.Size = new System.Drawing.Size(408, 104);
		this.tableLayoutPanel2.TabIndex = 999;
		this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label9.ForeColor = System.Drawing.Color.White;
		this.label9.Location = new System.Drawing.Point(56, 26);
		this.label9.Margin = new System.Windows.Forms.Padding(0, 5, 0, 10);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(295, 68);
		this.label9.TabIndex = 1014;
		this.label9.Text = "Customize the settings for every server that \r\nauto-restarts\r\n- - - - -\r\n(only works with provided project reboot dll)";
		this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label5.ForeColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(106, 0);
		this.label5.Margin = new System.Windows.Forms.Padding(0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(196, 21);
		this.label5.TabIndex = 1013;
		this.label5.Text = "Auto Restart Settings";
		this.tableLayoutPanel3.AutoSize = true;
		this.tableLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel3.ColumnCount = 2;
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel10, 0, 3);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_AutoParachute_Combobox, 1, 3);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_Siphon_Combobox, 1, 2);
		this.tableLayoutPanel3.Controls.Add(this.label18, 0, 2);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_Respawning_Checkbox, 1, 5);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_GliderRedeploy_Checkbox, 1, 4);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_Gamemode_Combobox, 1, 0);
		this.tableLayoutPanel3.Controls.Add(this.label4, 0, 0);
		this.tableLayoutPanel3.Controls.Add(this.numPlayersRequired_Combobox, 1, 1);
		this.tableLayoutPanel3.Controls.Add(this.label6, 0, 1);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_InfiniteMaterials_Checkbox, 0, 4);
		this.tableLayoutPanel3.Controls.Add(this.autoRestart_InfiniteAmmo_Checkbox, 0, 5);
		this.tableLayoutPanel3.Location = new System.Drawing.Point(12, 116);
		this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(12, 0, 12, 12);
		this.tableLayoutPanel3.Name = "tableLayoutPanel3";
		this.tableLayoutPanel3.RowCount = 6;
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.Size = new System.Drawing.Size(408, 200);
		this.tableLayoutPanel3.TabIndex = 999;
		this.tableLayoutPanel10.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.tableLayoutPanel10.AutoSize = true;
		this.tableLayoutPanel10.ColumnCount = 2;
		this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel10.Controls.Add(this.autoRestart_Parachute_InfoPic, 1, 0);
		this.tableLayoutPanel10.Controls.Add(this.label19, 0, 0);
		this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 116);
		this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.tableLayoutPanel10.Name = "tableLayoutPanel10";
		this.tableLayoutPanel10.RowCount = 1;
		this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel10.Size = new System.Drawing.Size(207, 20);
		this.tableLayoutPanel10.TabIndex = 1019;
		this.autoRestart_Parachute_InfoPic.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.autoRestart_Parachute_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.autoRestart_Parachute_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.autoRestart_Parachute_InfoPic.Location = new System.Drawing.Point(187, 0);
		this.autoRestart_Parachute_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.autoRestart_Parachute_InfoPic.Name = "autoRestart_Parachute_InfoPic";
		this.autoRestart_Parachute_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.autoRestart_Parachute_InfoPic.TabIndex = 1017;
		this.autoRestart_Parachute_InfoPic.TabStop = false;
		this.autoRestart_Parachute_InfoPic.MouseHover += new System.EventHandler(this.autoRestart_Parachute_InfoPic_MouseHover);
		this.label19.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label19.ForeColor = System.Drawing.Color.White;
		this.label19.Location = new System.Drawing.Point(0, 0);
		this.label19.Margin = new System.Windows.Forms.Padding(0);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(187, 19);
		this.label19.TabIndex = 1020;
		this.label19.Text = "Auto Parachute Height:";
		this.autoRestart_AutoParachute_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.autoRestart_AutoParachute_Combobox.BorderThickness = 0;
		this.autoRestart_AutoParachute_Combobox.CustomizableEdges = customizableEdges37;
		this.autoRestart_AutoParachute_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.autoRestart_AutoParachute_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.autoRestart_AutoParachute_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.autoRestart_AutoParachute_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.autoRestart_AutoParachute_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.autoRestart_AutoParachute_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_AutoParachute_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_AutoParachute_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_AutoParachute_Combobox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_AutoParachute_Combobox.IntegralHeight = false;
		this.autoRestart_AutoParachute_Combobox.ItemHeight = 24;
		this.autoRestart_AutoParachute_Combobox.Items.AddRange(new object[11]
		{
			"10000", "9000", "8000", "7000", "6000", "5000", "4000", "3000", "2000", "1000",
			"0"
		});
		this.autoRestart_AutoParachute_Combobox.Location = new System.Drawing.Point(212, 111);
		this.autoRestart_AutoParachute_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.autoRestart_AutoParachute_Combobox.MaxDropDownItems = 12;
		this.autoRestart_AutoParachute_Combobox.Name = "autoRestart_AutoParachute_Combobox";
		this.autoRestart_AutoParachute_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges38;
		this.autoRestart_AutoParachute_Combobox.Size = new System.Drawing.Size(196, 30);
		this.autoRestart_AutoParachute_Combobox.StartIndex = 0;
		this.autoRestart_AutoParachute_Combobox.TabIndex = 1020;
		this.autoRestart_AutoParachute_Combobox.TabStop = false;
		this.autoRestart_AutoParachute_Combobox.SelectedIndexChanged += new System.EventHandler(this.autoRestart_AutoParachute_Combobox_SelectedIndexChanged);
		this.autoRestart_Siphon_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.autoRestart_Siphon_Combobox.BorderThickness = 0;
		this.autoRestart_Siphon_Combobox.CustomizableEdges = customizableEdges39;
		this.autoRestart_Siphon_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.autoRestart_Siphon_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.autoRestart_Siphon_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.autoRestart_Siphon_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.autoRestart_Siphon_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.autoRestart_Siphon_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_Siphon_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_Siphon_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_Siphon_Combobox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_Siphon_Combobox.IntegralHeight = false;
		this.autoRestart_Siphon_Combobox.ItemHeight = 24;
		this.autoRestart_Siphon_Combobox.Items.AddRange(new object[101]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
			"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
			"40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
			"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
			"60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
			"70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
			"80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
			"90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
			"100"
		});
		this.autoRestart_Siphon_Combobox.Location = new System.Drawing.Point(212, 75);
		this.autoRestart_Siphon_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.autoRestart_Siphon_Combobox.MaxDropDownItems = 12;
		this.autoRestart_Siphon_Combobox.Name = "autoRestart_Siphon_Combobox";
		this.autoRestart_Siphon_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges40;
		this.autoRestart_Siphon_Combobox.Size = new System.Drawing.Size(196, 30);
		this.autoRestart_Siphon_Combobox.StartIndex = 0;
		this.autoRestart_Siphon_Combobox.TabIndex = 1019;
		this.autoRestart_Siphon_Combobox.TabStop = false;
		this.autoRestart_Siphon_Combobox.SelectedIndexChanged += new System.EventHandler(this.autoRestart_Siphon_Combobox_SelectedIndexChanged);
		this.label18.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label18.ForeColor = System.Drawing.Color.White;
		this.label18.Location = new System.Drawing.Point(0, 80);
		this.label18.Margin = new System.Windows.Forms.Padding(0);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(70, 19);
		this.label18.TabIndex = 1019;
		this.label18.Text = "Siphon:";
		this.autoRestart_Respawning_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.autoRestart_Respawning_Checkbox.AutoSize = true;
		this.autoRestart_Respawning_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_Respawning_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_Respawning_Checkbox.CheckedState.BorderRadius = 0;
		this.autoRestart_Respawning_Checkbox.CheckedState.BorderThickness = 0;
		this.autoRestart_Respawning_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_Respawning_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_Respawning_Checkbox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_Respawning_Checkbox.Location = new System.Drawing.Point(217, 177);
		this.autoRestart_Respawning_Checkbox.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
		this.autoRestart_Respawning_Checkbox.Name = "autoRestart_Respawning_Checkbox";
		this.autoRestart_Respawning_Checkbox.Size = new System.Drawing.Size(181, 23);
		this.autoRestart_Respawning_Checkbox.TabIndex = 1020;
		this.autoRestart_Respawning_Checkbox.TabStop = false;
		this.autoRestart_Respawning_Checkbox.Text = "Enable Respawning";
		this.autoRestart_Respawning_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_Respawning_Checkbox.UncheckedState.BorderRadius = 0;
		this.autoRestart_Respawning_Checkbox.UncheckedState.BorderThickness = 0;
		this.autoRestart_Respawning_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_Respawning_Checkbox.UseVisualStyleBackColor = false;
		this.autoRestart_Respawning_Checkbox.CheckedChanged += new System.EventHandler(this.autoRestart_Respawning_Checkbox_CheckedChanged);
		this.autoRestart_GliderRedeploy_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.autoRestart_GliderRedeploy_Checkbox.AutoSize = true;
		this.autoRestart_GliderRedeploy_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_GliderRedeploy_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_GliderRedeploy_Checkbox.CheckedState.BorderRadius = 0;
		this.autoRestart_GliderRedeploy_Checkbox.CheckedState.BorderThickness = 0;
		this.autoRestart_GliderRedeploy_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_GliderRedeploy_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_GliderRedeploy_Checkbox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_GliderRedeploy_Checkbox.Location = new System.Drawing.Point(217, 149);
		this.autoRestart_GliderRedeploy_Checkbox.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
		this.autoRestart_GliderRedeploy_Checkbox.Name = "autoRestart_GliderRedeploy_Checkbox";
		this.autoRestart_GliderRedeploy_Checkbox.Size = new System.Drawing.Size(158, 23);
		this.autoRestart_GliderRedeploy_Checkbox.TabIndex = 1019;
		this.autoRestart_GliderRedeploy_Checkbox.TabStop = false;
		this.autoRestart_GliderRedeploy_Checkbox.Text = "Enable Redeploy";
		this.autoRestart_GliderRedeploy_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_GliderRedeploy_Checkbox.UncheckedState.BorderRadius = 0;
		this.autoRestart_GliderRedeploy_Checkbox.UncheckedState.BorderThickness = 0;
		this.autoRestart_GliderRedeploy_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_GliderRedeploy_Checkbox.UseVisualStyleBackColor = false;
		this.autoRestart_GliderRedeploy_Checkbox.CheckedChanged += new System.EventHandler(this.autoRestart_GliderRedeploy_Checkbox_CheckedChanged);
		this.autoRestart_Gamemode_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.autoRestart_Gamemode_Combobox.BorderThickness = 0;
		this.autoRestart_Gamemode_Combobox.CustomizableEdges = customizableEdges41;
		this.autoRestart_Gamemode_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.autoRestart_Gamemode_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.autoRestart_Gamemode_Combobox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.autoRestart_Gamemode_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.autoRestart_Gamemode_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.autoRestart_Gamemode_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.autoRestart_Gamemode_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_Gamemode_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_Gamemode_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_Gamemode_Combobox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_Gamemode_Combobox.IntegralHeight = false;
		this.autoRestart_Gamemode_Combobox.ItemHeight = 24;
		this.autoRestart_Gamemode_Combobox.Items.AddRange(new object[6] { "Solos", "Duos", "Late Game", "Playground", "Creative", "Event" });
		this.autoRestart_Gamemode_Combobox.Location = new System.Drawing.Point(212, 3);
		this.autoRestart_Gamemode_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.autoRestart_Gamemode_Combobox.MaxDropDownItems = 12;
		this.autoRestart_Gamemode_Combobox.Name = "autoRestart_Gamemode_Combobox";
		this.autoRestart_Gamemode_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges42;
		this.autoRestart_Gamemode_Combobox.Size = new System.Drawing.Size(196, 30);
		this.autoRestart_Gamemode_Combobox.StartIndex = 0;
		this.autoRestart_Gamemode_Combobox.TabIndex = 1013;
		this.autoRestart_Gamemode_Combobox.TabStop = false;
		this.autoRestart_Gamemode_Combobox.SelectedIndexChanged += new System.EventHandler(this.autoRestart_Gamemode_Combobox_SelectedIndexChanged);
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label4.ForeColor = System.Drawing.Color.White;
		this.label4.Location = new System.Drawing.Point(0, 8);
		this.label4.Margin = new System.Windows.Forms.Padding(0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(102, 19);
		this.label4.TabIndex = 999;
		this.label4.Text = "Gamemode:";
		this.numPlayersRequired_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.numPlayersRequired_Combobox.BorderThickness = 0;
		this.numPlayersRequired_Combobox.CustomizableEdges = customizableEdges43;
		this.numPlayersRequired_Combobox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.numPlayersRequired_Combobox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.numPlayersRequired_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.numPlayersRequired_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.numPlayersRequired_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.numPlayersRequired_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.numPlayersRequired_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.numPlayersRequired_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.numPlayersRequired_Combobox.ForeColor = System.Drawing.Color.White;
		this.numPlayersRequired_Combobox.IntegralHeight = false;
		this.numPlayersRequired_Combobox.ItemHeight = 24;
		this.numPlayersRequired_Combobox.Items.AddRange(new object[99]
		{
			"2", "3", "4", "5", "6", "7", "8", "9", "10", "11",
			"12", "13", "14", "15", "16", "17", "18", "19", "20", "21",
			"22", "23", "24", "25", "26", "27", "28", "29", "30", "31",
			"32", "33", "34", "35", "36", "37", "38", "39", "40", "41",
			"42", "43", "44", "45", "46", "47", "48", "49", "50", "51",
			"52", "53", "54", "55", "56", "57", "58", "59", "60", "61",
			"62", "63", "64", "65", "66", "67", "68", "69", "70", "71",
			"72", "73", "74", "75", "76", "77", "78", "79", "80", "81",
			"82", "83", "84", "85", "86", "87", "88", "89", "90", "91",
			"92", "93", "94", "95", "96", "97", "98", "99", "100"
		});
		this.numPlayersRequired_Combobox.Location = new System.Drawing.Point(212, 39);
		this.numPlayersRequired_Combobox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
		this.numPlayersRequired_Combobox.MaxDropDownItems = 12;
		this.numPlayersRequired_Combobox.Name = "numPlayersRequired_Combobox";
		this.numPlayersRequired_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges44;
		this.numPlayersRequired_Combobox.Size = new System.Drawing.Size(196, 30);
		this.numPlayersRequired_Combobox.StartIndex = 0;
		this.numPlayersRequired_Combobox.TabIndex = 999;
		this.numPlayersRequired_Combobox.TabStop = false;
		this.numPlayersRequired_Combobox.SelectedIndexChanged += new System.EventHandler(this.numPlayersRequired_Combobox_SelectedIndexChanged);
		this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label6.ForeColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(0, 44);
		this.label6.Margin = new System.Windows.Forms.Padding(0, 0, 30, 0);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(146, 19);
		this.label6.TabIndex = 1014;
		this.label6.Text = "Players Required:";
		this.autoRestart_InfiniteMaterials_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.autoRestart_InfiniteMaterials_Checkbox.AutoSize = true;
		this.autoRestart_InfiniteMaterials_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_InfiniteMaterials_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_InfiniteMaterials_Checkbox.CheckedState.BorderRadius = 0;
		this.autoRestart_InfiniteMaterials_Checkbox.CheckedState.BorderThickness = 0;
		this.autoRestart_InfiniteMaterials_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_InfiniteMaterials_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_InfiniteMaterials_Checkbox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_InfiniteMaterials_Checkbox.Location = new System.Drawing.Point(5, 149);
		this.autoRestart_InfiniteMaterials_Checkbox.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
		this.autoRestart_InfiniteMaterials_Checkbox.Name = "autoRestart_InfiniteMaterials_Checkbox";
		this.autoRestart_InfiniteMaterials_Checkbox.Size = new System.Drawing.Size(151, 23);
		this.autoRestart_InfiniteMaterials_Checkbox.TabIndex = 1015;
		this.autoRestart_InfiniteMaterials_Checkbox.TabStop = false;
		this.autoRestart_InfiniteMaterials_Checkbox.Text = "Infinite Materials";
		this.autoRestart_InfiniteMaterials_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_InfiniteMaterials_Checkbox.UncheckedState.BorderRadius = 0;
		this.autoRestart_InfiniteMaterials_Checkbox.UncheckedState.BorderThickness = 0;
		this.autoRestart_InfiniteMaterials_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_InfiniteMaterials_Checkbox.UseVisualStyleBackColor = false;
		this.autoRestart_InfiniteMaterials_Checkbox.CheckedChanged += new System.EventHandler(this.autoRestart_InfiniteBuilds_Checkbox_CheckedChanged);
		this.autoRestart_InfiniteAmmo_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.autoRestart_InfiniteAmmo_Checkbox.AutoSize = true;
		this.autoRestart_InfiniteAmmo_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestart_InfiniteAmmo_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_InfiniteAmmo_Checkbox.CheckedState.BorderRadius = 0;
		this.autoRestart_InfiniteAmmo_Checkbox.CheckedState.BorderThickness = 0;
		this.autoRestart_InfiniteAmmo_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestart_InfiniteAmmo_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.autoRestart_InfiniteAmmo_Checkbox.ForeColor = System.Drawing.Color.White;
		this.autoRestart_InfiniteAmmo_Checkbox.Location = new System.Drawing.Point(5, 177);
		this.autoRestart_InfiniteAmmo_Checkbox.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
		this.autoRestart_InfiniteAmmo_Checkbox.Name = "autoRestart_InfiniteAmmo_Checkbox";
		this.autoRestart_InfiniteAmmo_Checkbox.Size = new System.Drawing.Size(131, 23);
		this.autoRestart_InfiniteAmmo_Checkbox.TabIndex = 1016;
		this.autoRestart_InfiniteAmmo_Checkbox.TabStop = false;
		this.autoRestart_InfiniteAmmo_Checkbox.Text = "Infinite Ammo";
		this.autoRestart_InfiniteAmmo_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_InfiniteAmmo_Checkbox.UncheckedState.BorderRadius = 0;
		this.autoRestart_InfiniteAmmo_Checkbox.UncheckedState.BorderThickness = 0;
		this.autoRestart_InfiniteAmmo_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestart_InfiniteAmmo_Checkbox.UseVisualStyleBackColor = false;
		this.autoRestart_InfiniteAmmo_Checkbox.CheckedChanged += new System.EventHandler(this.autoRestart_InfiniteAmmo_Checkbox_CheckedChanged);
		this.serverBrowser_TableLayoutPanel.AutoSize = true;
		this.serverBrowser_TableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.serverBrowser_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverBrowser_TableLayoutPanel.ColumnCount = 1;
		this.serverBrowser_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.label11, 0, 0);
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.tableLayoutPanel8, 0, 1);
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.serverBrowserButterflyAccount_Link, 0, 3);
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.serverDetails_TableLayoutPanel, 0, 2);
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.serverWarning_Label, 0, 4);
		this.serverBrowser_TableLayoutPanel.Controls.Add(this.autoRestartServer_Checkbox, 0, 5);
		this.serverBrowser_TableLayoutPanel.Location = new System.Drawing.Point(0, 0);
		this.serverBrowser_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
		this.serverBrowser_TableLayoutPanel.Name = "serverBrowser_TableLayoutPanel";
		this.serverBrowser_TableLayoutPanel.RowCount = 6;
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverBrowser_TableLayoutPanel.Size = new System.Drawing.Size(433, 356);
		this.serverBrowser_TableLayoutPanel.TabIndex = 999;
		this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label11.ForeColor = System.Drawing.Color.White;
		this.label11.Location = new System.Drawing.Point(83, 13);
		this.label11.Margin = new System.Windows.Forms.Padding(0, 13, 0, 0);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(266, 21);
		this.label11.TabIndex = 1014;
		this.label11.Text = "Discoverable Server Settings";
		this.tableLayoutPanel8.AutoSize = true;
		this.tableLayoutPanel8.ColumnCount = 3;
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.Controls.Add(this.Discoverability_InfoPic, 1, 0);
		this.tableLayoutPanel8.Controls.Add(this.discoverable_Checkbox, 0, 0);
		this.tableLayoutPanel8.Controls.Add(this.seeServerList_Link, 2, 0);
		this.tableLayoutPanel8.Location = new System.Drawing.Point(12, 34);
		this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(12, 0, 0, 5);
		this.tableLayoutPanel8.Name = "tableLayoutPanel8";
		this.tableLayoutPanel8.RowCount = 1;
		this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel8.Size = new System.Drawing.Size(361, 33);
		this.tableLayoutPanel8.TabIndex = 999;
		this.Discoverability_InfoPic.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.Discoverability_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.Discoverability_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.Discoverability_InfoPic.Location = new System.Drawing.Point(185, 9);
		this.Discoverability_InfoPic.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
		this.Discoverability_InfoPic.Name = "Discoverability_InfoPic";
		this.Discoverability_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.Discoverability_InfoPic.TabIndex = 1016;
		this.Discoverability_InfoPic.TabStop = false;
		this.Discoverability_InfoPic.MouseHover += new System.EventHandler(this.Discoverability_InfoPic_MouseHover);
		this.discoverable_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.discoverable_Checkbox.AutoSize = true;
		this.discoverable_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.discoverable_Checkbox.CheckedState.BorderRadius = 0;
		this.discoverable_Checkbox.CheckedState.BorderThickness = 0;
		this.discoverable_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.discoverable_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.discoverable_Checkbox.ForeColor = System.Drawing.Color.White;
		this.discoverable_Checkbox.Location = new System.Drawing.Point(5, 10);
		this.discoverable_Checkbox.Margin = new System.Windows.Forms.Padding(5, 10, 0, 0);
		this.discoverable_Checkbox.Name = "discoverable_Checkbox";
		this.discoverable_Checkbox.Size = new System.Drawing.Size(180, 23);
		this.discoverable_Checkbox.TabIndex = 999;
		this.discoverable_Checkbox.TabStop = false;
		this.discoverable_Checkbox.Text = "Make discoverable?";
		this.discoverable_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.discoverable_Checkbox.UncheckedState.BorderRadius = 0;
		this.discoverable_Checkbox.UncheckedState.BorderThickness = 0;
		this.discoverable_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.discoverable_Checkbox.CheckedChanged += new System.EventHandler(this.discoverable_Checkbox_CheckedChanged);
		this.seeServerList_Link.AutoSize = true;
		this.seeServerList_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.seeServerList_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.seeServerList_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.seeServerList_Link.Location = new System.Drawing.Point(211, 10);
		this.seeServerList_Link.Margin = new System.Windows.Forms.Padding(6, 10, 0, 0);
		this.seeServerList_Link.Name = "seeServerList_Link";
		this.seeServerList_Link.Size = new System.Drawing.Size(150, 18);
		this.seeServerList_Link.TabIndex = 999;
		this.seeServerList_Link.TabStop = true;
		this.seeServerList_Link.Text = "View Public Servers";
		this.seeServerList_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.seeServerList_Link_LinkClicked);
		this.serverBrowserButterflyAccount_Link.AutoSize = true;
		this.serverBrowserButterflyAccount_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverBrowserButterflyAccount_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.serverBrowserButterflyAccount_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.serverBrowserButterflyAccount_Link.Location = new System.Drawing.Point(15, 257);
		this.serverBrowserButterflyAccount_Link.Margin = new System.Windows.Forms.Padding(15, 5, 0, 5);
		this.serverBrowserButterflyAccount_Link.Name = "serverBrowserButterflyAccount_Link";
		this.serverBrowserButterflyAccount_Link.Size = new System.Drawing.Size(343, 18);
		this.serverBrowserButterflyAccount_Link.TabIndex = 999;
		this.serverBrowserButterflyAccount_Link.TabStop = true;
		this.serverBrowserButterflyAccount_Link.Text = "Click here to create/manage a Butterfly account";
		this.serverBrowserButterflyAccount_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.serverBrowserButterflyAccount_Link_LinkClicked);
		this.serverDetails_TableLayoutPanel.AutoSize = true;
		this.serverDetails_TableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.serverDetails_TableLayoutPanel.ColumnCount = 2;
		this.serverDetails_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.serverDetails_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.serverDetails_TableLayoutPanel.Controls.Add(this.butterflyCustomIP_Textbox, 1, 1);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.tableLayoutPanel4, 0, 1);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.butterflyPassword_Textbox, 1, 4);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.tableLayoutPanel9, 0, 2);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.serverPort_Textbox, 1, 2);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.serverName_Label, 0, 0);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.serverName_Textbox, 1, 0);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.label7, 0, 3);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.label12, 0, 4);
		this.serverDetails_TableLayoutPanel.Controls.Add(this.butterflyUsername_Textbox, 1, 3);
		this.serverDetails_TableLayoutPanel.Location = new System.Drawing.Point(12, 72);
		this.serverDetails_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
		this.serverDetails_TableLayoutPanel.Name = "serverDetails_TableLayoutPanel";
		this.serverDetails_TableLayoutPanel.RowCount = 5;
		this.serverDetails_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverDetails_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverDetails_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverDetails_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverDetails_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.serverDetails_TableLayoutPanel.Size = new System.Drawing.Size(409, 180);
		this.serverDetails_TableLayoutPanel.TabIndex = 999;
		this.butterflyCustomIP_Textbox.BorderThickness = 0;
		this.butterflyCustomIP_Textbox.CustomizableEdges = customizableEdges45;
		this.butterflyCustomIP_Textbox.DefaultText = "";
		this.butterflyCustomIP_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.butterflyCustomIP_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.butterflyCustomIP_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyCustomIP_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyCustomIP_Textbox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.butterflyCustomIP_Textbox.Enabled = false;
		this.butterflyCustomIP_Textbox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.butterflyCustomIP_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyCustomIP_Textbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.butterflyCustomIP_Textbox.ForeColor = System.Drawing.Color.White;
		this.butterflyCustomIP_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyCustomIP_Textbox.Location = new System.Drawing.Point(220, 39);
		this.butterflyCustomIP_Textbox.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
		this.butterflyCustomIP_Textbox.MaxLength = 100;
		this.butterflyCustomIP_Textbox.Name = "butterflyCustomIP_Textbox";
		this.butterflyCustomIP_Textbox.PasswordChar = '\0';
		this.butterflyCustomIP_Textbox.PlaceholderText = "";
		this.butterflyCustomIP_Textbox.SelectedText = "";
		this.butterflyCustomIP_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges46;
		this.butterflyCustomIP_Textbox.Size = new System.Drawing.Size(189, 30);
		this.butterflyCustomIP_Textbox.TabIndex = 41;
		this.tableLayoutPanel4.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.tableLayoutPanel4.AutoSize = true;
		this.tableLayoutPanel4.ColumnCount = 2;
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.Controls.Add(this.CustomIP_InfoPic, 1, 0);
		this.tableLayoutPanel4.Controls.Add(this.butterflyUseCustomIP_Checkbox, 0, 0);
		this.tableLayoutPanel4.Location = new System.Drawing.Point(5, 42);
		this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
		this.tableLayoutPanel4.Name = "tableLayoutPanel4";
		this.tableLayoutPanel4.RowCount = 1;
		this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel4.Size = new System.Drawing.Size(166, 23);
		this.tableLayoutPanel4.TabIndex = 1019;
		this.CustomIP_InfoPic.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.CustomIP_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.CustomIP_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.CustomIP_InfoPic.Location = new System.Drawing.Point(146, 1);
		this.CustomIP_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.CustomIP_InfoPic.Name = "CustomIP_InfoPic";
		this.CustomIP_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.CustomIP_InfoPic.TabIndex = 1017;
		this.CustomIP_InfoPic.TabStop = false;
		this.CustomIP_InfoPic.MouseHover += new System.EventHandler(this.CustomIP_InfoPic_MouseHover);
		this.butterflyUseCustomIP_Checkbox.AutoSize = true;
		this.butterflyUseCustomIP_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyUseCustomIP_Checkbox.CheckedState.BorderRadius = 0;
		this.butterflyUseCustomIP_Checkbox.CheckedState.BorderThickness = 0;
		this.butterflyUseCustomIP_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyUseCustomIP_Checkbox.Enabled = false;
		this.butterflyUseCustomIP_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.butterflyUseCustomIP_Checkbox.ForeColor = System.Drawing.Color.White;
		this.butterflyUseCustomIP_Checkbox.Location = new System.Drawing.Point(0, 0);
		this.butterflyUseCustomIP_Checkbox.Margin = new System.Windows.Forms.Padding(0);
		this.butterflyUseCustomIP_Checkbox.Name = "butterflyUseCustomIP_Checkbox";
		this.butterflyUseCustomIP_Checkbox.Size = new System.Drawing.Size(146, 23);
		this.butterflyUseCustomIP_Checkbox.TabIndex = 1018;
		this.butterflyUseCustomIP_Checkbox.Text = "Set Custom IP?";
		this.butterflyUseCustomIP_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.butterflyUseCustomIP_Checkbox.UncheckedState.BorderRadius = 0;
		this.butterflyUseCustomIP_Checkbox.UncheckedState.BorderThickness = 0;
		this.butterflyUseCustomIP_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.butterflyUseCustomIP_Checkbox.CheckedChanged += new System.EventHandler(this.butterflyUseCustomIP_Checkbox_CheckedChanged);
		this.butterflyPassword_Textbox.BorderThickness = 0;
		this.butterflyPassword_Textbox.CustomizableEdges = customizableEdges47;
		this.butterflyPassword_Textbox.DefaultText = "";
		this.butterflyPassword_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.butterflyPassword_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.butterflyPassword_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyPassword_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyPassword_Textbox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.butterflyPassword_Textbox.Enabled = false;
		this.butterflyPassword_Textbox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.butterflyPassword_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyPassword_Textbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.butterflyPassword_Textbox.ForeColor = System.Drawing.Color.White;
		this.butterflyPassword_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyPassword_Textbox.Location = new System.Drawing.Point(220, 147);
		this.butterflyPassword_Textbox.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
		this.butterflyPassword_Textbox.MaxLength = 50;
		this.butterflyPassword_Textbox.Name = "butterflyPassword_Textbox";
		this.butterflyPassword_Textbox.PasswordChar = '*';
		this.butterflyPassword_Textbox.PlaceholderText = "Password:";
		this.butterflyPassword_Textbox.SelectedText = "";
		this.butterflyPassword_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges48;
		this.butterflyPassword_Textbox.Size = new System.Drawing.Size(189, 30);
		this.butterflyPassword_Textbox.TabIndex = 44;
		this.tableLayoutPanel9.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.tableLayoutPanel9.AutoSize = true;
		this.tableLayoutPanel9.ColumnCount = 2;
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.Controls.Add(this.serverPort_Label, 0, 0);
		this.tableLayoutPanel9.Controls.Add(this.DiscoverabilityServerPort_InfoPic, 1, 0);
		this.tableLayoutPanel9.Location = new System.Drawing.Point(0, 77);
		this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel9.Name = "tableLayoutPanel9";
		this.tableLayoutPanel9.RowCount = 1;
		this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel9.Size = new System.Drawing.Size(123, 25);
		this.tableLayoutPanel9.TabIndex = 999;
		this.serverPort_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.serverPort_Label.AutoSize = true;
		this.serverPort_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.serverPort_Label.ForeColor = System.Drawing.Color.White;
		this.serverPort_Label.Location = new System.Drawing.Point(2, 3);
		this.serverPort_Label.Margin = new System.Windows.Forms.Padding(2, 3, 0, 3);
		this.serverPort_Label.Name = "serverPort_Label";
		this.serverPort_Label.Size = new System.Drawing.Size(101, 19);
		this.serverPort_Label.TabIndex = 999;
		this.serverPort_Label.Text = "Server Port:";
		this.DiscoverabilityServerPort_InfoPic.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.DiscoverabilityServerPort_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.DiscoverabilityServerPort_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.DiscoverabilityServerPort_InfoPic.Location = new System.Drawing.Point(103, 2);
		this.DiscoverabilityServerPort_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.DiscoverabilityServerPort_InfoPic.Name = "DiscoverabilityServerPort_InfoPic";
		this.DiscoverabilityServerPort_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.DiscoverabilityServerPort_InfoPic.TabIndex = 1017;
		this.DiscoverabilityServerPort_InfoPic.TabStop = false;
		this.DiscoverabilityServerPort_InfoPic.MouseHover += new System.EventHandler(this.DiscoverabilityServerPort_InfoPic_MouseHover);
		this.serverPort_Textbox.BorderThickness = 0;
		this.serverPort_Textbox.CustomizableEdges = customizableEdges49;
		this.serverPort_Textbox.DefaultText = "";
		this.serverPort_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.serverPort_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverPort_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverPort_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverPort_Textbox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.serverPort_Textbox.Enabled = false;
		this.serverPort_Textbox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.serverPort_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverPort_Textbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverPort_Textbox.ForeColor = System.Drawing.Color.White;
		this.serverPort_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverPort_Textbox.Location = new System.Drawing.Point(220, 75);
		this.serverPort_Textbox.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
		this.serverPort_Textbox.MaxLength = 5;
		this.serverPort_Textbox.Name = "serverPort_Textbox";
		this.serverPort_Textbox.PasswordChar = '\0';
		this.serverPort_Textbox.PlaceholderText = "";
		this.serverPort_Textbox.SelectedText = "";
		this.serverPort_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges50;
		this.serverPort_Textbox.Size = new System.Drawing.Size(189, 30);
		this.serverPort_Textbox.TabIndex = 42;
		this.serverName_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.serverName_Label.AutoSize = true;
		this.serverName_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.serverName_Label.ForeColor = System.Drawing.Color.White;
		this.serverName_Label.Location = new System.Drawing.Point(2, 8);
		this.serverName_Label.Margin = new System.Windows.Forms.Padding(2, 3, 60, 3);
		this.serverName_Label.Name = "serverName_Label";
		this.serverName_Label.Size = new System.Drawing.Size(152, 19);
		this.serverName_Label.TabIndex = 999;
		this.serverName_Label.Text = "Name Your Server:";
		this.serverName_Textbox.BorderThickness = 0;
		this.serverName_Textbox.CustomizableEdges = customizableEdges51;
		this.serverName_Textbox.DefaultText = "";
		this.serverName_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.serverName_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.serverName_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverName_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.serverName_Textbox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.serverName_Textbox.Enabled = false;
		this.serverName_Textbox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.serverName_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverName_Textbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverName_Textbox.ForeColor = System.Drawing.Color.White;
		this.serverName_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.serverName_Textbox.Location = new System.Drawing.Point(220, 3);
		this.serverName_Textbox.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
		this.serverName_Textbox.MaxLength = 50;
		this.serverName_Textbox.Name = "serverName_Textbox";
		this.serverName_Textbox.PasswordChar = '\0';
		this.serverName_Textbox.PlaceholderText = "";
		this.serverName_Textbox.SelectedText = "";
		this.serverName_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges52;
		this.serverName_Textbox.Size = new System.Drawing.Size(189, 30);
		this.serverName_Textbox.TabIndex = 40;
		this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(2, 116);
		this.label7.Margin = new System.Windows.Forms.Padding(2, 3, 0, 3);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(162, 19);
		this.label7.TabIndex = 1000;
		this.label7.Text = "Butterfly Username:";
		this.label12.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label12.ForeColor = System.Drawing.Color.White;
		this.label12.Location = new System.Drawing.Point(2, 152);
		this.label12.Margin = new System.Windows.Forms.Padding(2, 3, 0, 3);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(161, 19);
		this.label12.TabIndex = 1001;
		this.label12.Text = "Butterfly Password:";
		this.butterflyUsername_Textbox.BorderThickness = 0;
		this.butterflyUsername_Textbox.CustomizableEdges = customizableEdges53;
		this.butterflyUsername_Textbox.DefaultText = "";
		this.butterflyUsername_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.butterflyUsername_Textbox.DisabledState.FillColor = System.Drawing.Color.DarkGray;
		this.butterflyUsername_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyUsername_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyUsername_Textbox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.butterflyUsername_Textbox.Enabled = false;
		this.butterflyUsername_Textbox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.butterflyUsername_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyUsername_Textbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.butterflyUsername_Textbox.ForeColor = System.Drawing.Color.White;
		this.butterflyUsername_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.butterflyUsername_Textbox.Location = new System.Drawing.Point(220, 111);
		this.butterflyUsername_Textbox.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
		this.butterflyUsername_Textbox.MaxLength = 50;
		this.butterflyUsername_Textbox.Name = "butterflyUsername_Textbox";
		this.butterflyUsername_Textbox.PasswordChar = '\0';
		this.butterflyUsername_Textbox.PlaceholderText = "Email:";
		this.butterflyUsername_Textbox.SelectedText = "";
		this.butterflyUsername_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges54;
		this.butterflyUsername_Textbox.Size = new System.Drawing.Size(189, 30);
		this.butterflyUsername_Textbox.TabIndex = 43;
		this.serverWarning_Label.AutoSize = true;
		this.serverWarning_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.serverWarning_Label.ForeColor = System.Drawing.Color.White;
		this.serverWarning_Label.Location = new System.Drawing.Point(15, 285);
		this.serverWarning_Label.Margin = new System.Windows.Forms.Padding(15, 5, 0, 3);
		this.serverWarning_Label.Name = "serverWarning_Label";
		this.serverWarning_Label.Size = new System.Drawing.Size(309, 34);
		this.serverWarning_Label.TabIndex = 999;
		this.serverWarning_Label.Text = "NOTE: Making your server discoverable might \r\nincrease the vulnerability of your network";
		this.autoRestartServer_Checkbox.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.autoRestartServer_Checkbox.AutoSize = true;
		this.autoRestartServer_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.autoRestartServer_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestartServer_Checkbox.CheckedState.BorderRadius = 0;
		this.autoRestartServer_Checkbox.CheckedState.BorderThickness = 0;
		this.autoRestartServer_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.autoRestartServer_Checkbox.Enabled = false;
		this.autoRestartServer_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.autoRestartServer_Checkbox.ForeColor = System.Drawing.Color.White;
		this.autoRestartServer_Checkbox.Location = new System.Drawing.Point(128, 328);
		this.autoRestartServer_Checkbox.Margin = new System.Windows.Forms.Padding(1, 6, 0, 5);
		this.autoRestartServer_Checkbox.Name = "autoRestartServer_Checkbox";
		this.autoRestartServer_Checkbox.Size = new System.Drawing.Size(177, 23);
		this.autoRestartServer_Checkbox.TabIndex = 999;
		this.autoRestartServer_Checkbox.TabStop = false;
		this.autoRestartServer_Checkbox.Text = "Auto Restart Server";
		this.autoRestartServer_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestartServer_Checkbox.UncheckedState.BorderRadius = 0;
		this.autoRestartServer_Checkbox.UncheckedState.BorderThickness = 0;
		this.autoRestartServer_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.autoRestartServer_Checkbox.UseVisualStyleBackColor = false;
		this.autoRestartServer_Checkbox.CheckedChanged += new System.EventHandler(this.autoRestartServer_Checkbox_CheckedChanged);
		this.GameServer_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.GameServer_TableLayoutPanel.ColumnCount = 2;
		this.GameServer_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.GameServer_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.GameServer_TableLayoutPanel.Controls.Add(this.host_serverStep2, 0, 0);
		this.GameServer_TableLayoutPanel.Controls.Add(this.GameServerDLL_InfoPic, 1, 0);
		this.GameServer_TableLayoutPanel.Location = new System.Drawing.Point(15, 459);
		this.GameServer_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.GameServer_TableLayoutPanel.Name = "GameServer_TableLayoutPanel";
		this.GameServer_TableLayoutPanel.RowCount = 1;
		this.GameServer_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.GameServer_TableLayoutPanel.Size = new System.Drawing.Size(432, 20);
		this.GameServer_TableLayoutPanel.TabIndex = 1009;
		this.tableLayoutPanel5.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel5.ColumnCount = 2;
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.Controls.Add(this.host_serverStep3, 0, 0);
		this.tableLayoutPanel5.Controls.Add(this.ServerType_InfoPic, 1, 0);
		this.tableLayoutPanel5.Location = new System.Drawing.Point(16, 540);
		this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel5.Name = "tableLayoutPanel5";
		this.tableLayoutPanel5.RowCount = 1;
		this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel5.Size = new System.Drawing.Size(432, 20);
		this.tableLayoutPanel5.TabIndex = 1010;
		this.tableLayoutPanel6.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel6.ColumnCount = 2;
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.Controls.Add(this.enterServerCredentials_Label, 0, 0);
		this.tableLayoutPanel6.Controls.Add(this.ServerHostCredentials_InfoPic, 1, 0);
		this.tableLayoutPanel6.Location = new System.Drawing.Point(15, 619);
		this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel6.Name = "tableLayoutPanel6";
		this.tableLayoutPanel6.RowCount = 1;
		this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel6.Size = new System.Drawing.Size(358, 20);
		this.tableLayoutPanel6.TabIndex = 1011;
		this.Matchmaking_Header_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.Matchmaking_Header_Panel.Controls.Add(this.label1);
		this.Matchmaking_Header_Panel.Controls.Add(this.Matchmaking_Header_Label);
		this.Matchmaking_Header_Panel.Location = new System.Drawing.Point(13, -604);
		this.Matchmaking_Header_Panel.Name = "Matchmaking_Header_Panel";
		this.Matchmaking_Header_Panel.Size = new System.Drawing.Size(776, 97);
		this.Matchmaking_Header_Panel.TabIndex = 1012;
		this.label1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label1.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label1.ForeColor = System.Drawing.Color.White;
		this.label1.Location = new System.Drawing.Point(10, 48);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(754, 44);
		this.label1.TabIndex = 1005;
		this.label1.Text = "Change settings related to your Fortnite multiplayer experience, host your own private Fortnite server to play with friends, or make the server discoverable so anyone can join!";
		this.Matchmaking_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.Matchmaking_Header_Label.Font = new System.Drawing.Font("Arial", 19.698112f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.Matchmaking_Header_Label.ForeColor = System.Drawing.Color.White;
		this.Matchmaking_Header_Label.Location = new System.Drawing.Point(7, 11);
		this.Matchmaking_Header_Label.Name = "Matchmaking_Header_Label";
		this.Matchmaking_Header_Label.Size = new System.Drawing.Size(727, 38);
		this.Matchmaking_Header_Label.TabIndex = 1005;
		this.Matchmaking_Header_Label.Text = "Multiplayer";
		this.butterflyServer_Stats_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.butterflyServer_Stats_Panel.Controls.Add(this.butterflyServerStatsSoon_Label);
		this.butterflyServer_Stats_Panel.Location = new System.Drawing.Point(14, 883);
		this.butterflyServer_Stats_Panel.Name = "butterflyServer_Stats_Panel";
		this.butterflyServer_Stats_Panel.Size = new System.Drawing.Size(433, 451);
		this.butterflyServer_Stats_Panel.TabIndex = 1013;
		this.butterflyServerStatsSoon_Label.AutoSize = true;
		this.butterflyServerStatsSoon_Label.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.butterflyServerStatsSoon_Label.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.butterflyServerStatsSoon_Label.Location = new System.Drawing.Point(76, 214);
		this.butterflyServerStatsSoon_Label.Name = "butterflyServerStatsSoon_Label";
		this.butterflyServerStatsSoon_Label.Size = new System.Drawing.Size(270, 21);
		this.butterflyServerStatsSoon_Label.TabIndex = 0;
		this.butterflyServerStatsSoon_Label.Text = "Butterfly Stats Coming Soon...";
		this.allDiscoverableServerSettings_TableLayoutPanel.AutoSize = true;
		this.allDiscoverableServerSettings_TableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.allDiscoverableServerSettings_TableLayoutPanel.ColumnCount = 1;
		this.allDiscoverableServerSettings_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.allDiscoverableServerSettings_TableLayoutPanel.Controls.Add(this.autoRestartSettings_TableLayoutPanel, 0, 1);
		this.allDiscoverableServerSettings_TableLayoutPanel.Controls.Add(this.manualUpdateServer_TabelLayoutPanel, 0, 2);
		this.allDiscoverableServerSettings_TableLayoutPanel.Controls.Add(this.serverBrowser_TableLayoutPanel, 0, 0);
		this.allDiscoverableServerSettings_TableLayoutPanel.Location = new System.Drawing.Point(457, 384);
		this.allDiscoverableServerSettings_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.allDiscoverableServerSettings_TableLayoutPanel.Name = "allDiscoverableServerSettings_TableLayoutPanel";
		this.allDiscoverableServerSettings_TableLayoutPanel.RowCount = 3;
		this.allDiscoverableServerSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.allDiscoverableServerSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.allDiscoverableServerSettings_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.allDiscoverableServerSettings_TableLayoutPanel.Size = new System.Drawing.Size(434, 952);
		this.allDiscoverableServerSettings_TableLayoutPanel.TabIndex = 1014;
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label13.ForeColor = System.Drawing.Color.White;
		this.label13.Location = new System.Drawing.Point(15, 92);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(176, 19);
		this.label13.TabIndex = 1015;
		this.label13.Text = "Matchmaking Host IP:";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label14.ForeColor = System.Drawing.Color.White;
		this.label14.Location = new System.Drawing.Point(460, 92);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(142, 19);
		this.label14.TabIndex = 1016;
		this.label14.Text = "Backend Host IP:";
		this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.tableLayoutPanel1.AutoSize = true;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.Controls.Add(this.label17, 0, 0);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(200, 100);
		this.tableLayoutPanel1.TabIndex = 0;
		this.label17.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label17.ForeColor = System.Drawing.Color.White;
		this.label17.Location = new System.Drawing.Point(2, 40);
		this.label17.Margin = new System.Windows.Forms.Padding(2, 3, 0, 3);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(101, 19);
		this.label17.TabIndex = 999;
		this.label17.Text = "Server Port:";
		this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.pictureBox1.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.pictureBox1.Location = new System.Drawing.Point(103, 40);
		this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(20, 20);
		this.pictureBox1.TabIndex = 1017;
		this.pictureBox1.TabStop = false;
		this.panel2.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.panel2.Controls.Add(this.MultiplayerHeaderMessage_Label);
		this.panel2.Controls.Add(this.MultiplayerHeader_Label);
		this.panel2.Location = new System.Drawing.Point(16, 18);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(876, 60);
		this.panel2.TabIndex = 1019;
		this.MultiplayerHeaderMessage_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.MultiplayerHeaderMessage_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.MultiplayerHeaderMessage_Label.ForeColor = System.Drawing.Color.White;
		this.MultiplayerHeaderMessage_Label.Location = new System.Drawing.Point(8, 35);
		this.MultiplayerHeaderMessage_Label.Name = "MultiplayerHeaderMessage_Label";
		this.MultiplayerHeaderMessage_Label.Size = new System.Drawing.Size(853, 21);
		this.MultiplayerHeaderMessage_Label.TabIndex = 1007;
		this.MultiplayerHeaderMessage_Label.Text = "Configure your Fortnite matchmaking (in-game Play button) and backend server connections";
		this.MultiplayerHeader_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.MultiplayerHeader_Label.Font = new System.Drawing.Font("Arial", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.MultiplayerHeader_Label.ForeColor = System.Drawing.Color.White;
		this.MultiplayerHeader_Label.Location = new System.Drawing.Point(5, 6);
		this.MultiplayerHeader_Label.Name = "MultiplayerHeader_Label";
		this.MultiplayerHeader_Label.Size = new System.Drawing.Size(857, 38);
		this.MultiplayerHeader_Label.TabIndex = 1006;
		this.MultiplayerHeader_Label.Text = "Multiplayer Settings";
		this.panel3.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.panel3.Controls.Add(this.HostServerHeaderMessage_Label);
		this.panel3.Controls.Add(this.HostServerHeading_Label);
		this.panel3.Location = new System.Drawing.Point(16, 307);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(875, 60);
		this.panel3.TabIndex = 1020;
		this.HostServerHeaderMessage_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.HostServerHeaderMessage_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.HostServerHeaderMessage_Label.ForeColor = System.Drawing.Color.White;
		this.HostServerHeaderMessage_Label.Location = new System.Drawing.Point(8, 35);
		this.HostServerHeaderMessage_Label.Name = "HostServerHeaderMessage_Label";
		this.HostServerHeaderMessage_Label.Size = new System.Drawing.Size(855, 21);
		this.HostServerHeaderMessage_Label.TabIndex = 1007;
		this.HostServerHeaderMessage_Label.Text = "Start your own public or private Fortnite server to play with friends and other players from around the world!";
		this.HostServerHeading_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.HostServerHeading_Label.Font = new System.Drawing.Font("Arial", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.HostServerHeading_Label.ForeColor = System.Drawing.Color.White;
		this.HostServerHeading_Label.Location = new System.Drawing.Point(4, 7);
		this.HostServerHeading_Label.Name = "HostServerHeading_Label";
		this.HostServerHeading_Label.Size = new System.Drawing.Size(858, 38);
		this.HostServerHeading_Label.TabIndex = 1006;
		this.HostServerHeading_Label.Text = "Host a Server";
		this.saveBackendSettings_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.saveBackendSettings_Button.BackgroundImage = (System.Drawing.Image)resources.GetObject("saveBackendSettings_Button.BackgroundImage");
		this.saveBackendSettings_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.saveBackendSettings_Button.CustomizableEdges = customizableEdges55;
		this.saveBackendSettings_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.saveBackendSettings_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.saveBackendSettings_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.saveBackendSettings_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.saveBackendSettings_Button.FillColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.saveBackendSettings_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.saveBackendSettings_Button.ForeColor = System.Drawing.Color.White;
		this.saveBackendSettings_Button.Location = new System.Drawing.Point(680, 245);
		this.saveBackendSettings_Button.Name = "saveBackendSettings_Button";
		this.saveBackendSettings_Button.ShadowDecoration.CustomizableEdges = customizableEdges56;
		this.saveBackendSettings_Button.Size = new System.Drawing.Size(212, 36);
		this.saveBackendSettings_Button.TabIndex = 999;
		this.saveBackendSettings_Button.TabStop = false;
		this.saveBackendSettings_Button.Text = "Save Backend";
		this.saveBackendSettings_Button.Click += new System.EventHandler(this.saveBackendSettings_Button_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoScroll = true;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(912, 880);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.label14);
		base.Controls.Add(this.label13);
		base.Controls.Add(this.allDiscoverableServerSettings_TableLayoutPanel);
		base.Controls.Add(this.butterflyServer_Stats_Panel);
		base.Controls.Add(this.Matchmaking_Header_Panel);
		base.Controls.Add(this.tableLayoutPanel6);
		base.Controls.Add(this.tableLayoutPanel5);
		base.Controls.Add(this.GameServer_TableLayoutPanel);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.resetMatchmakingSettings_Button);
		base.Controls.Add(this.resetBackendSettings_Button);
		base.Controls.Add(this.saveBackendSettings_Button);
		base.Controls.Add(this.CustomBackend_Header_Label);
		base.Controls.Add(this.backendURLPort_Label);
		base.Controls.Add(this.backendURLHost_Label);
		base.Controls.Add(this.backendURLPort_Textbox);
		base.Controls.Add(this.backendURLHost_Textbox);
		base.Controls.Add(this.saveMatchmakingSettings_Button);
		base.Controls.Add(this.startServer);
		base.Controls.Add(this.showServerPassword_Button);
		base.Controls.Add(this.serverHostPassword_Textbox);
		base.Controls.Add(this.game_serverDLL);
		base.Controls.Add(this.matchmakingHostIPText);
		base.Controls.Add(this.serverHostUsername_Textbox);
		base.Controls.Add(this.gameserver_browseButton);
		base.Controls.Add(this.serverDestinationList);
		base.Controls.Add(this.matchmakingHostPortText);
		base.Controls.Add(this.matchmakingHostIPLabel);
		base.Controls.Add(this.matchmakingHostPortLabel);
		base.Controls.Add(this.host_serverStep1);
		base.Controls.Add(this.JoinAServer_Label);
		base.Controls.Add(this.host_serverStep5);
		base.Controls.Add(this.serverStatus_Panel);
		base.Controls.Add(this.serverTypeList);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "MatchmakingForm";
		this.Text = "Multiplayer";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MatchmakingForm_FormClosing);
		base.Load += new System.EventHandler(this.MatchmakingForm_Load);
		base.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MatchmakingForm_KeyPress);
		((System.ComponentModel.ISupportInitialize)this.ServerType_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GameServerDLL_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ServerHostCredentials_InfoPic).EndInit();
		this.serverStatus_Panel.ResumeLayout(false);
		this.serverStatus_Panel.PerformLayout();
		this.manualUpdateServer_TabelLayoutPanel.ResumeLayout(false);
		this.manualUpdateServer_TabelLayoutPanel.PerformLayout();
		this.tableLayoutPanel7.ResumeLayout(false);
		this.tableLayoutPanel7.PerformLayout();
		this.tableLayoutPanel11.ResumeLayout(false);
		this.tableLayoutPanel11.PerformLayout();
		this.autoRestartSettings_TableLayoutPanel.ResumeLayout(false);
		this.autoRestartSettings_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		this.tableLayoutPanel3.ResumeLayout(false);
		this.tableLayoutPanel3.PerformLayout();
		this.tableLayoutPanel10.ResumeLayout(false);
		this.tableLayoutPanel10.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.autoRestart_Parachute_InfoPic).EndInit();
		this.serverBrowser_TableLayoutPanel.ResumeLayout(false);
		this.serverBrowser_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel8.ResumeLayout(false);
		this.tableLayoutPanel8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Discoverability_InfoPic).EndInit();
		this.serverDetails_TableLayoutPanel.ResumeLayout(false);
		this.serverDetails_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel4.ResumeLayout(false);
		this.tableLayoutPanel4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.CustomIP_InfoPic).EndInit();
		this.tableLayoutPanel9.ResumeLayout(false);
		this.tableLayoutPanel9.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DiscoverabilityServerPort_InfoPic).EndInit();
		this.GameServer_TableLayoutPanel.ResumeLayout(false);
		this.GameServer_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel5.ResumeLayout(false);
		this.tableLayoutPanel5.PerformLayout();
		this.tableLayoutPanel6.ResumeLayout(false);
		this.tableLayoutPanel6.PerformLayout();
		this.Matchmaking_Header_Panel.ResumeLayout(false);
		this.butterflyServer_Stats_Panel.ResumeLayout(false);
		this.butterflyServer_Stats_Panel.PerformLayout();
		this.allDiscoverableServerSettings_TableLayoutPanel.ResumeLayout(false);
		this.allDiscoverableServerSettings_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.panel2.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
