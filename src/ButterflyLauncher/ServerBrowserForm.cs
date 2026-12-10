using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ButterflyLauncher.Properties;
using Guna.UI2.WinForms;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ButterflyLauncher;

public class ServerBrowserForm : Form
{
	private static class Gdi32
	{
		[DllImport("gdi32.dll")]
		public static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
	}

	private Home homeForm;

	private PrivateFontCollection customFonts;

	private Font fortniteFont;

	private System.Windows.Forms.Timer refreshTimer;

	private bool isFirstLoad = true;

	private bool serverConnectionFailed = false;

	private ClientWebSocket butterflyServerWebsocket = new ClientWebSocket();

	private static readonly SemaphoreSlim LoadButterflyServersSemaphore = new SemaphoreSlim(1, 1);

	private Dictionary<string, string> butterflyServerDictionary = new Dictionary<string, string>();

	private const int SW_RESTORE = 9;

	public static string joiningServerVersion = "";

	public static string joiningServerJoin = "";

	private IContainer components = null;

	private Label serverBrowser_Header_Label;

	private Label aboutServerBrowser1_Label;

	private Label aboutServerBrowser2_Label;

	private TableLayoutPanel tableLayoutPanel1;

	private LinkLabel MultiplayerMenu_Link;

	private Label ServerBrowser_Dash_Label;

	private Guna2DataGridView Butterfly_Server_DataGridView;

	private Panel ServerBrowserHeader_Panel;

	private DataGridViewTextBoxColumn ServerName;

	private DataGridViewTextBoxColumn HostName;

	private DataGridViewTextBoxColumn ServerMode;

	private DataGridViewTextBoxColumn ServerVersion;

	private DataGridViewTextBoxColumn ServerStatus;

	private DataGridViewTextBoxColumn ServerPlayers;

	private DataGridViewTextBoxColumn ServerPing;

	private DataGridViewButtonColumn Connect;

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	public ServerBrowserForm()
	{
		InitializeComponent();
		homeForm = (Home)Application.OpenForms["Home"];
		customFonts = new PrivateFontCollection();
	}

	private void ServerBrowser_Load(object sender, EventArgs e)
	{
		byte[] fortnite_Font = Resources.Fortnite_Font;
		IntPtr intPtr = Marshal.AllocCoTaskMem(fortnite_Font.Length);
		Marshal.Copy(fortnite_Font, 0, intPtr, fortnite_Font.Length);
		uint pcFonts = 0u;
		Gdi32.AddFontMemResourceEx(intPtr, (uint)fortnite_Font.Length, IntPtr.Zero, ref pcFonts);
		customFonts.AddMemoryFont(intPtr, fortnite_Font.Length);
		fortniteFont = new Font(customFonts.Families[0], 12f);
		LoadButterflyServers();
		refreshTimer = new System.Windows.Forms.Timer();
		refreshTimer.Interval = 5000;
		refreshTimer.Tick += (object? s, EventArgs e2) =>
		{
			if (!serverConnectionFailed)
			{
				LoadButterflyServers();
			}
		};
		refreshTimer.Start();
	}

