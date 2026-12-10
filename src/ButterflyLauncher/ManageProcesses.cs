using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ButterflyLauncher;

internal class ManageProcesses
{
	public Process fortniteGame;

	public Process fortniteServer;

	public Process fortniteSingleplayerServer;

	public static int fortniteGameID = -1;

	public static int fortniteServerID = -1;

	public static int fortniteSingleplayerServerID = -1;

	public static string gameVersion = "";

	public static string gameEngine = "";

	public static bool bGameInjected;

	public static bool bGameJoinReady;

	public static bool bJoinFromBrowser;

	public static bool bServerInjected;

	public static bool bSingleplayerGameStarted;

	public static bool bSingleplayerServerInjected;

	public static bool bServerBrowserDownload;

	public static string ServerBrowserVersionToDownload = "";

	public static string serverButterflyName = "";

	public static string serverButterflyUsername = "";

	public static string serverButterflyPassword = "";

	public static string serverVersion = "";

	public static string serverIP = "";

	public Thread FortniteClientThread;

	public static bool fnCheckClient = false;

	public Thread FortniteDiscoverableServerThread;

	public static bool fnCheckDiscoverableServer = false;

	public static bool bServerDiscoverable = false;

	public static bool bAutoRestartServer = false;

	public static bool bServerIsStarting = false;

	public static bool bServerIsRestarting = false;

	public static bool bServerWasStarted = false;

	public static bool bServerHeartbeatStarted = false;

	public static bool bServerStartMessageSent = false;

	public static bool bUsingButterflyProjectReboot = false;

	public Thread FortniteProcessesThread;

	public static bool fnCheckProcesses = false;

	private ClientWebSocket sendServerWebsocket = new ClientWebSocket();

	private ClientWebSocket sendServerHeartbeatWebsocket = new ClientWebSocket();

	private static Uri butterflyServerURI = new Uri("ws://66.94.99.109:6969");

	public static string current_fortPath = "";

	public static string current_FLauncherPath = "";

	public static string current_EACPath = "";

	public static string current_serverArgs = "";

	public static string current_serverType = "";

	public static string current_serverHostUsername = "";

	public static string current_serverHostPassword = "";

	public static string current_serverName = "";

	public static string current_serverPort = "";

	public Panel current_serverStatus_Panel = new Panel();

	public Label current_serverStatusLabel = new Label();

	public Guna2Button current_startServer = new Guna2Button();

	public static bool bUseCustomIP;

	public static string serverCustomIP = "";

	public static string userGamemode = "Solos";

	public static string serverPlayersRequired = "2";

	public static string serverSiphon = "0";

	public static string serverParachute = "10000";

	public static bool bServerInfiniteMaterials = false;

	public static bool bServerInfiniteAmmo = false;

	public static bool bServerRedeploy;

	public static bool bServerRespawning;

	private const int SW_RESTORE = 9;

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	public void KillProcess(int processId)
	{
		try
		{
			Process processById = Process.GetProcessById(processId);
			processById.Kill();
		}
		catch
		{
		}
	}