	private async Task LoadButterflyServers()
	{
		await LoadButterflyServersSemaphore.WaitAsync();
		try
		{
			if (isFirstLoad)
			{
				Butterfly_Server_DataGridView.Rows.Clear();
				int rowIndex = Butterfly_Server_DataGridView.Rows.Add();
				Butterfly_Server_DataGridView.Rows[rowIndex].Cells[0].Value = "Fetching server list...";
				Butterfly_Server_DataGridView.Rows[rowIndex].DefaultCellStyle.Font = new Font(Butterfly_Server_DataGridView.DefaultCellStyle.Font, FontStyle.Italic);
				isFirstLoad = false;
			}
			butterflyServerWebsocket = new ClientWebSocket();
			CancellationTokenSource cts = new CancellationTokenSource(5000);
			await butterflyServerWebsocket.ConnectAsync(new Uri("ws://66.94.99.109:6969"), cts.Token);
			ArraySegment<byte> buffer = new ArraySegment<byte>(new byte[2048]);
			WebSocketReceiveResult result = await butterflyServerWebsocket.ReceiveAsync(buffer, cts.Token);
			string message = Encoding.UTF8.GetString(buffer.Array, 0, result.Count);
			Butterfly_Server_DataGridView.DefaultCellStyle.Font = new Font(Butterfly_Server_DataGridView.DefaultCellStyle.Font, FontStyle.Regular);
			if (Butterfly_Server_DataGridView.IsHandleCreated)
			{
				BeginInvoke(() =>
				{
					UpdateDataGridView(message);
				});
				if (butterflyServerWebsocket.State == WebSocketState.Open)
				{
					await butterflyServerWebsocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done receiving data", cts.Token);
				}
			}
		}
		catch (Exception)
		{
			serverConnectionFailed = true;
			if (Butterfly_Server_DataGridView.IsHandleCreated)
			{
				Butterfly_Server_DataGridView.Rows.Clear();
				int rowIndex2 = Butterfly_Server_DataGridView.Rows.Add();
				Butterfly_Server_DataGridView.Rows[rowIndex2].Cells[0].Value = "Cannot fetch servers";
			}
		}
		finally
		{
			LoadButterflyServersSemaphore.Release();
		}
	}

	private bool CanUpdateUI()
	{
		if (Butterfly_Server_DataGridView.IsDisposed)
		{
			return false;
		}
		if (!Butterfly_Server_DataGridView.IsHandleCreated)
		{
			return false;
		}
		if (IsDisposed || !IsHandleCreated)
		{
			return false;
		}
		return true;
	}

	private async void UpdateDataGridView(string message)
	{
		if (Butterfly_Server_DataGridView.IsDisposed)
		{
			return;
		}
		for (int i = Butterfly_Server_DataGridView.Rows.Count - 1; i >= 0; i--)
		{
			string cellValue = Butterfly_Server_DataGridView.Rows[i].Cells[0].Value?.ToString();
			if (cellValue == "Fetching server list..." || cellValue == "No Servers")
			{
				Butterfly_Server_DataGridView.Rows.RemoveAt(i);
			}
		}
		JObject data = JObject.Parse(message);
		JToken butterflyServerList = data["butterflyServerList"];
		if (butterflyServerList == null || !butterflyServerList.HasValues)
		{
			Butterfly_Server_DataGridView.Rows.Clear();
			int rowIndex = Butterfly_Server_DataGridView.Rows.Add();
			Butterfly_Server_DataGridView.Rows[rowIndex].Cells[0].Value = "No Servers";
			return;
		}
		bool validServerFound = false;
		List<string> updatedServers = new List<string>();
		foreach (JProperty server in (IEnumerable<JToken>)butterflyServerList)
		{
			JObject serverObject = (JObject)server.Value;
			if (!serverObject.ContainsKey("name") || !serverObject.ContainsKey("ip") || !serverObject.ContainsKey("port") || !serverObject.ContainsKey("version") || !serverObject.ContainsKey("mode") || !serverObject.ContainsKey("status") || !serverObject.ContainsKey("players"))
			{
				continue;
			}
			validServerFound = true;
			string serverButterflyName = server.Name;
			string serverName = (string?)serverObject["name"];
			string serverIP = (string?)serverObject["ip"];
			string serverPort = (string?)serverObject["port"];
			string serverVersion = (string?)serverObject["version"];
			string serverMode = (string?)serverObject["mode"];
			string serverStatus = (string?)serverObject["status"];
			string serverPlayers = (string?)serverObject["players"];
			butterflyServerDictionary[serverButterflyName] = serverIP + ":" + serverPort;
			DataGridViewRow row = Butterfly_Server_DataGridView.Rows.Cast<DataGridViewRow>().FirstOrDefault((DataGridViewRow r) => r.Cells["HostName"].Value?.ToString() == serverButterflyName);
			if (row != null)
			{
				row.Cells["ServerName"].Value = serverName;
				row.Cells["ServerMode"].Value = serverMode;
				row.Cells["ServerVersion"].Value = serverVersion;
				row.Cells["ServerStatus"].Value = serverStatus;
				row.Cells["ServerPlayers"].Value = serverPlayers;
			}
			else
			{
				string pingValue = "??";
				int rowIndex2 = Butterfly_Server_DataGridView.Rows.Add(serverName, serverButterflyName, serverMode, serverVersion, serverStatus, serverPlayers, pingValue);
				row = Butterfly_Server_DataGridView.Rows[rowIndex2];
				row.Cells["Connect"].Value = "Join Server";
				row.Cells["Connect"].Style.BackColor = Color.FromArgb(243, 249, 44);
				row.Cells["Connect"].Style.SelectionBackColor = Color.FromArgb(243, 249, 44);
				row.Cells["Connect"].Style.Font = fortniteFont;
			}
			if (!string.IsNullOrWhiteSpace(serverIP))
			{
				string pingValue2 = "??";
				try
				{
					Ping pingSender = new Ping();
					PingReply reply = await pingSender.SendPingAsync(serverIP, 1000);
					if (reply.Status == IPStatus.Success)
					{
						pingValue2 = reply.RoundtripTime.ToString();
					}
				}
				catch
				{
					pingValue2 = "??";
				}
				if (CanUpdateUI())
				{
					BeginInvoke(() =>
					{
						if (Butterfly_Server_DataGridView.Columns.Contains("ServerPing"))
						{
							row.Cells["ServerPing"].Value = pingValue2;
						}
					});
				}
			}
			updatedServers.Add(serverButterflyName);
		}
		for (int i2 = Butterfly_Server_DataGridView.Rows.Count - 1; i2 >= 0; i2--)
		{
			DataGridViewRow row2 = Butterfly_Server_DataGridView.Rows[i2];
			string serverButterflyName2 = row2.Cells["HostName"].Value?.ToString();
			if (!updatedServers.Contains(serverButterflyName2))
			{
				Butterfly_Server_DataGridView.Rows.RemoveAt(i2);
			}
		}
		if (!validServerFound && Butterfly_Server_DataGridView.Rows.Count == 0)
		{
			Butterfly_Server_DataGridView.Rows.Clear();
			int rowIndex3 = Butterfly_Server_DataGridView.Rows.Add();
			Butterfly_Server_DataGridView.Rows[rowIndex3].Cells[0].Value = "No Servers";
		}
	}

	private async void Butterfly_Server_DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex < 0 || e.ColumnIndex != Butterfly_Server_DataGridView.Columns["Connect"].Index)
		{
			return;
		}
		DataGridViewRow row = Butterfly_Server_DataGridView.Rows[e.RowIndex];
		string serverButterflyName = (string)row.Cells["HostName"].Value;
		string serverName = (string)row.Cells["ServerName"].Value;
		string serverStatus = (string)row.Cells["ServerStatus"].Value;
		string serverVersion = (string)row.Cells["ServerVersion"].Value;
		if (string.IsNullOrWhiteSpace(serverStatus) || serverName == "No Servers" || serverName == "Fetching server list...")
		{
			return;
		}
		if (serverStatus == "Starting Server..." || serverStatus == "Joinable")
		{
			string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			string butterflyLauncherFolderPath = Path.Combine(appDataPath, "ButterflyLauncher");
			string connectPath = Path.Combine(butterflyLauncherFolderPath, "butterfly_serverConnect.txt");
			if (butterflyServerDictionary.TryGetValue(serverButterflyName, out string serverIpPort))
			{
				joiningServerJoin = serverIpPort ?? "";
				string matchingVersion = GetMatchingVersion(serverVersion);
				joiningServerVersion = serverVersion;
				if (ManageProcesses.fortniteGameID != -1)
				{
					if (ManageProcesses.gameVersion != serverVersion)
					{
						if (matchingVersion == "Unknown")
						{
							DialogResult wrongVersionUnavailable = MessageBox.Show($"Version Mismatch Detected!\n\nServer Version: {serverVersion}\nYour Version: {ManageProcesses.gameVersion}\n\nYou will not be able to connect to a server with a different version. Do you still want to continue?", "Version Mismatch", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
							if (wrongVersionUnavailable == DialogResult.Yes)
							{
								File.WriteAllText(connectPath, joiningServerJoin);
								Close();
							}
							return;
						}
						DialogResult wrongVersionAvailable = MessageBox.Show($"Version Mismatch Detected!\n\nServer Version: {serverVersion}\nYour Version: {ManageProcesses.gameVersion}\n\nYou have the required version, {serverVersion}, installed on your computer. Would you like to switch to the correct version and join the server?", "Version Mismatch", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
						if (wrongVersionAvailable == DialogResult.Yes)
						{
							Process fortniteGameProcess = Process.GetProcessById(ManageProcesses.fortniteGameID);
							try
							{
								fortniteGameProcess.Kill();
							}
							catch
							{
							}
							await Task.Delay(1000);
							Close();
							homeForm.JoinServer(matchingVersion);
							ManageProcesses.bJoinFromBrowser = true;
						}
					}
					else
					{
						File.WriteAllText(connectPath, joiningServerJoin);
						Close();
					}
				}
				else
				{
					if (matchingVersion == "Unknown")
					{
						using HttpClient httpClient = new HttpClient();
						Dictionary<string, object> dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(await httpClient.GetStringAsync("https://pastebin.com/raw/BvQtASRr"));
						if (dict.ContainsKey(serverVersion))
						{
							DialogResult dialogResult = MessageBox.Show("It appears you don't have version " + serverVersion + ", but it is available for download through the Butterfly Launcher!\n\nWould you like to download it now?", "Version Available!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
							if (dialogResult != DialogResult.Yes)
							{
								return;
							}
							ManageProcesses.bServerBrowserDownload = true;
							ManageProcesses.ServerBrowserVersionToDownload = serverVersion;
							Close();
							bool isDownloadBuildsOpen = false;
							DownloadBuildsForm downloadBuildsForm = null;
							foreach (Form form in Application.OpenForms)
							{
								if (form.GetType() == typeof(DownloadBuildsForm))
								{
									isDownloadBuildsOpen = true;
									downloadBuildsForm = (DownloadBuildsForm)form;
									break;
								}
							}
							if (!isDownloadBuildsOpen)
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
							return;
						}
						MessageBox.Show("ERROR: You cannot join the " + serverName + " server, because you don't have version " + serverVersion, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (serverStatus == "Starting Server...")
					{
						DialogResult startEarlyResult = MessageBox.Show($"The '{serverName}' server is still getting ready for players to join...\n\nWould you like to start launching Fortnite {serverVersion} now?", "Start Game?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
						if (startEarlyResult == DialogResult.Yes)
						{
							Close();
							homeForm.JoinServer(matchingVersion);
							ManageProcesses.bJoinFromBrowser = true;
						}
					}
					else if (serverStatus == "Joinable")
					{
						Close();
						homeForm.JoinServer(matchingVersion);
						ManageProcesses.bJoinFromBrowser = true;
					}
				}
			}
			else
			{
				MessageBox.Show("ERROR: Could not get server IP address & port number", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else if (serverStatus == "Game In-Progress")
		{
			MessageBox.Show("ERROR: You cannot join a Fortnite game that's already started", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public static string GetMatchingVersion(string serverVersion)
	{
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher"))
		{
			if (registryKey != null && registryKey.GetValue("ButterflyLauncher_InstalledVersions") is string[] array)
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(new string[1] { " | " }, StringSplitOptions.None);
					if (array3.Length == 2 && array3[1].Equals(serverVersion, StringComparison.OrdinalIgnoreCase))
					{
						return array3[0];
					}
				}
			}
		}
		return "Unknown";
	}

	private void MultiplayerMenu_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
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
			Close();
			matchmakingForm.Location = new Point(num, num2);
			matchmakingForm.Show();
		}
		else
		{
			Close();
			matchmakingForm.BringToFront();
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
		homeForm.Location = new Point(Location.X - (homeForm.Width - Width) / 2, Location.Y - (homeForm.Height - Height) / 2);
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
		if (flag)
		{
			matchmakingForm.Location = new Point(Location.X - (matchmakingForm.Width - Width) / 2, Location.Y - (matchmakingForm.Height - Height) / 2);
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		if (DwmSetWindowAttribute(Handle, 19, new int[1] { 1 }, 4) != 0)
		{
			DwmSetWindowAttribute(Handle, 20, new int[1] { 1 }, 4);
		}
	}

	private async void ServerBrowser_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			await butterflyServerWebsocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Form closing", CancellationToken.None);
			LoadButterflyServersSemaphore.Release();
		}
		catch
		{
		}
		if (refreshTimer != null)
		{
			refreshTimer.Stop();
			refreshTimer = null;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.ServerBrowserForm));
		this.serverBrowser_Header_Label = new System.Windows.Forms.Label();
		this.aboutServerBrowser1_Label = new System.Windows.Forms.Label();
		this.aboutServerBrowser2_Label = new System.Windows.Forms.Label();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.ServerBrowser_Dash_Label = new System.Windows.Forms.Label();
		this.MultiplayerMenu_Link = new System.Windows.Forms.LinkLabel();
		this.Butterfly_Server_DataGridView = new Guna.UI2.WinForms.Guna2DataGridView();
		this.ServerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.HostName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ServerMode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ServerVersion = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ServerStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ServerPlayers = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ServerPing = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Connect = new System.Windows.Forms.DataGridViewButtonColumn();
		this.ServerBrowserHeader_Panel = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Butterfly_Server_DataGridView).BeginInit();
		this.ServerBrowserHeader_Panel.SuspendLayout();
		base.SuspendLayout();
		this.serverBrowser_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.serverBrowser_Header_Label.Font = new System.Drawing.Font("Arial", 16.301888f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.serverBrowser_Header_Label.ForeColor = System.Drawing.Color.White;
		this.serverBrowser_Header_Label.Location = new System.Drawing.Point(18, 23);
		this.serverBrowser_Header_Label.Name = "serverBrowser_Header_Label";
		this.serverBrowser_Header_Label.Size = new System.Drawing.Size(788, 30);
		this.serverBrowser_Header_Label.TabIndex = 1004;
		this.serverBrowser_Header_Label.Text = "Butterfly Server Browser";
		this.aboutServerBrowser1_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.aboutServerBrowser1_Label.AutoSize = true;
		this.aboutServerBrowser1_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.aboutServerBrowser1_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.aboutServerBrowser1_Label.ForeColor = System.Drawing.Color.White;
		this.aboutServerBrowser1_Label.Location = new System.Drawing.Point(0, 0);
		this.aboutServerBrowser1_Label.Margin = new System.Windows.Forms.Padding(0);
		this.aboutServerBrowser1_Label.Name = "aboutServerBrowser1_Label";
		this.aboutServerBrowser1_Label.Size = new System.Drawing.Size(617, 18);
		this.aboutServerBrowser1_Label.TabIndex = 1005;
		this.aboutServerBrowser1_Label.Text = "A list of publically available Fortnite servers, each one powered by the Butterfly Launcher!\r\n";
		this.aboutServerBrowser2_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.aboutServerBrowser2_Label.AutoSize = true;
		this.aboutServerBrowser2_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.aboutServerBrowser2_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.aboutServerBrowser2_Label.ForeColor = System.Drawing.Color.White;
		this.aboutServerBrowser2_Label.Location = new System.Drawing.Point(0, 23);
		this.aboutServerBrowser2_Label.Margin = new System.Windows.Forms.Padding(0);
		this.aboutServerBrowser2_Label.Name = "aboutServerBrowser2_Label";
		this.aboutServerBrowser2_Label.Size = new System.Drawing.Size(647, 18);
		this.aboutServerBrowser2_Label.TabIndex = 1006;
		this.aboutServerBrowser2_Label.Text = "This list is automatically updated and maintained by ProHenis. Add your server to the list here\r\n";
		this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel1.ColumnCount = 4;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.Controls.Add(this.ServerBrowser_Dash_Label, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.aboutServerBrowser2_Label, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.MultiplayerMenu_Link, 2, 1);
		this.tableLayoutPanel1.Controls.Add(this.aboutServerBrowser1_Label, 0, 0);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(9, 39);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 2;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.Size = new System.Drawing.Size(1335, 46);
		this.tableLayoutPanel1.TabIndex = 1007;
		this.ServerBrowser_Dash_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.ServerBrowser_Dash_Label.AutoSize = true;
		this.ServerBrowser_Dash_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ServerBrowser_Dash_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ServerBrowser_Dash_Label.ForeColor = System.Drawing.Color.White;
		this.ServerBrowser_Dash_Label.Location = new System.Drawing.Point(647, 23);
		this.ServerBrowser_Dash_Label.Margin = new System.Windows.Forms.Padding(0);
		this.ServerBrowser_Dash_Label.Name = "ServerBrowser_Dash_Label";
		this.ServerBrowser_Dash_Label.Size = new System.Drawing.Size(13, 18);
		this.ServerBrowser_Dash_Label.TabIndex = 1008;
		this.ServerBrowser_Dash_Label.Text = "-";
		this.MultiplayerMenu_Link.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.MultiplayerMenu_Link.AutoSize = true;
		this.MultiplayerMenu_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.MultiplayerMenu_Link.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.MultiplayerMenu_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.MultiplayerMenu_Link.Location = new System.Drawing.Point(660, 23);
		this.MultiplayerMenu_Link.Margin = new System.Windows.Forms.Padding(0);
		this.MultiplayerMenu_Link.Name = "MultiplayerMenu_Link";
		this.MultiplayerMenu_Link.Size = new System.Drawing.Size(91, 18);
		this.MultiplayerMenu_Link.TabIndex = 1009;
		this.MultiplayerMenu_Link.TabStop = true;
		this.MultiplayerMenu_Link.Text = "Start Server";
		this.MultiplayerMenu_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.MultiplayerMenu_Link_LinkClicked);
		this.Butterfly_Server_DataGridView.AllowUserToAddRows = false;
		this.Butterfly_Server_DataGridView.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.White;
		this.Butterfly_Server_DataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this.Butterfly_Server_DataGridView.BackgroundColor = System.Drawing.Color.FromArgb(20, 21, 27);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(100, 88, 255);
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Butterfly_Server_DataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.Butterfly_Server_DataGridView.ColumnHeadersHeight = 35;
		this.Butterfly_Server_DataGridView.Columns.AddRange(this.ServerName, this.HostName, this.ServerMode, this.ServerVersion, this.ServerStatus, this.ServerPlayers, this.ServerPing, this.Connect);
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Butterfly_Server_DataGridView.DefaultCellStyle = dataGridViewCellStyle3;
		this.Butterfly_Server_DataGridView.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
		this.Butterfly_Server_DataGridView.Location = new System.Drawing.Point(12, 118);
		this.Butterfly_Server_DataGridView.MultiSelect = false;
		this.Butterfly_Server_DataGridView.Name = "Butterfly_Server_DataGridView";
		this.Butterfly_Server_DataGridView.ReadOnly = true;
		this.Butterfly_Server_DataGridView.RowHeadersVisible = false;
		this.Butterfly_Server_DataGridView.RowHeadersWidth = 45;
		this.Butterfly_Server_DataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		this.Butterfly_Server_DataGridView.RowTemplate.Height = 27;
		this.Butterfly_Server_DataGridView.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Butterfly_Server_DataGridView.Size = new System.Drawing.Size(1348, 535);
		this.Butterfly_Server_DataGridView.TabIndex = 1008;
		this.Butterfly_Server_DataGridView.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
		this.Butterfly_Server_DataGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
		this.Butterfly_Server_DataGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
		this.Butterfly_Server_DataGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
		this.Butterfly_Server_DataGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
		this.Butterfly_Server_DataGridView.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.Butterfly_Server_DataGridView.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.Butterfly_Server_DataGridView.ThemeStyle.HeaderStyle.Height = 35;
		this.Butterfly_Server_DataGridView.ThemeStyle.ReadOnly = true;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.Height = 27;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
		this.Butterfly_Server_DataGridView.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
		this.Butterfly_Server_DataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Butterfly_Server_DataGridView_CellContentClick);
		this.ServerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.ServerName.DataPropertyName = "ServerName";
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerName.DefaultCellStyle = dataGridViewCellStyle4;
		this.ServerName.HeaderText = "Server Name";
		this.ServerName.MinimumWidth = 6;
		this.ServerName.Name = "ServerName";
		this.ServerName.ReadOnly = true;
		this.HostName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.HostName.DataPropertyName = "HostName";
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
		this.HostName.DefaultCellStyle = dataGridViewCellStyle5;
		this.HostName.HeaderText = "Hosted By";
		this.HostName.MinimumWidth = 6;
		this.HostName.Name = "HostName";
		this.HostName.ReadOnly = true;
		this.ServerMode.DataPropertyName = "ServerMode";
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerMode.DefaultCellStyle = dataGridViewCellStyle6;
		this.ServerMode.HeaderText = "Mode";
		this.ServerMode.MinimumWidth = 6;
		this.ServerMode.Name = "ServerMode";
		this.ServerMode.ReadOnly = true;
		this.ServerVersion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.ServerVersion.DataPropertyName = "ServerVersion";
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerVersion.DefaultCellStyle = dataGridViewCellStyle7;
		this.ServerVersion.HeaderText = "Version";
		this.ServerVersion.MinimumWidth = 6;
		this.ServerVersion.Name = "ServerVersion";
		this.ServerVersion.ReadOnly = true;
		this.ServerStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.ServerStatus.DataPropertyName = "ServerStatus";
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerStatus.DefaultCellStyle = dataGridViewCellStyle8;
		this.ServerStatus.HeaderText = "Status";
		this.ServerStatus.MinimumWidth = 6;
		this.ServerStatus.Name = "ServerStatus";
		this.ServerStatus.ReadOnly = true;
		this.ServerPlayers.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.ServerPlayers.DataPropertyName = "ServerPlayers";
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerPlayers.DefaultCellStyle = dataGridViewCellStyle9;
		this.ServerPlayers.HeaderText = "Players";
		this.ServerPlayers.MinimumWidth = 6;
		this.ServerPlayers.Name = "ServerPlayers";
		this.ServerPlayers.ReadOnly = true;
		this.ServerPing.DataPropertyName = "ServerPing";
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.Black;
		this.ServerPing.DefaultCellStyle = dataGridViewCellStyle10;
		this.ServerPing.HeaderText = "Ping";
		this.ServerPing.MinimumWidth = 6;
		this.ServerPing.Name = "ServerPing";
		this.ServerPing.ReadOnly = true;
		this.Connect.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Connect.DataPropertyName = "Connect";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
		dataGridViewCellStyle11.BackColor = System.Drawing.Color.Transparent;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Burbank Big Cd Bk", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.Black;
		this.Connect.DefaultCellStyle = dataGridViewCellStyle11;
		this.Connect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Connect.HeaderText = "Connect";
		this.Connect.MinimumWidth = 6;
		this.Connect.Name = "Connect";
		this.Connect.ReadOnly = true;
		this.Connect.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Connect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Connect.Text = "";
		this.ServerBrowserHeader_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ServerBrowserHeader_Panel.Controls.Add(this.tableLayoutPanel1);
		this.ServerBrowserHeader_Panel.Location = new System.Drawing.Point(12, 15);
		this.ServerBrowserHeader_Panel.Name = "ServerBrowserHeader_Panel";
		this.ServerBrowserHeader_Panel.Size = new System.Drawing.Size(1348, 90);
		this.ServerBrowserHeader_Panel.TabIndex = 1009;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(1371, 669);
		base.Controls.Add(this.Butterfly_Server_DataGridView);
		base.Controls.Add(this.serverBrowser_Header_Label);
		base.Controls.Add(this.ServerBrowserHeader_Panel);
		this.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "ServerBrowserForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Server Browser";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ServerBrowser_FormClosing);
		base.Load += new System.EventHandler(this.ServerBrowser_Load);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Butterfly_Server_DataGridView).EndInit();
		this.ServerBrowserHeader_Panel.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