	private Task UpdateStatusUI(Label statusLabel, Panel statusPanel, Guna2Button button, string labelText, string buttonText)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		if (statusLabel.IsHandleCreated)
		{
			statusLabel.BeginInvoke(async () =>
			{
				statusLabel.Text = labelText;
				statusLabel.Left = (statusPanel.Width - statusLabel.Width) / 2;
				button.Text = buttonText;
				await Task.Delay(750);
				tcs.SetResult(result: true);
			});
		}
		else
		{
			tcs.SetResult(result: true);
		}
		return tcs.Task;
	}

	public async Task LaunchDependencies(string FLauncherPath, string EACPath)
	{
		bool FLauncherRunning = IsProcessRunning("FortniteLauncher");
		bool EACRunning = IsProcessRunning("FortniteClient-Win64-Shipping_EAC");
		Process[] epicLauncher = Process.GetProcessesByName("EpicGamesLauncher");
		Process[] array = epicLauncher;
		foreach (Process process in array)
		{
			process.Kill();
		}
		if (!FLauncherRunning)
		{
			Process F_Launcher = new Process
			{
				StartInfo = 
				{
					FileName = FLauncherPath
				}
			};
			if (File.Exists(FLauncherPath))
			{
				try
				{
					F_Launcher.Start();
					Suspend.SuspendProcess("FortniteLauncher");
				}
				catch (Exception)
				{
				}
			}
		}
		if (EACRunning)
		{
			return;
		}
		Process EAC = new Process
		{
			StartInfo = 
			{
				FileName = EACPath
			}
		};
		if (File.Exists(EACPath))
		{
			try
			{
				EAC.Start();
				Suspend.SuspendProcess("FortniteClient-Win64-Shipping_EAC");
			}
			catch (Exception)
			{
			}
		}
		static bool IsProcessRunning(string processName)
		{
			return Process.GetProcessesByName(processName).Length != 0;
		}
	}

	public async Task LaunchFortnite(string fortPath, string FLauncherPath, string EACPath, string arguments, string clientLogin, string clientPassword, Panel homeStatusPanel, Label homeStatusLabel, Guna2Button playButton, string gameMode, string proHenisVersion)
	{
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Checking Fortnite Version...", "PLEASE WAIT...");
		string thisGameVersion = await FortniteVersionFinder(fortPath);
		if (thisGameVersion.StartsWith("ERROR"))
		{
			gameVersion = "Unknown";
			gameEngine = "Unknown";
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "WARNING: Could not get Fortnite build. Continuing anyway...", "PLEASE WAIT...");
		}
		else
		{
			string[] gameInfo = thisGameVersion.Split('|');
			if (gameInfo.Length >= 3)
			{
				string version = gameInfo[0].Split(':')[1].Trim();
				string build = gameInfo[1].Split(':')[1].Trim();
				string engineVersion = gameInfo[2].Split(':')[1].Trim();
				gameVersion = version + " [" + build + "]";
				gameEngine = engineVersion;
				await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully detected Fortnite v" + version, "PLEASE WAIT...");
			}
		}
		if (gameMode == "ProHenis Servers")
		{
			if (!proHenisVersion.Contains("Offline") && !proHenisVersion.Contains("Online") && !proHenisVersion.Contains("Unknown"))
			{
				if (!(gameVersion != proHenisVersion))
				{
					await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successful Fortnite build match!", "PLEASE WAIT...");
				}
				else
				{
					DialogResult wrongVersion = MessageBox.Show("WARNING: The Fortnite version you are launching is different than the one ProHenis is playing\n\nAre you sure you want to continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
					if (wrongVersion == DialogResult.No)
					{
						await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: Fortnite build didn't match the version ProHenis is playing", "DISMISS");
						return;
					}
				}
			}
			string backendIP = "server.prohenis.com";
			string backendPort = "8080";
			RegistryKey butterflylauncher_backendURLKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
			butterflylauncher_backendURLKey.SetValue("ButterflyLauncher_BackendURL", backendIP);
			MatchmakingForm.backendHostURL = backendIP;
			RegistryKey butterflylauncher_backendPortKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
			butterflylauncher_backendPortKey.SetValue("ButterflyLauncher_BackendPort", backendPort);
			MatchmakingForm.backendHostPort = backendPort;
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Verifying Butterfly credentials...", "PLEASE WAIT...");
			if (!(await VerifyButterflyCredentials(clientLogin, clientPassword)))
			{
				await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: Could not verify Butterfly credentials", "DISMISS");
				return;
			}
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully verified Butterfly account!", "PLEASE WAIT...");
			RegistryKey butterflylauncher_prohenisUsernameKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
			butterflylauncher_prohenisUsernameKey.SetValue("ButterflyLauncher_ProHenisServerUsername", serverButterflyUsername);
			RegistryKey butterflylauncher_prohenisPasswordKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
			butterflylauncher_prohenisPasswordKey.SetValue("ButterflyLauncher_ProHenisServerPassword", serverButterflyPassword);
		}
		else
		{
			UpdateContentPages(gameMode);
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Checking Backend Connection...", "PLEASE WAIT...");
			bool clientBackendResult = false;
			await Task.Run(async () =>
			{
				clientBackendResult = await CheckBackend(gameMode);
			});
			if (!clientBackendResult)
			{
				await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: Could not connect to backend", "DISMISS");
				return;
			}
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully connected to backend!", "PLEASE WAIT...");
		}
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Waiting for Fortnite to start... (please wait)", "PLEASE WAIT...");
		string logsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Logs");
		string gameOutputFile = Path.Combine(logsFolder, "game_output.txt");
		StreamWriter gameWriter = new StreamWriter(gameOutputFile);
		string gameLineOutput = "";
		string gameLine;
		await Task.Run(() =>
		{
			LaunchDependencies(FLauncherPath, EACPath);
			bGameInjected = false;
			bGameJoinReady = false;
			fortniteGame = new Process();
			fortniteGame.StartInfo.FileName = fortPath;
			fortniteGame.StartInfo.Arguments = arguments;
			fortniteGame.StartInfo.RedirectStandardOutput = true;
			fortniteGame.StartInfo.UseShellExecute = false;
			fortniteGame.EnableRaisingEvents = true;
			fortniteGame.Exited += (object? sender, EventArgs e) =>
			{
				gameWriter.Close();
				gameWriter.Dispose();
			};
			fortniteGame.OutputDataReceived += async (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					gameLine = e.Data;
					gameWriter.WriteLine(gameLine);
					gameLineOutput = gameLineOutput + gameLine + Environment.NewLine;
					if (!SettingsForm.bNoConsoleInjection)
					{
						if (!bGameInjected && gameLine.Contains("CheckComplete UpdateSuccess"))
						{
							Injector.InjectDLL(SettingsForm.ConsoleDLLPath, fortniteGame.Id);
							Injector.InjectDLL(ManageDependencies.memoryFixDLLPath, fortniteGame.Id);
							Injector.InjectDLL(ManageDependencies.connectDLLPath, fortniteGame.Id);
							bGameInjected = true;
						}
						if (bJoinFromBrowser)
						{
							string autoJoinMatch = ((gameEngine == "4.16.0" || gameEngine == "4.19.0") ? "HandlePartyResetForFrontend exit" : ((!(gameEngine == "4.20.0") && !(gameEngine == "4.21.0") && !(gameEngine == "4.22.0") && !(gameEngine == "4.23.0") && !(gameEngine == "4.24.0") && !(gameEngine == "4.25.0") && !(gameEngine == "4.26.0")) ? "ProHenisIsTheBestFortnitePlayerToEverExist" : "GetHealthyGamingData"));
							if (bGameInjected && !bGameJoinReady && bJoinFromBrowser && gameLine.Contains(autoJoinMatch))
							{
								string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
								string butterflyLauncherFolderPath = Path.Combine(appDataPath, "ButterflyLauncher");
								string logsFolderPath = Path.Combine(butterflyLauncherFolderPath, "Logs");
								string connectPath = Path.Combine(logsFolderPath, "butterfly_serverConnect.txt");
								File.WriteAllText(connectPath, ServerBrowserForm.joiningServerJoin);
								bGameJoinReady = true;
								bJoinFromBrowser = false;
							}
						}
					}
				}
			};
			fortniteGame.Start();
			fortniteGame.BeginOutputReadLine();
		});
		fortniteGameID = fortniteGame.Id;
		FortniteClientThread = new Thread(() =>
		{
			CheckClient(playButton, homeStatusPanel, homeStatusLabel, gameMode);
		});
		fnCheckClient = true;
		FortniteClientThread.Start();
		FortniteProcessesThread = new Thread(() =>
		{
			CheckFortniteProcesses();
		});
		fnCheckProcesses = true;
		FortniteProcessesThread.Start();
		if (!SettingsForm.bNoBackendInjection)
		{
			Injector.InjectDLL(SettingsForm.BackendDLLPath, fortniteGame.Id);
		}
	}

	public async Task LaunchServer(string fortPath, string FLauncherPath, string EACPath, string serverArgs, string serverType, string serverHostUsername, string serverHostPassword, string serverName, string serverPort, bool thisServerDiscoverable, bool bIsThisARestart, Panel serverStatus_Panel, Label serverStatusLabel, Guna2Button startServer)
	{
		if (!bIsThisARestart)
		{
			await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Preparing Server... (please wait)", "PLEASE WAIT...");
			string gameMode = "Server";
			if (bServerDiscoverable)
			{
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking for Butterfly Launcher updates...", "PLEASE WAIT...");
				Home.proHenisCheckForUpdate = true;
				Home home_form = new Home();
				home_form.CheckForUpdate();
				if (Home.latestVersion > Home.installedVersion)
				{
					MessageBox.Show("ERROR: You are using an outdated version of the Butterfly Launcher\n\nPlease update to the latest version of the Butterfly Launcher to start a discoverable server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Outdated Butterfly Launcher", "DISMISS");
					bServerIsStarting = false;
					return;
				}
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Your Butterfly Launcher is up-to-date!", "PLEASE WAIT...");
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Verifying Butterfly credentials...", "PLEASE WAIT...");
				if (!(await VerifyButterflyCredentials(serverButterflyUsername, serverButterflyPassword)))
				{
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Could not verify Butterfly credentials", "DISMISS");
					bServerIsStarting = false;
					return;
				}
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully verified Butterfly account!", "PLEASE WAIT...");
				RegistryKey butterflylauncher_prohenisUsernameKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
				butterflylauncher_prohenisUsernameKey.SetValue("ButterflyLauncher_ProHenisServerUsername", serverButterflyUsername);
				RegistryKey butterflylauncher_prohenisPasswordKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
				butterflylauncher_prohenisPasswordKey.SetValue("ButterflyLauncher_ProHenisServerPassword", serverButterflyPassword);
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking Butterfly Servers...", "PLEASE WAIT...");
				string butterflyServersWebsocket = "ws://66.94.99.109:6969";
				if (!(await isButterflyServersWebsocketRunning(butterflyServersWebsocket)))
				{
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Could not connect to Butterfly servers", "DISMISS");
					bServerIsStarting = false;
					return;
				}
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully connected to Butterfly servers!", "PLEASE WAIT...");
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking if server port is open...", "PLEASE WAIT...");
				if (bUseCustomIP)
				{
					serverIP = serverCustomIP;
				}
				else
				{
					serverIP = GetPublicIPAddress();
				}
				if (IsPortInUse(serverIP, serverPort))
				{
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully connected to game server port!", "PLEASE WAIT...");
				}
				else
				{
					DialogResult serverPortFailedResult = MessageBox.Show($"WARNING: Port {serverPort} does not appear to be open at IP: {serverIP}\n\nThis means that people outside of your local network will not be able to join your server.\n\nDo you want to continue starting the server anyway?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
					if (serverPortFailedResult == DialogResult.No)
					{
						await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Port " + serverPort + " is not open", "DISMISS");
						bServerIsStarting = false;
						return;
					}
				}
			}
			if (bUsingButterflyProjectReboot)
			{
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking if build is compatible...", "PLEASE WAIT...");
				bool isProjectRebootCompatibleResult = false;
				await Task.Run(async () =>
				{
					isProjectRebootCompatibleResult = await isProjectRebootCompatible(fortPath);
					await Task.Delay(1000);
				});
				if (isProjectRebootCompatibleResult)
				{
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully verified build compatibility!", "PLEASE WAIT...");
				}
				else
				{
					DialogResult continueAnywayResult = MessageBox.Show("WARNING: This Fortnite build cannot be hosted using the default Project Reboot game server dll. If you continue & try to load into a game, it will crash\n\nDo you want to continue launching it anyway?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
					if (continueAnywayResult == DialogResult.No)
					{
						await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: This Fortnite build is not compatible", "DISMISS");
						bServerIsStarting = false;
						return;
					}
				}
			}
			await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking Fortnite Version...", "PLEASE WAIT...");
			string thisServerVersion = await FortniteVersionFinder(fortPath);
			if (thisServerVersion.StartsWith("ERROR"))
			{
				serverVersion = "Unknown";
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "WARNING: Could not get Fortnite build. Continuing anyway...", "PLEASE WAIT...");
			}
			else
			{
				string[] serverInfo = thisServerVersion.Split('|');
				if (serverInfo.Length >= 3)
				{
					string version = serverInfo[0].Split(':')[1].Trim();
					string build = serverInfo[1].Split(':')[1].Trim();
					serverInfo[2].Split(':')[1].Trim();
					serverVersion = version + " [" + build + "]";
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully detected Fortnite v" + version, "PLEASE WAIT...");
				}
			}
			if (serverType == "Headless Game Server")
			{
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Performing Headless Patch...", "PLEASE WAIT...");
				bool serverPatchResult = false;
				await Task.Run(async () =>
				{
					serverPatchResult = await Headless_Patch(fortPath);
					await Task.Delay(1000);
				});
				if (!serverPatchResult)
				{
					await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Could not patch Fortnite executeable", "DISMISS");
					bServerIsStarting = false;
					return;
				}
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully applied headless patch!", "PLEASE WAIT...");
			}
			bool serverBackendResult = false;
			await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Checking Backend Connection...", "PLEASE WAIT...");
			await Task.Run(async () =>
			{
				serverBackendResult = await CheckBackend(gameMode);
				await Task.Delay(1000);
			});
			if (!serverBackendResult)
			{
				await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "ERROR: Could not connect to backend", "DISMISS");
				bServerIsStarting = false;
				return;
			}
			await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Successfully connected to backend!", "PLEASE WAIT...");
			await UpdateStatusUI(serverStatusLabel, serverStatus_Panel, startServer, "Waiting for server to start... (please wait)", "PLEASE WAIT...");
			MatchmakingForm matchmaking_form = new MatchmakingForm();
			matchmaking_form.LoadMatchmakingHostIP();
			matchmaking_form.LoadMatchmakingHostPort();
			current_fortPath = fortPath;
			current_FLauncherPath = FLauncherPath;
			current_EACPath = EACPath;
			current_serverArgs = serverArgs;
			current_serverType = serverType;
			current_serverHostUsername = serverHostUsername;
			current_serverHostPassword = serverHostPassword;
			current_serverName = serverName;
			current_serverPort = serverPort;
			current_serverStatus_Panel = serverStatus_Panel;
			current_serverStatusLabel = serverStatusLabel;
			current_startServer = startServer;
		}
		string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		Path.Combine(appDataPath, "ButterflyLauncher");
		string logsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Logs");
		string butterflyServerStatusPath = Path.Combine(logsFolder, "butterfly_serverStatus.json");
		string serverOutputFile = Path.Combine(logsFolder, "server_output.txt");
		StreamWriter serverWriter = new StreamWriter(serverOutputFile);
		string serverLineOutput = "";
		string serverLine;
		await Task.Run(() =>
		{
			LaunchDependencies(FLauncherPath, EACPath);
			bServerInjected = false;
			fortniteServer = new Process();
			fortniteServer.StartInfo.FileName = fortPath;
			fortniteServer.StartInfo.Arguments = serverArgs;
			fortniteServer.StartInfo.RedirectStandardOutput = true;
			fortniteServer.StartInfo.UseShellExecute = false;
			fortniteServer.StartInfo.CreateNoWindow = true;
			fortniteServer.EnableRaisingEvents = true;
			fortniteServer.Exited += (object? sender, EventArgs e) =>
			{
				serverWriter.Close();
				serverWriter.Dispose();
			};
			fortniteServer.OutputDataReceived += async (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					serverLine = e.Data;
					serverWriter.WriteLine(serverLine);
					serverLineOutput = serverLineOutput + serverLine + Environment.NewLine;
					if (!SettingsForm.bNoConsoleInjection && !bServerInjected && serverLine.Contains("CheckComplete UpdateSuccess"))
					{
						Injector.InjectDLL(MatchmakingForm.serverDLLPath, fortniteServer.Id);
						Injector.InjectDLL(ManageDependencies.memoryFixDLLPath, fortniteServer.Id);
						bServerInjected = true;
					}
				}
			};
			fortniteServer.Start();
			fortniteServer.BeginOutputReadLine();
		});
		fortniteServerID = fortniteServer.Id;
		bServerIsStarting = false;
		bServerWasStarted = true;
		if (thisServerDiscoverable)
		{
			FortniteDiscoverableServerThread = new Thread(() =>
			{
				CheckDiscoverableServer();
			});
			fnCheckDiscoverableServer = true;
			FortniteDiscoverableServerThread.Start();
		}
		FortniteProcessesThread = new Thread(() =>
		{
			CheckFortniteProcesses();
		});
		fnCheckProcesses = true;
		FortniteProcessesThread.Start();
		if (!SettingsForm.bNoBackendInjection)
		{
			Injector.InjectDLL(SettingsForm.BackendDLLPath, fortniteServer.Id);
		}
		if (!Directory.Exists(logsFolder))
		{
			Directory.CreateDirectory(logsFolder);
		}
		if (File.Exists(butterflyServerStatusPath))
		{
			File.Delete(butterflyServerStatusPath);
		}
		if (!thisServerDiscoverable)
		{
			return;
		}
		string serverRespawning = "";
		string serverRedeploying = "";
		string serverStatus;
		string serverMode;
		string serverPlayers;
		string serverRestart;
		string serverInfiniteMaterials;
		string serverInfiniteAmmo;
		if (bUsingButterflyProjectReboot)
		{
			serverStatus = "Starting Server...";
			serverMode = userGamemode;
			serverPlayers = "0";
			serverRestart = (bAutoRestartServer ? "true" : "false");
			serverInfiniteMaterials = (bServerInfiniteMaterials ? "true" : "false");
			serverInfiniteAmmo = (bServerInfiniteAmmo ? "true" : "false");
			serverRespawning = (bServerRespawning ? "true" : "false");
			serverRedeploying = (bServerRedeploy ? "true" : "false");
		}
		else
		{
			serverStatus = "Starting Server...";
			serverMode = "Solos";
			serverPlayers = "Unknown";
			serverRestart = "false";
			serverInfiniteMaterials = "Unknown";
			serverInfiniteAmmo = "Unknown";
		}
		if (!File.Exists(butterflyServerStatusPath))
		{
			Directory.CreateDirectory(logsFolder);
			JObject serverStatusJSON = new JObject(new JProperty("FORTNITE_SERVER_UPDATE", new JObject(new JProperty("serverStatus", serverStatus), new JProperty("serverMode", serverMode), new JProperty("serverPlayers", serverPlayers), new JProperty("serverRestart", serverRestart), new JProperty("userMode", userGamemode), new JProperty("serverPlayersRequired", serverPlayersRequired), new JProperty("userInfiniteMaterials", serverInfiniteMaterials), new JProperty("userInfiniteAmmo", serverInfiniteAmmo), new JProperty("userSiphon", serverSiphon), new JProperty("userParachute", serverParachute), new JProperty("userRespawning", serverRespawning), new JProperty("userRedeploy", serverRedeploying))));
			File.WriteAllText(butterflyServerStatusPath, serverStatusJSON.ToString());
		}
		while (!bServerInjected)
		{
			await Task.Delay(1000);
		}
		if (!bServerStartMessageSent)
		{
			try
			{
				int startServerMaxRetries = 3;
				int startServerRetries = 0;
				var startServerMessage = new
				{
					FORTNITE_SERVER_START = new
					{
						serverButterflyName, serverButterflyUsername, serverButterflyPassword, serverName, serverIP, serverPort, serverVersion, serverStatus, serverMode, serverPlayers,
						serverRestart, serverPlayersRequired
					}
				};
				string startServerMessageString = JsonConvert.SerializeObject(startServerMessage);
				byte[] startServerMessageBytes = Encoding.UTF8.GetBytes(startServerMessageString);
				while (startServerRetries < startServerMaxRetries && !bServerStartMessageSent)
				{
					try
					{
						if (sendServerWebsocket.State != WebSocketState.Open)
						{
							await sendServerWebsocket.ConnectAsync(butterflyServerURI, CancellationToken.None);
						}
						await sendServerWebsocket.SendAsync(new ArraySegment<byte>(startServerMessageBytes), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
						bServerStartMessageSent = true;
					}
					catch (Exception)
					{
						startServerRetries++;
						if (startServerRetries == startServerMaxRetries)
						{
							MessageBox.Show("ERROR: Your server information could not be sent to the Butterfly server\n\nPlease contact Butterfly Support in the ProHenis Discord server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							sendServerWebsocket.Dispose();
							sendServerWebsocket = new ClientWebSocket();
						}
						goto IL_1fb3;
					}
					break;
					IL_1fb3:
					await Task.Delay(1000);
				}
			}
			catch (Exception)
			{
			}
		}
		if (bUsingButterflyProjectReboot)
		{
			while (fortniteServerID != -1)
			{
				try
				{
					string jsonText = File.ReadAllText(butterflyServerStatusPath);
					JObject json = JObject.Parse(jsonText);
					string lastServerStatus = (string?)json["FORTNITE_SERVER_UPDATE"]["serverStatus"];
					string lastServerMode = (string?)json["FORTNITE_SERVER_UPDATE"]["serverMode"];
					string lastServerPlayers = (string?)json["FORTNITE_SERVER_UPDATE"]["serverPlayers"];
					if (lastServerStatus != serverStatus || lastServerMode != serverMode || lastServerPlayers != serverPlayers)
					{
						serverStatus = lastServerStatus;
						serverMode = lastServerMode;
						serverPlayers = lastServerPlayers;
						var updateServerMessage = new
						{
							FORTNITE_SERVER_UPDATE = new { serverButterflyName, serverButterflyUsername, serverButterflyPassword, serverStatus, serverMode, serverPlayers }
						};
						string updateServerMessageString = JsonConvert.SerializeObject(updateServerMessage);
						byte[] updateServerMessageBytes = Encoding.UTF8.GetBytes(updateServerMessageString);
						int updateServerMaxRetries = 3;
						int updateServerRetries = 0;
						while (updateServerRetries < updateServerMaxRetries)
						{
							try
							{
								if (sendServerWebsocket.State != WebSocketState.Open)
								{
									await sendServerWebsocket.ConnectAsync(butterflyServerURI, CancellationToken.None);
								}
								await sendServerWebsocket.SendAsync(new ArraySegment<byte>(updateServerMessageBytes), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
							}
							catch (Exception)
							{
								updateServerRetries++;
								if (updateServerRetries == updateServerMaxRetries)
								{
									MessageBox.Show("ERROR: Your server information could not be sent to the Butterfly server\n\nPlease contact Butterfly Support in the ProHenis Discord server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
								else
								{
									sendServerWebsocket.Dispose();
									sendServerWebsocket = new ClientWebSocket();
								}
								goto IL_239b;
							}
							break;
							IL_239b:
							await Task.Delay(1000);
						}
					}
				}
				catch (Exception)
				{
				}
				await Task.Delay(2000);
			}
		}
		else
		{
			if (bAutoRestartServer)
			{
				return;
			}
			while (fortniteServerID != -1)
			{
				try
				{
					string jsonText2 = File.ReadAllText(butterflyServerStatusPath);
					JObject json2 = JObject.Parse(jsonText2);
					string latestServerStatus = (string?)json2["FORTNITE_SERVER_UPDATE"]["serverStatus"];
					string latestServerMode = (string?)json2["FORTNITE_SERVER_UPDATE"]["serverMode"];
					if (latestServerStatus != serverStatus || latestServerMode != serverMode)
					{
						serverStatus = latestServerStatus;
						serverMode = latestServerMode;
						var updateServerMessage2 = new
						{
							FORTNITE_SERVER_UPDATE = new { serverButterflyName, serverButterflyUsername, serverButterflyPassword, serverStatus, serverMode, serverPlayers }
						};
						string updateServerMessageString2 = JsonConvert.SerializeObject(updateServerMessage2);
						byte[] updateServerMessageBytes2 = Encoding.UTF8.GetBytes(updateServerMessageString2);
						int updateServerMaxRetries2 = 3;
						int updateServerRetries2 = 0;
						while (updateServerRetries2 < updateServerMaxRetries2)
						{
							try
							{
								if (sendServerWebsocket.State != WebSocketState.Open)
								{
									await sendServerWebsocket.ConnectAsync(butterflyServerURI, CancellationToken.None);
								}
								await sendServerWebsocket.SendAsync(new ArraySegment<byte>(updateServerMessageBytes2), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
							}
							catch (Exception)
							{
								updateServerRetries2++;
								if (updateServerRetries2 == updateServerMaxRetries2)
								{
									MessageBox.Show("ERROR: Your server information could not be sent to the Butterfly server\n\nPlease contact Butterfly Support in the ProHenis Discord server", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
								else
								{
									sendServerWebsocket.Dispose();
									sendServerWebsocket = new ClientWebSocket();
								}
								goto IL_27de;
							}
							break;
							IL_27de:
							await Task.Delay(2000);
						}
					}
				}
				catch (Exception)
				{
				}
				await Task.Delay(2000);
			}
		}
	}

	public static string GetPublicIPAddress()
	{
		try
		{
			return new WebClient().DownloadString("http://ipv4.icanhazip.com").Replace("\\r\\n", "").Replace("\\n", "")
				.Trim();
		}
		catch (Exception ex)
		{
			MessageBox.Show("ERROR: Could not fetch your public IPv4 address: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return "ERROR";
		}
	}

	private async Task<bool> isButterflyServersWebsocketRunning(string uri)
	{
		using ClientWebSocket ws = new ClientWebSocket();
		try
		{
			CancellationTokenSource cts = new CancellationTokenSource();
			cts.CancelAfter(3000);
			await ws.ConnectAsync(new Uri(uri), cts.Token);
			return true;
		}
		catch (Exception)
		{
			MessageBox.Show("ERROR: Could not connect to Butterfly servers", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
	}

	public async Task<bool> VerifyButterflyCredentials(string serverHostUsername, string serverHostPassword)
	{
		using HttpClient client = new HttpClient();
		client.Timeout = TimeSpan.FromSeconds(3.0);
		client.BaseAddress = new Uri("http://66.94.99.109:8080");
		client.DefaultRequestHeaders.Accept.Clear();
		client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		byte[] byteArray = Encoding.ASCII.GetBytes("yourClientId:yourClientSecret");
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
		FormUrlEncodedContent content = new FormUrlEncodedContent(new KeyValuePair<string, string>[3]
		{
			new KeyValuePair<string, string>("grant_type", "password"),
			new KeyValuePair<string, string>("username", serverHostUsername),
			new KeyValuePair<string, string>("password", serverHostPassword)
		});
		try
		{
			HttpResponseMessage response = await client.PostAsync("/account/api/oauth/token", content);
			if (response.IsSuccessStatusCode)
			{
				dynamic responseData = JsonConvert.DeserializeObject(await response.Content.ReadAsStringAsync());
				serverButterflyName = responseData.displayName;
				return true;
			}
			MessageBox.Show("ERROR: Your Butterfly login credentials are invalid.\n\nPlease try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		catch (Exception)
		{
			MessageBox.Show("ERROR: A problem occurred trying to verify your Butterfly account credentials", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
	}

	public async Task<string> GetButterflyUsername(string serverHostUsername, string serverHostPassword)
	{
		using HttpClient client = new HttpClient();
		byte[] byteArray = Encoding.ASCII.GetBytes(serverHostUsername + ":" + serverHostPassword);
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
		dynamic responseObject = JsonConvert.DeserializeObject<object>(await (await client.PostAsync("http://66.94.99.109:8080/account/api/oauth/token", new StringContent("{\"grant_type\":\"password\"}", Encoding.UTF8, "application/json"))).Content.ReadAsStringAsync());
		return responseObject.username;
	}

	public async Task LaunchSingleplayer(string fortPath, string FLauncherPath, string EACPath, string gameClientArgs, string singleplayerServerArgs, string launchConsoleDLL, string launchBackendDLL, string serverDLLPath, Panel homeStatusPanel, Label homeStatusLabel, Guna2Button playButton, string gameMode)
	{
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Checking if build is singleplayer compatible...", "PLEASE WAIT...");
		bool isProjectRebootCompatibleResult = false;
		await Task.Run(async () =>
		{
			isProjectRebootCompatibleResult = await isProjectRebootCompatible(fortPath);
			await Task.Delay(1000);
		});
		if (isProjectRebootCompatibleResult)
		{
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully verified build compatibility!", "PLEASE WAIT...");
		}
		else
		{
			DialogResult continueAnywayResult = MessageBox.Show("WARNING: This Fortnite build cannot be played in singleplayer mode, which means if you try to load into a game, it will crash\n\nDo you want to continue launching it anyway?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (continueAnywayResult == DialogResult.No)
			{
				await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: This Fortnite build is not compatible with singleplayer", "DISMISS");
				return;
			}
		}
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Performing Headless Patch...", "PLEASE WAIT...");
		bool singleplayerPatchResult = false;
		await Task.Run(async () =>
		{
			singleplayerPatchResult = await Headless_Patch(fortPath);
			await Task.Delay(1000);
		});
		if (!singleplayerPatchResult)
		{
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: Could not patch Fortnite executeable", "DISMISS");
			return;
		}
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully applied headless patch!", "PLEASE WAIT...");
		string matchmakingIP = "127.0.0.1";
		string matchmakingPort = "7777";
		string backendIP = "127.0.0.1";
		string backendPort = "3551";
		RegistryKey butterflylauncher_backendURLKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		butterflylauncher_backendURLKey.SetValue("ButterflyLauncher_BackendURL", backendIP);
		MatchmakingForm.backendHostURL = backendIP;
		RegistryKey butterflylauncher_backendPortKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		butterflylauncher_backendPortKey.SetValue("ButterflyLauncher_BackendPort", backendPort);
		MatchmakingForm.backendHostPort = backendPort;
		string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "Config", "config.ini");
		if (!File.Exists(configPath))
		{
			MessageBox.Show("ERROR: Backend files could not be found.\nPlease try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ManageDependencies manage_dependencies = new ManageDependencies();
			manage_dependencies.CheckLawin();
			return;
		}
		string[] configLines = File.ReadAllLines(configPath);
		for (int i = 0; i < configLines.Length; i++)
		{
			if (configLines[i].StartsWith("hostip="))
			{
				configLines[i] = "hostip=" + matchmakingIP;
			}
			else if (configLines[i].StartsWith("hostport="))
			{
				configLines[i] = "hostport=" + matchmakingPort;
			}
		}
		File.WriteAllLines(configPath, configLines);
		UpdateContentPages(gameMode);
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Checking Backend Connection...", "PLEASE WAIT...");
		bool singleplayerBackendResult = false;
		await Task.Run(async () =>
		{
			singleplayerBackendResult = await CheckBackend(gameMode);
			await Task.Delay(1000);
		});
		if (!singleplayerBackendResult)
		{
			await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "ERROR: Could not connect to backend", "DISMISS");
			return;
		}
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Successfully connected to backend!", "PLEASE WAIT...");
		await UpdateStatusUI(homeStatusLabel, homeStatusPanel, playButton, "Waiting for singleplayer to start... (please wait)", "PLEASE WAIT...");
		string logsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Logs");
		if (!Directory.Exists(logsFolder))
		{
			Directory.CreateDirectory(logsFolder);
		}
		string singleplayerServerOutputFile = Path.Combine(logsFolder, "singleplayer_server_output.txt");
		StreamWriter singleplayerServerWriter = new StreamWriter(singleplayerServerOutputFile);
		string singleplayerServerLineOutput = "";
		string singleplayerServerLine;
		await Task.Run(() =>
		{
			LaunchDependencies(FLauncherPath, EACPath);
			bSingleplayerServerInjected = false;
			fortniteSingleplayerServer = new Process();
			fortniteSingleplayerServer.StartInfo.FileName = fortPath;
			fortniteSingleplayerServer.StartInfo.Arguments = singleplayerServerArgs;
			fortniteSingleplayerServer.StartInfo.RedirectStandardOutput = true;
			fortniteSingleplayerServer.StartInfo.UseShellExecute = false;
			fortniteSingleplayerServer.EnableRaisingEvents = true;
			fortniteSingleplayerServer.Exited += (object? sender, EventArgs e) =>
			{
				singleplayerServerWriter.Close();
				singleplayerServerWriter.Dispose();
			};
			fortniteSingleplayerServer.OutputDataReceived += async (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					singleplayerServerLine = e.Data;
					singleplayerServerWriter.WriteLine(singleplayerServerLine);
					singleplayerServerLineOutput = singleplayerServerLineOutput + singleplayerServerLine + Environment.NewLine;
					if (!bSingleplayerServerInjected && singleplayerServerLine.Contains("CheckComplete UpdateSuccess"))
					{
						Injector.InjectDLL(ManageDependencies.singleplayerDLLPath, fortniteSingleplayerServer.Id);
						Injector.InjectDLL(ManageDependencies.memoryFixDLLPath, fortniteSingleplayerServer.Id);
						bSingleplayerServerInjected = true;
					}
				}
			};
			fortniteSingleplayerServer.Start();
			fortniteSingleplayerServer.BeginOutputReadLine();
		});
		fortniteSingleplayerServerID = fortniteSingleplayerServer.Id;
		string[] singleplayerLines = File.ReadAllLines(ManageDependencies.singleplayerINIPath);
		for (int i2 = 0; i2 < singleplayerLines.Length; i2++)
		{
			if (singleplayerLines[i2].StartsWith("give_item"))
			{
				singleplayerLines[i2] = "give_item = ";
				break;
			}
		}
		File.WriteAllLines(ManageDependencies.singleplayerINIPath, singleplayerLines);
		if (!SettingsForm.bNoBackendInjection)
		{
			Injector.InjectDLL(launchBackendDLL, fortniteSingleplayerServer.Id);
		}
		FortniteClientThread = new Thread(() =>
		{
			CheckClient(playButton, homeStatusPanel, homeStatusLabel, gameMode);
		});
		fnCheckClient = true;
		FortniteClientThread.Start();
		FortniteProcessesThread = new Thread(() =>
		{
			CheckFortniteProcesses();
		});
		fnCheckProcesses = true;
		FortniteProcessesThread.Start();
		while (!bSingleplayerServerInjected)
		{
			await Task.Delay(1000);
		}
		if (!bSingleplayerServerInjected)
		{
			return;
		}
		string singleplayerGameOutputFile = Path.Combine(logsFolder, "singleplayer_game_output.txt");
		StreamWriter singleplayerGameWriter = new StreamWriter(singleplayerGameOutputFile);
		string singleplayerGameLineOutput = "";
		string singleplayerGameLine;
		await Task.Run(() =>
		{
			LaunchDependencies(FLauncherPath, EACPath);
			bGameInjected = false;
			bGameJoinReady = false;
			fortniteGame = new Process();
			fortniteGame.StartInfo.FileName = fortPath;
			fortniteGame.StartInfo.Arguments = gameClientArgs;
			fortniteGame.StartInfo.RedirectStandardOutput = true;
			fortniteGame.StartInfo.UseShellExecute = false;
			fortniteGame.EnableRaisingEvents = true;
			fortniteGame.Exited += (object? sender, EventArgs e) =>
			{
				singleplayerGameWriter.Close();
				singleplayerGameWriter.Dispose();
			};
			fortniteGame.OutputDataReceived += async (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					singleplayerGameLine = e.Data;
					singleplayerGameWriter.WriteLine(singleplayerGameLine);
					singleplayerGameLineOutput = singleplayerGameLineOutput + singleplayerGameLine + Environment.NewLine;
					if (!bGameInjected && singleplayerGameLine.Contains("CheckComplete UpdateSuccess"))
					{
						Injector.InjectDLL(SettingsForm.ConsoleDLLPath, fortniteGame.Id);
						Injector.InjectDLL(ManageDependencies.memoryFixDLLPath, fortniteGame.Id);
						Injector.InjectDLL(ManageDependencies.connectDLLPath, fortniteGame.Id);
						bGameInjected = true;
					}
					string autoJoinMatch = ((gameEngine == "4.16.0" || gameEngine == "4.19.0") ? "HandlePartyResetForFrontend exit" : ((!(gameEngine == "4.20.0") && !(gameEngine == "4.21.0") && !(gameEngine == "4.22.0") && !(gameEngine == "4.23.0") && !(gameEngine == "4.24.0") && !(gameEngine == "4.25.0") && !(gameEngine == "4.26.0") && !(gameEngine == "4.26.1") && !(gameEngine == "5.0.1")) ? "ProHenisIsTheBestFortnitePlayerToEverExist" : "GetHealthyGamingData"));
					if (bGameInjected && !bGameJoinReady && singleplayerGameLine.Contains(autoJoinMatch))
					{
						string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
						string butterflyLauncherFolderPath = Path.Combine(appDataPath, "ButterflyLauncher");
						string logsFolderPath = Path.Combine(butterflyLauncherFolderPath, "Logs");
						string connectPath = Path.Combine(logsFolderPath, "butterfly_serverConnect.txt");
						File.WriteAllText(connectPath, "127.0.0.1");
						bGameJoinReady = true;
					}
				}
			};
			fortniteGame.Start();
			fortniteGame.BeginOutputReadLine();
		});
		fortniteGameID = fortniteGame.Id;
		if (!SettingsForm.bNoBackendInjection)
		{
			Injector.InjectDLL(launchBackendDLL, fortniteGame.Id);
		}
		bSingleplayerGameStarted = true;
	}

	public async Task StartLawin()
	{
		if (Process.GetProcessesByName("lawin_server.exe").Length != 0)
		{
			return;
		}
		await Task.Run(() =>
		{
			if (MatchmakingForm.backendHostURL == "127.0.0.1" && MatchmakingForm.backendHostPort == "3551")
			{
				if (!SettingsForm.bNoBackendProcess)
				{
					if (!SettingsForm.bDetachedBackend)
					{
						string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
						string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Logs");
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						string path = Path.Combine(text, "backend_output.txt");
						Directory.SetCurrentDirectory(Environment.GetEnvironmentVariable("LocalAppData") + "\\ButterflyLauncher\\Lawin");
						Process process = new Process();
						process.StartInfo.FileName = "lawin_server.exe";
						process.StartInfo.UseShellExecute = false;
						process.StartInfo.CreateNoWindow = true;
						process.StartInfo.RedirectStandardOutput = true;
						process.Start();
						using StreamWriter streamWriter = new StreamWriter(path);
						streamWriter.Write(process.StandardOutput.ReadToEnd());
						return;
					}
					if (SettingsForm.bDetachedBackend)
					{
						Directory.SetCurrentDirectory(Environment.GetEnvironmentVariable("LocalAppData") + "\\ButterflyLauncher\\Lawin");
						Process process2 = new Process();
						process2.StartInfo.FileName = "lawin_server.exe";
						process2.StartInfo.UseShellExecute = false;
						process2.StartInfo.CreateNoWindow = false;
						process2.Start();
					}
				}
				else if (!SettingsForm.bNoBackendProcess)
				{
				}
			}
		});
	}

	public async Task<bool> CheckBackend(string gameMode)
	{
		bool isPortInUse = IsPortInUse(MatchmakingForm.backendHostURL, MatchmakingForm.backendHostPort);
		if (MatchmakingForm.backendHostURL == "127.0.0.1" && MatchmakingForm.backendHostPort == "3551")
		{
			if (!SettingsForm.bNoBackendProcess)
			{
				if (isPortInUse)
				{
					if (!IsProcessRunning("lawin_server"))
					{
						DialogResult result = MessageBox.Show("Another process is already running on port 3551\n\nDo you want to continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
						if (result == DialogResult.No)
						{
							return false;
						}
					}
				}
				else
				{
					StartLawin();
				}
			}
		}
		else if (!isPortInUse)
		{
			string errorMessage = ((gameMode == "ProHenis Servers") ? "ERROR: Could not connect to ProHenis backend.\n\nPlease try again." : $"ERROR: Could not connect to the following backend:\n\nBackend IP: {MatchmakingForm.backendHostURL}\nBackend Port: {MatchmakingForm.backendHostPort}\n\nIf you don't need to connect to a custom backend, reset your backend settings & try again.");
			MessageBox.Show(errorMessage, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		return true;
		static bool IsProcessRunning(string processName)
		{
			return Process.GetProcessesByName(processName).Length != 0;
		}
	}

	public static bool IsPortInUse(string host, string port)
	{
		bool result = false;
		try
		{
			using TcpClient tcpClient = new TcpClient();
			IAsyncResult asyncResult = tcpClient.BeginConnect(host, int.Parse(port), null, null);
			if (asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1.0)))
			{
				tcpClient.EndConnect(asyncResult);
				result = true;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public async Task<bool> Headless_Patch(string fortPath)
	{
		byte[] find = new byte[112]
		{
			45, 0, 105, 0, 110, 0, 118, 0, 105, 0,
			116, 0, 101, 0, 115, 0, 101, 0, 115, 0,
			115, 0, 105, 0, 111, 0, 110, 0, 32, 0,
			45, 0, 105, 0, 110, 0, 118, 0, 105, 0,
			116, 0, 101, 0, 102, 0, 114, 0, 111, 0,
			109, 0, 32, 0, 45, 0, 112, 0, 97, 0,
			114, 0, 116, 0, 121, 0, 95, 0, 106, 0,
			111, 0, 105, 0, 110, 0, 105, 0, 110, 0,
			102, 0, 111, 0, 95, 0, 116, 0, 111, 0,
			107, 0, 101, 0, 110, 0, 32, 0, 45, 0,
			114, 0, 101, 0, 112, 0, 108, 0, 97, 0,
			121, 0
		};
		byte[] replace = new byte[112]
		{
			45, 0, 108, 0, 111, 0, 103, 0, 32, 0,
			45, 0, 110, 0, 111, 0, 115, 0, 112, 0,
			108, 0, 97, 0, 115, 0, 104, 0, 32, 0,
			45, 0, 110, 0, 111, 0, 115, 0, 111, 0,
			117, 0, 110, 0, 100, 0, 32, 0, 45, 0,
			110, 0, 117, 0, 108, 0, 108, 0, 114, 0,
			104, 0, 105, 0, 32, 0, 45, 0, 117, 0,
			115, 0, 101, 0, 111, 0, 108, 0, 100, 0,
			105, 0, 116, 0, 101, 0, 109, 0, 99, 0,
			97, 0, 114, 0, 100, 0, 115, 0, 32, 0,
			32, 0, 32, 0, 32, 0, 32, 0, 32, 0,
			32, 0
		};
		byte[] fileBytes = await File.ReadAllBytesAsync(fortPath);
		int replacedIndex = IndexOfSequence(fileBytes, replace);
		if (replacedIndex != -1)
		{
			return true;
		}
		int searchIndex = IndexOfSequence(fileBytes, find);
		if (searchIndex == -1)
		{
			return false;
		}
		int maxAttempts = 3;
		for (int currentAttempt = 1; currentAttempt <= maxAttempts; currentAttempt++)
		{
			try
			{
				ReplaceBytes(fileBytes, searchIndex, replace);
				await File.WriteAllBytesAsync(fortPath, fileBytes);
				return true;
			}
			catch
			{
				await Task.Delay(1000);
			}
		}
		return false;
	}

	private static int IndexOfSequence(byte[] source, byte[] pattern)
	{
		int i = 0;
		int num = 0;
		for (; i < source.Length; i++)
		{
			if (num >= pattern.Length)
			{
				break;
			}
			if (source[i] == pattern[num])
			{
				num++;
				continue;
			}
			i -= num;
			num = 0;
		}
		if (num == pattern.Length)
		{
			return i - pattern.Length;
		}
		return -1;
	}

	private static void ReplaceBytes(byte[] source, int index, byte[] replacement)
	{
		for (int i = 0; i < replacement.Length; i++)
		{
			source[index + i] = replacement[i];
		}
	}

	public async Task<string> FortniteVersionFinder(string fortPath)
	{
		return await Task.Run(() =>
		{
			byte[] array = File.ReadAllBytes(fortPath);
			byte[] array2 = new byte[30]
			{
				80, 0, 114, 0, 111, 0, 100, 0, 117, 0,
				99, 0, 116, 0, 86, 0, 101, 0, 114, 0,
				115, 0, 105, 0, 111, 0, 110, 0, 0, 0
			};
			int num = FindLastIndexOfPattern(array, array2);
			if (num != -1)
			{
				byte[] array3 = new byte[12];
				Array.Copy(array, num + array2.Length, array3, 0, 12);
				string source = Encoding.Unicode.GetString(array3);
				byte[] array4 = new byte[9] { 0, 45, 0, 67, 0, 76, 0, 45, 0 };
				int num2 = -1;
				for (int num3 = array.Length - array4.Length; num3 >= 0; num3--)
				{
					bool flag = true;
					for (int i = 0; i < array4.Length; i++)
					{
						if (array[num3 + i] != array4[i])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						byte b = array[num3 + array4.Length];
						if (b >= 48 && b <= 57)
						{
							num2 = num3;
							break;
						}
					}
				}
				string source2 = "";
				string text = "";
				if (num2 == -1)
				{
					int num4 = Array.IndexOf(array, (byte)45, num + array2.Length);
					if (num4 == -1)
					{
						return "ERROR: Could not get version (buildLastIndex = -1, 2D not found)";
					}
					int num5 = Array.IndexOf(array, (byte)43, num4);
					if (num5 == -1)
					{
						return "ERROR: Could not get version (buildLastIndex = -1, 2B not found)";
					}
					byte[] array5 = new byte[num5 - num4 - 1];
					Array.Copy(array, num4 + 1, array5, 0, num5 - num4 - 1);
					text = Encoding.BigEndianUnicode.GetString(array5);
				}
				else
				{
					int num6 = Array.LastIndexOf(array, (byte)45, num2);
					if (num6 == -1)
					{
						return "ERROR: Could not get version (2D not found)";
					}
					byte[] array6 = new byte[num2 - num6 - 1];
					Array.Copy(array, num6 + 1, array6, 0, num2 - num6 - 1);
					source2 = Encoding.BigEndianUnicode.GetString(array6);
					byte[] array7 = new byte[16];
					Array.Copy(array, num2 + array4.Length, array7, 0, 16);
					text = Encoding.Unicode.GetString(array7);
				}
				if (text.Contains("2870186"))
				{
					source2 = "OT6.5";
				}
				if (text.Contains("3541083"))
				{
					source2 = "1.2";
				}
				if (text.Contains("3700114"))
				{
					source2 = "1.7.2";
				}
				if (text.Contains("3724489"))
				{
					source2 = "1.8";
				}
				if (text.Contains("3729133"))
				{
					source2 = "1.8.1";
				}
				if (text.Contains("3741772"))
				{
					source2 = "1.8.2";
				}
				if (text.Contains("3757339"))
				{
					source2 = "1.9";
				}
				if (text.Contains("3757339"))
				{
					source2 = "1.9";
				}
				if (text.Contains("3775276"))
				{
					source2 = "1.9.1";
				}
				if (text.Contains("3790078"))
				{
					source2 = "1.10";
				}
				if (text.Contains("3807424"))
				{
					source2 = "1.11";
				}
				if (text.Contains("3825894"))
				{
					source2 = "2.1.0";
				}
				if (text.Contains("3841827"))
				{
					source2 = "2.2.0";
				}
				if (text.Contains("3847564"))
				{
					source2 = "2.3.0";
				}
				if (text.Contains("3858292"))
				{
					source2 = "2.4.0";
				}
				if (text.Contains("3870737"))
				{
					source2 = "2.4.2";
				}
				source2 = new string(source2.Where((char c) => (c >= ' ' && c <= '~') || char.IsDigit(c)).ToArray());
				text = new string(text.Where((char c) => (c >= ' ' && c <= '~') || char.IsDigit(c)).ToArray());
				source = new string(source.Where((char c) => (c >= ' ' && c <= '~') || char.IsDigit(c)).ToArray());
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher", writable: true);
				string text2 = source2 + " [" + text + "]";
				if (registryKey != null)
				{
					string[] array8 = (string[])registryKey.GetValue("ButterflyLauncher_InstalledVersions");
					for (int num7 = 0; num7 < array8.Length; num7++)
					{
						if (array8[num7].Trim().StartsWith(Home.fortFolder, StringComparison.OrdinalIgnoreCase))
						{
							string text3 = array8[num7].Split('|')[1].Trim();
							if (text3 != text2)
							{
								array8[num7] = Home.fortFolder + " | " + text2;
								registryKey.SetValue("ButterflyLauncher_InstalledVersions", array8);
							}
							break;
						}
					}
				}
				return $"Version: {source2} | Build: {text} | Engine Version: {source}";
			}
			return "ERROR: Could not get version (versionLastIndex = -1)";
		});
	}

	private static int FindLastIndexOfPattern(byte[] source, byte[] pattern)
	{
		int num = source.Length;
		int num2 = pattern.Length;
		for (int num3 = num - num2; num3 >= 0; num3--)
		{
			bool flag = true;
			for (int i = 0; i < num2; i++)
			{
				if (source[num3 + i] != pattern[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return num3;
			}
		}
		return -1;
	}

	public async Task<bool> isProjectRebootCompatible(string fortPath)
	{
		int min = 4008490;
		int max = 15341163;
		int[] outsideBuildExceptions = new int[3] { 3807424, 17004569, 18675304 };
		int[] insideBuildExceptions = new int[7] { 4424678, 4461277, 4476098, 4526925, 4543176, 4573096, 4573279 };
		string versionInfo = await FortniteVersionFinder(fortPath);
		if (versionInfo.StartsWith("ERROR"))
		{
			return false;
		}
		string[] splitInfo = versionInfo.Split('|');
		string buildNumberStr = splitInfo[1].Split(':')[1].Trim();
		gameEngine = splitInfo[2].Split(':')[1].Trim();
		if (int.TryParse(buildNumberStr, out var buildNumber))
		{
			return (buildNumber >= min && buildNumber <= max && !Enumerable.Contains(insideBuildExceptions, buildNumber)) || Enumerable.Contains(outsideBuildExceptions, buildNumber);
		}
		return false;
	}

	public void UpdateContentPages(string gamemode)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		string path = Path.Combine(folderPath, "ButterflyLauncher", "Lawin", "responses", "contentpages.json");
		JObject jObject = JObject.Parse(File.ReadAllText(path));
		if (gamemode == "Singleplayer")
		{
			JObject jObject2 = JObject.Parse("\r\n            {\r\n                'emergencynotice': {\r\n                    'news': {\r\n                        '_type': 'Battle Royale News',\r\n                        'messages': [\r\n                            {\r\n                                'hidden': false,\r\n                                '_type': 'CommonUI Simple Message Base',\r\n                                'title': 'Butterfly Launcher',\r\n                                'body': 'Press F3 to play singleplayer\\nCreated by ProHenis',\r\n                                'spotlight': true\r\n                            }\r\n                        ]\r\n                    },\r\n                    '_title': 'emergencynotice',\r\n                    '_noIndex': false,\r\n                    'alwaysShow': false,\r\n                    '_activeDate': '2018-08-06T19:00:26.217Z',\r\n                    'lastModified': '2019-10-29T22:32:52.686Z',\r\n                    '_locale': 'en-US'\r\n                },\r\n                'emergencynoticev2': {\r\n                    'jcr:isCheckedOut': true,\r\n                    '_title': 'emergencynoticev2',\r\n                    '_noIndex': false,\r\n                    'jcr:baseVersion': 'a7ca237317f1e771e921e2-7f15-4485-b2e2-553b809fa363',\r\n                    'emergencynotices': {\r\n                        '_type': 'Emergency Notices',\r\n                        'emergencynotices': [\r\n                            {\r\n                                'gamemodes': [],\r\n                                'hidden': false,\r\n                                '_type': 'CommonUI Emergency Notice Base',\r\n                                'title': 'Butterfly Launcher',\r\n                                'body': 'Press F3 to play singleplayer\\nCreated by ProHenis'\r\n                            }\r\n                        ]\r\n                    },\r\n                    '_activeDate': '2018-08-06T19:00:26.217Z',\r\n                    'lastModified': '2021-12-01T15:55:56.012Z',\r\n                    '_locale': 'en-US'\r\n                }\r\n            }");
			foreach (KeyValuePair<string, JToken> item in jObject2)
			{
				jObject[item.Key] = item.Value;
			}
		}
		else if (gamemode == "Multiplayer" && bJoinFromBrowser)
		{
			JObject jObject3 = JObject.Parse("\r\n            {\r\n                'emergencynotice': {\r\n                    'news': {\r\n                        '_type': 'Battle Royale News',\r\n                        'messages': [\r\n                            {\r\n                                'hidden': false,\r\n                                '_type': 'CommonUI Simple Message Base',\r\n                                'title': 'Butterfly Launcher',\r\n                                'body': 'Press F3 to join multiplayer match\\nCreated by ProHenis',\r\n                                'spotlight': true\r\n                            }\r\n                        ]\r\n                    },\r\n                    '_title': 'emergencynotice',\r\n                    '_noIndex': false,\r\n                    'alwaysShow': false,\r\n                    '_activeDate': '2018-08-06T19:00:26.217Z',\r\n                    'lastModified': '2019-10-29T22:32:52.686Z',\r\n                    '_locale': 'en-US'\r\n                },\r\n                'emergencynoticev2': {\r\n                    'jcr:isCheckedOut': true,\r\n                    '_title': 'emergencynoticev2',\r\n                    '_noIndex': false,\r\n                    'jcr:baseVersion': 'a7ca237317f1e771e921e2-7f15-4485-b2e2-553b809fa363',\r\n                    'emergencynotices': {\r\n                        '_type': 'Emergency Notices',\r\n                        'emergencynotices': [\r\n                            {\r\n                                'gamemodes': [],\r\n                                'hidden': false,\r\n                                '_type': 'CommonUI Emergency Notice Base',\r\n                                '       title': 'Butterfly Launcher',\r\n                                'body': 'Press F3 to join multiplayer match\\nCreated by ProHenis'\r\n                            }\r\n                        ]\r\n                    },\r\n                    '_activeDate': '2018-08-06T19:00:26.217Z',\r\n                    'lastModified': '2021-12-01T15:55:56.012Z',\r\n                    '_locale': 'en-US'\r\n                }\r\n            }");
			foreach (KeyValuePair<string, JToken> item2 in jObject3)
			{
				jObject[item2.Key] = item2.Value;
			}
		}
		else
		{
			jObject.Remove("emergencynotice");
			jObject.Remove("emergencynoticev2");
		}
		File.WriteAllText(path, jObject.ToString());
	}

	public void CheckClient(Guna2Button playButton, Panel homeStatusPanel, Label homeStatusLabel, string gameMode)
	{
		while (fnCheckClient)
		{
			try
			{
				Process process = null;
				Process process2 = null;
				bool flag = fortniteSingleplayerServerID != -1 && (process = Process.GetProcessById(fortniteSingleplayerServerID)) != null && !process.HasExited;
				bool flag2 = fortniteGameID != -1 && (process2 = Process.GetProcessById(fortniteGameID)) != null && !process2.HasExited;
				if (gameMode == "Singleplayer")
				{
					if (flag)
					{
						playButton.Invoke((MethodInvoker)(() =>
						{
							playButton.Text = "CLOSE FORTNITE";
							homeStatusLabel.Text = "Launching Fortnite Singleplayer... (this may take a few minutes)";
							homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
							homeStatusLabel.Visible = true;
							homeStatusPanel.Visible = true;
						}));
						if (flag2)
						{
							if (bGameInjected)
							{
								homeStatusLabel.Invoke((MethodInvoker)(() =>
								{
									homeStatusLabel.Text = "Fortnite singleplayer is running...";
									homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
								}));
							}
						}
						else if (bGameInjected)
						{
							KillProcess(fortniteSingleplayerServerID);
							ResetClientState(homeStatusLabel, homeStatusPanel, playButton);
						}
					}
					else
					{
						if (flag2)
						{
							KillProcess(fortniteGameID);
						}
						ResetClientState(homeStatusLabel, homeStatusPanel, playButton);
					}
				}
				else if (flag2)
				{
					playButton.Invoke((MethodInvoker)(() =>
					{
						playButton.Text = "CLOSE FORTNITE";
						homeStatusLabel.Text = "Launching Fortnite... (please wait)";
						homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						homeStatusLabel.Visible = true;
						homeStatusPanel.Visible = true;
					}));
					if (bGameInjected)
					{
						homeStatusLabel.Invoke((MethodInvoker)(() =>
						{
							homeStatusLabel.Text = "Fortnite is running...";
							homeStatusLabel.Left = (homeStatusPanel.Width - homeStatusLabel.Width) / 2;
						}));
					}
				}
				else
				{
					ResetClientState(homeStatusLabel, homeStatusPanel, playButton);
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(1000);
		}
	}

	private void ResetClientState(Label homeStatusLabel, Panel homeStatusPanel, Guna2Button playButton)
	{
		playButton.Invoke((MethodInvoker)(() =>
		{
			playButton.Text = "PLAY!";
			homeStatusLabel.Visible = false;
			homeStatusPanel.Visible = false;
		}));
		fortniteGameID = -1;
		fortniteSingleplayerServerID = -1;
		bGameInjected = false;
		bGameJoinReady = false;
		bJoinFromBrowser = false;
		bSingleplayerGameStarted = false;
		bSingleplayerServerInjected = false;
		fnCheckClient = false;
	}

	public void CheckDiscoverableServer()
	{
		while (fnCheckDiscoverableServer)
		{
			try
			{
				if (fortniteServerID != -1 && Process.GetProcessById(fortniteServerID) != null && !Process.GetProcessById(fortniteServerID).HasExited)
				{
					bServerWasStarted = true;
					if (bServerInjected && !bServerHeartbeatStarted)
					{
						SendServerHeartbeat();
					}
				}
				else
				{
					fortniteServerID = -1;
					bServerInjected = false;
					bServerStartMessageSent = false;
					bServerHeartbeatStarted = false;
					fnCheckDiscoverableServer = false;
					if (bAutoRestartServer)
					{
						bServerIsRestarting = true;
						int num = 10;
						while (num > 0)
						{
							if (!bAutoRestartServer)
							{
								bServerIsRestarting = false;
								break;
							}
							num--;
							Thread.Sleep(1000);
						}
						if (bAutoRestartServer)
						{
							bool bIsThisARestart = true;
							bServerIsRestarting = false;
							LaunchServer(current_fortPath, current_FLauncherPath, current_EACPath, current_serverArgs, current_serverType, current_serverHostUsername, current_serverHostPassword, current_serverName, current_serverPort, bServerDiscoverable, bIsThisARestart, current_serverStatus_Panel, current_serverStatusLabel, current_startServer);
						}
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
	}

	public async void SendServerHeartbeat()
	{
		while (fortniteServerID != -1 && Process.GetProcessById(fortniteServerID) != null && !Process.GetProcessById(fortniteServerID).HasExited)
		{
			if (!bServerStartMessageSent)
			{
				continue;
			}
			try
			{
				var serverHeartbeatMessage = new
				{
					SERVER_HEARTBEAT = new { serverButterflyName }
				};
				string serverHeartbeatString = JsonConvert.SerializeObject(serverHeartbeatMessage);
				byte[] serverHeartbeatBytes = Encoding.UTF8.GetBytes(serverHeartbeatString);
				int serverHeartbeatMaxRetries = 3;
				int serverHeartbeatRetries = 0;
				while (serverHeartbeatRetries < serverHeartbeatMaxRetries)
				{
					try
					{
						if (sendServerHeartbeatWebsocket.State != WebSocketState.Open)
						{
							await sendServerHeartbeatWebsocket.ConnectAsync(butterflyServerURI, CancellationToken.None);
						}
						await sendServerHeartbeatWebsocket.SendAsync(new ArraySegment<byte>(serverHeartbeatBytes), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
					}
					catch (Exception)
					{
						serverHeartbeatRetries++;
						if (serverHeartbeatRetries != serverHeartbeatMaxRetries)
						{
							sendServerHeartbeatWebsocket.Dispose();
							sendServerHeartbeatWebsocket = new ClientWebSocket();
						}
						goto IL_026d;
					}
					break;
					IL_026d:
					await Task.Delay(1000);
				}
			}
			catch (Exception)
			{
			}
			bServerHeartbeatStarted = true;
		}
		Thread.Sleep(5000);
	}

	public void CheckFortniteProcesses()
	{
		while (fnCheckProcesses)
		{
			Process[] processesByName = Process.GetProcessesByName("FortniteClient-Win64-Shipping");
			Process[] processesByName2 = Process.GetProcessesByName("lawin_server");
			if (processesByName.Length != 0)
			{
				if (!SettingsForm.bNoBackendProcess && processesByName2.Length == 0)
				{
					StartLawin();
				}
			}
			else
			{
				string[] array = new string[4] { "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server" };
				string[] array2 = array;
				foreach (string processName in array2)
				{
					Process[] processesByName3 = Process.GetProcessesByName(processName);
					Process[] array3 = processesByName3;
					foreach (Process process in array3)
					{
						process.Kill();
					}
				}
				fortniteGameID = -1;
				bGameInjected = false;
				bGameJoinReady = false;
				bJoinFromBrowser = false;
				fortniteServerID = -1;
				bServerInjected = false;
				fortniteSingleplayerServerID = -1;
				bSingleplayerServerInjected = false;
				fnCheckProcesses = false;
			}
			Thread.Sleep(1000);
		}
	}
}
