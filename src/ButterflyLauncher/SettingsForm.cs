using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ButterflyLauncher.Properties;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ButterflyLauncher;

public class SettingsForm : Form
{
	private static class Gdi32
	{
		[DllImport("gdi32.dll")]
		public static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
	}

	public static string singleplayerSettingsPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ButterflyLauncher\\singleplayer.ini";

	public static string ConsoleDLLPath = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ConsoleDLLPath")?.ToString() ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "console.dll");

	public static string BackendDLLPath = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_BackendDLLPath")?.ToString() ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "backend.dll");

	public static string ServerHostUsername = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ServerHostUsername")?.ToString() ?? "";

	public static string ServerHostPassword = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_ServerHostPassword")?.ToString() ?? "";

	public static string GameArgs = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_AdditionalGameArgs")?.ToString() ?? "";

	public static string ServerArgs = Registry.CurrentUser.OpenSubKey("Software\\ButterflyLauncher")?.GetValue("ButterflyLauncher_AdditionalServerArgs")?.ToString() ?? "";

	public static bool bDetachedBackend = false;

	public static bool bNoBackendProcess = false;

	public static bool bNoConsoleInjection = false;

	public static bool bNoBackendInjection = false;

	public static string consoleKeybind = "";

	private Home home_form;

	private MatchmakingForm matchmaking_form;

	private ManageProcesses manage_processes;

	private ManageDependencies manage_dependencies;

	private ToolTip toolTip = new ToolTip();

	private PrivateFontCollection customFonts;

	private List<string> items = new List<string>
	{
		"None", "Aerial Assault Trooper", "Black Knight", "Calamity", "Drift", "Elite Agent", "Galaxy", "Ghoul Trooper", "Honor Guard", "Ikonik",
		"John Wick", "Jonesy", "Merry Marauder", "Nog Ops", "Omega", "Ragnarok", "Raptor", "Recon Expert", "Renegade Raider", "Skull Trooper",
		"Thanos"
	};

	private Dictionary<string, string> imageResources = new Dictionary<string, string>
	{
		{ "None", "None" },
		{ "Aerial Assault Trooper", "ButterflyLauncher_AerialAssaultTrooper" },
		{ "Black Knight", "ButterflyLauncher_BlackKnight" },
		{ "Calamity", "ButterflyLauncher_Calamity" },
		{ "Drift", "ButterflyLauncher_Drift" },
		{ "Elite Agent", "ButterflyLauncher_EliteAgent" },
		{ "Galaxy", "ButterflyLauncher_Galaxy" },
		{ "Ghoul Trooper", "ButterflyLauncher_GhoulTrooper" },
		{ "Honor Guard", "ButterflyLauncher_HonorGuard" },
		{ "Ikonik", "ButterflyLauncher_Ikonik" },
		{ "John Wick", "ButterflyLauncher_JohnWick" },
		{ "Jonesy", "ButterflyLauncher_Jonesy" },
		{ "Merry Marauder", "ButterflyLauncher_MerryMarauder" },
		{ "Nog Ops", "ButterflyLauncher_NogOps" },
		{ "Omega", "ButterflyLauncher_Omega" },
		{ "Ragnarok", "ButterflyLauncher_Ragnarok" },
		{ "Raptor", "ButterflyLauncher_Raptor" },
		{ "Recon Expert", "ButterflyLauncher_ReconExpert" },
		{ "Renegade Raider", "ButterflyLauncher_RenegadeRaider" },
		{ "Skull Trooper", "ButterflyLauncher_SkullTrooper" },
		{ "Thanos", "ButterflyLauncher_Thanos" }
	};

	private Dictionary<string, string> catalogValues = new Dictionary<string, string>
	{
		{ "None", "" },
		{ "Aerial Assault Trooper", "AthenaCharacter:CID_017_Athena_Commando_M" },
		{ "Black Knight", "AthenaCharacter:CID_035_Athena_Commando_M_Medieval" },
		{ "Calamity", "AthenaCharacter:CID_237_Athena_Commando_F_Cowgirl" },
		{ "Drift", "AthenaCharacter:CID_461_Athena_Commando_M_DriftSummer" },
		{ "Elite Agent", "AthenaCharacter:CID_083_Athena_Commando_F_Tactical" },
		{ "Galaxy", "AthenaCharacter:CID_175_Athena_Commando_M_Celestial" },
		{ "Ghoul Trooper", "AthenaCharacter:CID_029_Athena_Commando_F_Halloween" },
		{ "Honor Guard", "AthenaCharacter:CID_342_Athena_Commando_M_StreetRacerMetallic" },
		{ "Ikonik", "AthenaCharacter:CID_313_Athena_Commando_M_KpopFashion" },
		{ "John Wick", "AthenaCharacter:CID_416_Athena_Commando_M_AssassinSuit" },
		{ "Jonesy", "AthenaCharacter:CID_005_Athena_Commando_M_Default" },
		{ "Merry Marauder", "AthenaCharacter:CID_049_Athena_Commando_M_HolidayGingerbread" },
		{ "Nog Ops", "AthenaCharacter:CID_046_Athena_Commando_F_HolidaySweater" },
		{ "Omega", "AthenaCharacter:CID_116_Athena_Commando_M_CarbideBlack" },
		{ "Ragnarok", "AthenaCharacter:CID_165_Athena_Commando_M_DarkViking" },
		{ "Raptor", "AthenaCharacter:CID_031_Athena_Commando_M_Retro" },
		{ "Recon Expert", "AthenaCharacter:CID_022_Athena_Commando_F" },
		{ "Renegade Raider", "AthenaCharacter:CID_028_Athena_Commando_F" },
		{ "Skull Trooper", "AthenaCharacter:CID_030_Athena_Commando_M_Halloween" },
		{ "Thanos", "AthenaCharacter:CID_A_128_Athena_Commando_M_Menace" }
	};

	private Dictionary<string, string> reversed_catalogValues = new Dictionary<string, string>
	{
		{ "", "None" },
		{ "AthenaCharacter:CID_017_Athena_Commando_M", "Aerial Assault Trooper" },
		{ "AthenaCharacter:CID_035_Athena_Commando_M_Medieval", "Black Knight" },
		{ "AthenaCharacter:CID_237_Athena_Commando_F_Cowgirl", "Calamity" },
		{ "AthenaCharacter:CID_461_Athena_Commando_M_DriftSummer", "Drift" },
		{ "AthenaCharacter:CID_083_Athena_Commando_F_Tactical", "Elite Agent" },
		{ "AthenaCharacter:CID_175_Athena_Commando_M_Celestial", "Galaxy" },
		{ "AthenaCharacter:CID_029_Athena_Commando_F_Halloween", "Ghoul Trooper" },
		{ "AthenaCharacter:CID_342_Athena_Commando_M_StreetRacerMetallic", "Honor Guard" },
		{ "AthenaCharacter:CID_313_Athena_Commando_M_KpopFashion", "Ikonik" },
		{ "AthenaCharacter:CID_416_Athena_Commando_M_AssassinSuit", "John Wick" },
		{ "AthenaCharacter:CID_005_Athena_Commando_M_Default", "Jonesy" },
		{ "AthenaCharacter:CID_049_Athena_Commando_M_HolidayGingerbread", "Merry Marauder" },
		{ "AthenaCharacter:CID_046_Athena_Commando_F_HolidaySweater", "Nog Ops" },
		{ "AthenaCharacter:CID_116_Athena_Commando_M_CarbideBlack", "Omega" },
		{ "AthenaCharacter:CID_165_Athena_Commando_M_DarkViking", "Ragnarok" },
		{ "AthenaCharacter:CID_031_Athena_Commando_M_Retro", "Raptor" },
		{ "AthenaCharacter:CID_022_Athena_Commando_F", "Recon Expert" },
		{ "AthenaCharacter:CID_028_Athena_Commando_F", "Renegade Raider" },
		{ "AthenaCharacter:CID_030_Athena_Commando_M_Halloween", "Skull Trooper" },
		{ "AthenaCharacter:CID_A_128_Athena_Commando_M_Menace", "Thanos" }
	};

	private IContainer components = null;

	private PictureBox daily5;

	private ComboBox selectdaily4;

	private ComboBox selectdaily5;

	private PictureBox daily4;

	private PictureBox daily3;

	private ComboBox selectdaily3;

	private ComboBox selectdaily6;

	private PictureBox daily6;

	private ComboBox selectdaily2;

	private PictureBox daily2;

	private Label ItemShopWarningLabel;

	private ComboBox selectdaily1;

	private PictureBox daily1;

	private ComboBox selectfeatured2;

	private ComboBox selectfeatured1;

	private PictureBox featured1;

	private PictureBox featured2;

	private RichTextBox vbucksText;

	private PictureBox ChangeVBucks_Picture;

	private Label UnrealConsoleDLL_Label;

	private Label BackendDLL_Label;

	private Label ServerLaunchArgs_Label;

	private Label GameLaunchArgs_Label;

	private Guna2Button ConsoleDLL_BrowseButton;

	private Guna2Button BackendDLL_BrowseButton;

	private PictureBox ConsoleDLL_InfoPic;

	private PictureBox BackendDLL_InfoPic;

	private PictureBox GameArgs_InfoPic;

	private PictureBox ServerArgs_InfoPic;

	private PictureBox AddSAC_Picture;

	private Guna2TextBox SAC_Textbox;

	private PictureBox SAC_InfoPic;

	public Guna2TextBox GameArgs_TextBox;

	private Panel detachedOptions_Panel;

	private PictureBox LocalBackendOptions_InfoPic;

	public Guna2CheckBox StartBackendDetached_Checkbox;

	public Guna2TextBox ConsoleDLL_TextBox;

	public Guna2TextBox BackendDLL_TextBox;

	public Guna2TextBox ServerArgs_TextBox;

	private Label backendOptionsLabel;

	public Guna2CheckBox StartNoBackend_Checkbox;

	private Guna2Button resetSettingsButton;

	private Guna2Button applySettingsButton;

	private TableLayoutPanel tableLayoutPanel1;

	private Label label2;

	public Guna2CheckBox InfiniteMaterials_Checkbox;

	public Guna2CheckBox InfiniteAmmo_Checkbox;

	private Panel panel1;

	private Label BusCountdownTimer_Label;

	public Guna2TextBox AutoStartBusCountdown_Textbox;

	private Guna2ComboBox singleplayerGamemode_Combobox;

	private Label Gamemode_Header_Label;

	private TableLayoutPanel ManuallyConnect_Step1_TableLayoutPanel;

	private TableLayoutPanel tableLayoutPanel2;

	private TableLayoutPanel tableLayoutPanel3;

	private TableLayoutPanel tableLayoutPanel4;

	private TableLayoutPanel tableLayoutPanel5;

	private TableLayoutPanel tableLayoutPanel6;

	private PictureBox Compactor_InfoPic;

	private Label label4;

	private Panel compactor_Panel;

	private Label label5;

	private TableLayoutPanel compactor_TableLayoutPanel;

	private LinkLabel ProjectRebootV3_GitHub_Link;

	private Guna2Button openCompactor_Button;

	private TableLayoutPanel tableLayoutPanel8;

	private PictureBox ConsoleDLLKeybind_InfoPic;

	private Label label6;

	private Guna2ComboBox ConsoleDLLKeybind_Combobox;

	public Guna2CheckBox noConsoleInjection_Checkbox;

	private Panel noConsole_Panel;

	private Panel noBackend_Panel;

	public Guna2CheckBox noBackendInjection_Checkbox;

	private TableLayoutPanel noConsole_TableLayoutPanel;

	private PictureBox noConsoleInjection_InfoPic;

	private TableLayoutPanel tableLayoutPanel7;

	private PictureBox noBackendInjection_InfoPic;

	private Label SingleplayerEventWarning_Label;

	private Label label7;

	public Guna2CheckBox Respawning_Checkbox;

	public Guna2CheckBox GliderRedeploy_Checkbox;

	private Panel singleplayerSettings_Panel;

	private Panel ItemShop_Panel;

	private TableLayoutPanel tableLayoutPanel9;

	private Label label1;

	private Label label3;

	private Label InGame_Label;

	private Label AddItemToInventory_Label;

	private Guna2ComboBox itemToGive_Combobox;

	private Guna2Button giveItem_Button;

	private Guna2ComboBox itemToGiveQuantity_Combobox;

	private Label AddItemToInventoryQuantity_Label;

	private Label ItemGiveMessage_Label;

	private Guna2Button applySingleplayerSettings_Button;

	private Panel panel2;

	private Label SingleplayerHeaderMessage_Label;

	private Label SingleplayerSettingsHeader_Label;

	private Panel panel3;

	private Label CustomizeHeaderMessage_Label;

	private Label CustomizeHeader_Label;

	private Panel panel4;

	private Label AdvancedSettingsHeaderMessage_Label;

	private Label AdvancedSettingsHeader_Label;

	[DllImport("User32.dll")]
	public static extern uint GetDpiForSystem();

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	public SettingsForm()
	{
		InitializeComponent();
		home_form = (Home)Application.OpenForms["Home"];
		matchmaking_form = new MatchmakingForm();
		manage_dependencies = new ManageDependencies();
		manage_processes = new ManageProcesses();
		customFonts = new PrivateFontCollection();
		ComboBox[] array = new ComboBox[8] { selectfeatured1, selectfeatured2, selectdaily1, selectdaily2, selectdaily3, selectdaily4, selectdaily5, selectdaily6 };
		foreach (ComboBox comboBox in array)
		{
			ComboBox.ObjectCollection objectCollection = comboBox.Items;
			object[] array2 = items.ToArray();
			objectCollection.AddRange(array2);
			comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			comboBox.SelectedIndex = 0;
			comboBox.SelectedIndexChanged += (object? sender, EventArgs e) =>
			{
				ComboBox comboBox2 = (ComboBox)sender;
				if (comboBox2.SelectedItem == null || comboBox2.SelectedItem.ToString() == "")
				{
					string key = comboBox2.Name.Replace("select", "");
					PictureBox pictureBox = (PictureBox)Controls[key];
					pictureBox.BackgroundImage = null;
				}
				else
				{
					string key2 = comboBox2.SelectedItem.ToString();
					string name = imageResources[key2];
					string key3 = comboBox2.Name.Replace("select", "");
					PictureBox pictureBox2 = (PictureBox)Controls[key3];
					pictureBox2.BackgroundImage = Resources.ResourceManager.GetObject(name) as Image;
				}
			};
		}
	}

	private void SettingsForm_Load(object sender, EventArgs e)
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
		Font font = new Font(customFonts.Families[0], 20f);
		Font font2 = new Font(customFonts.Families[0], 28f);
		vbucksText.Font = font2;
		resetSettingsButton.Font = font;
		applySettingsButton.Font = font;
		if (bDetachedBackend)
		{
			StartBackendDetached_Checkbox.Checked = true;
		}
		else
		{
			StartBackendDetached_Checkbox.Checked = false;
		}
		if (bNoBackendProcess)
		{
			StartNoBackend_Checkbox.Checked = true;
		}
		else
		{
			StartNoBackend_Checkbox.Checked = false;
		}
		if (bNoBackendInjection)
		{
			noBackendInjection_Checkbox.Checked = true;
		}
		else
		{
			noBackendInjection_Checkbox.Checked = false;
		}
		if (bNoConsoleInjection)
		{
			noConsoleInjection_Checkbox.Checked = true;
		}
		else
		{
			noConsoleInjection_Checkbox.Checked = false;
		}
		itemToGive_Combobox.ForeColor = Color.FromArgb(193, 200, 207);
		itemToGive_Combobox.Items.Insert(0, "Select an item:");
		itemToGive_Combobox.SelectedIndex = 0;
		LoadSingleplayerSettings();
		LoadItemShop(reversed_catalogValues);
		LoadVBucks();
		LoadConsoleKeybind();
		ConsoleDLL_TextBox.Text = Path.GetFileName(ConsoleDLLPath);
		BackendDLL_TextBox.Text = Path.GetFileName(BackendDLLPath);
		GameArgs_TextBox.Text = GameArgs;
		ServerArgs_TextBox.Text = ServerArgs;
	}

	private void AdjustObjectHeights()
	{
		uint dpiForSystem = GetDpiForSystem();
		float num = (float)dpiForSystem / 96f;
		int num2 = (int)(30f * num);
		AutoStartBusCountdown_Textbox.Height = num2 + 4;
		singleplayerGamemode_Combobox.ItemHeight = num2 - 2;
		ConsoleDLLKeybind_Combobox.ItemHeight = num2 - 2;
		ConsoleDLL_BrowseButton.Height = num2 + 4;
		BackendDLL_TextBox.Height = num2 + 4;
		BackendDLL_BrowseButton.Height = num2 + 4;
		GameArgs_TextBox.Height = num2 + 4;
		ServerArgs_TextBox.Height = num2 + 4;
		detachedOptions_Panel.Height = num2 + 4;
	}

	public void LoadSingleplayerSettings()
	{
		if (!File.Exists(singleplayerSettingsPath))
		{
			manage_dependencies.CheckFiles();
			return;
		}
		string[] array = File.ReadAllLines(singleplayerSettingsPath);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.StartsWith("countdown"))
			{
				string text2 = text.Split('=')[1].Trim();
				AutoStartBusCountdown_Textbox.Text = text2;
			}
			else if (text.StartsWith("gamemode"))
			{
				string text3 = text.Split('=')[1].Trim();
				singleplayerGamemode_Combobox.Text = text3;
			}
			else if (text.StartsWith("infinite_materials"))
			{
				string text4 = text.Split('=')[1].Trim();
				InfiniteMaterials_Checkbox.Checked = text4 == "true";
			}
			else if (text.StartsWith("infinite_ammo"))
			{
				string text5 = text.Split('=')[1].Trim();
				InfiniteAmmo_Checkbox.Checked = text5 == "true";
			}
			else if (text.StartsWith("respawning"))
			{
				string text6 = text.Split('=')[1].Trim();
				Respawning_Checkbox.Checked = text6 == "true";
			}
			else if (text.StartsWith("redeploy"))
			{
				string text7 = text.Split('=')[1].Trim();
				GliderRedeploy_Checkbox.Checked = text7 == "true";
			}
		}
	}

	public void SaveSingleplayerSettings()
	{
		if (!File.Exists(singleplayerSettingsPath))
		{
			manage_dependencies.CheckFiles();
			return;
		}
		string[] array = File.ReadAllLines(singleplayerSettingsPath);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].StartsWith("countdown"))
			{
				if (double.TryParse(AutoStartBusCountdown_Textbox.Text, out var result) && result % 1.0 == 0.0)
				{
					array[i] = "countdown = " + result;
				}
			}
			else if (array[i].StartsWith("gamemode"))
			{
				array[i] = "gamemode = " + singleplayerGamemode_Combobox.Text.ToLower();
			}
			else if (array[i].StartsWith("infinite_materials"))
			{
				array[i] = "infinite_materials = " + (InfiniteMaterials_Checkbox.Checked ? "true" : "false");
			}
			else if (array[i].StartsWith("infinite_ammo"))
			{
				array[i] = "infinite_ammo = " + (InfiniteAmmo_Checkbox.Checked ? "true" : "false");
			}
			else if (array[i].StartsWith("respawning"))
			{
				array[i] = "respawning = " + (Respawning_Checkbox.Checked ? "true" : "false");
			}
			else if (array[i].StartsWith("redeploy"))
			{
				array[i] = "redeploy = " + (GliderRedeploy_Checkbox.Checked ? "true" : "false");
			}
		}
		File.WriteAllLines(singleplayerSettingsPath, array);
	}

	private void itemToGive_Combobox_DropDown(object sender, EventArgs e)
	{
		foreach (string item in itemToGive_Combobox.Items.Cast<string>().ToList())
		{
			if (item == "Select an item:")
			{
				itemToGive_Combobox.Items.Remove(item);
			}
		}
		itemToGive_Combobox.ForeColor = Color.White;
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

	private void itemToGive_Combobox_DropDownClosed(object sender, EventArgs e)
	{
		foreach (string item in itemToGive_Combobox.Items.Cast<string>().ToList())
		{
			if (item == "Select an item:")
			{
				itemToGive_Combobox.Items.Remove(item);
			}
		}
		if (itemToGive_Combobox.SelectedItem == null)
		{
			itemToGive_Combobox.ForeColor = Color.FromArgb(193, 200, 207);
			itemToGive_Combobox.Items.Insert(0, "Select an item:");
			itemToGive_Combobox.SelectedIndex = 0;
		}
	}

	private void giveItem_Button_Click(object sender, EventArgs e)
	{
		Process[] processes = Process.GetProcesses();
		bool flag = false;
		Process[] array = processes;
		foreach (Process process in array)
		{
			if (process.Id != ManageProcesses.fortniteSingleplayerServerID)
			{
				continue;
			}
			flag = true;
			string[] array2 = File.ReadAllLines(ManageDependencies.singleplayerINIPath);
			if (!(itemToGive_Combobox.Text == "Gold Scar"))
			{
				continue;
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].StartsWith("give_item"))
				{
					array2[j] = "give_item = /Game/Athena/Items/Weapons/WID_Assault_AutoHigh_Athena_SR_Ore_T03.WID_Assault_AutoHigh_Athena_SR_Ore_T03";
				}
				else if (array2[j].StartsWith("item_quantity"))
				{
					array2[j] = "item_quantity = " + itemToGiveQuantity_Combobox.Text;
				}
			}
			File.WriteAllLines(ManageDependencies.singleplayerINIPath, array2);
		}
		if (!flag)
		{
			MessageBox.Show("ERROR: Fortnite Singleplayer must be open to add items to your in-game inventory", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void LoadItemShop(Dictionary<string, string> reversed_catalogValues)
	{
		string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ButterflyLauncher\\Lawin\\Config\\catalog_config.json";
		if (!File.Exists(path))
		{
			return;
		}
		JObject jObject = JObject.Parse(File.ReadAllText(path));
		foreach (KeyValuePair<string, JToken> item in jObject)
		{
			string key = "select" + item.Key;
			if (!(Controls.Find(key, searchAllChildren: true).FirstOrDefault() is ComboBox comboBox))
			{
				continue;
			}
			foreach (JToken item2 in (IEnumerable<JToken>)item.Value["itemGrants"])
			{
				if (reversed_catalogValues.ContainsKey(item2.ToString()))
				{
					string selectedItem = reversed_catalogValues[item2.ToString()];
					comboBox.SelectedItem = selectedItem;
				}
				else
				{
					comboBox.SelectedItem = "None";
				}
			}
		}
	}

	private void UpdateJSON(ComboBox comboBox, Dictionary<string, string> dictionary)
	{
		string key = comboBox.SelectedItem.ToString();
		string content = dictionary[key];
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "Config", "catalog_config.json");
		string value = File.ReadAllText(path);
		dynamic val = JsonConvert.DeserializeObject(value);
		string text = comboBox.Name.Replace("select", "");
		val[text]["itemGrants"] = new JArray(content);
		string contents = JsonConvert.SerializeObject(val, Formatting.Indented);
		File.WriteAllText(path, contents);
	}

	private void selectfeatured1_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectfeatured2_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily1_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily2_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily3_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily4_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily5_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void selectdaily6_DropDown(object sender, EventArgs e)
	{
		SetComboBoxWidth((ComboBox)sender);
	}

	private void SetComboBoxWidth(ComboBox comboBox)
	{
		int num = comboBox.DropDownWidth;
		Graphics graphics = comboBox.CreateGraphics();
		Font font = comboBox.Font;
		int num2 = ((comboBox.Items.Count > comboBox.MaxDropDownItems) ? SystemInformation.VerticalScrollBarWidth : 0);
		foreach (string item in comboBox.Items)
		{
			int num3 = (int)graphics.MeasureString(item, font).Width + num2;
			if (num < num3)
			{
				num = num3;
			}
		}
		comboBox.DropDownWidth = num;
	}

	public void LoadVBucks()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		string path = Path.Combine(folderPath, "ButterflyLauncher\\Lawin\\profiles\\common_core.json");
		if (File.Exists(path))
		{
			string json = File.ReadAllText(path);
			JObject jObject = JObject.Parse(json);
			vbucksText.Text = jObject["items"]["Currency"]["quantity"].ToString();
		}
		else
		{
			vbucksText.Text = "ERROR: try resetting";
		}
	}

	private void SaveVBucks()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "profiles", "common_core.json");
		if (!File.Exists(path))
		{
			manage_dependencies.CheckLawin();
		}
		string json = File.ReadAllText(path);
		JObject jObject = JObject.Parse(json);
		string s = vbucksText.Text.Replace(",", "").Replace(".", "");
		if (int.TryParse(s, NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var result))
		{
			jObject["items"]["Currency"]["quantity"] = result;
		}
		else
		{
			MessageBox.Show("ERROR: Please enter a VBuck amount between 0 and 2,147,483,647", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		File.WriteAllText(path, jObject.ToString(Formatting.Indented));
	}

	private void vbucksText_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(vbucksText.Text) && double.TryParse(vbucksText.Text, out var result))
		{
			vbucksText.Text = result.ToString("n0");
			vbucksText.SelectionStart = vbucksText.Text.Length;
		}
	}

	private void SAC_InfoPic_MouseHover(object sender, EventArgs e)
	{
		string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ButterflyLauncher\\Lawin\\responses\\SAC.json";
		if (!File.Exists(path))
		{
			return;
		}
		string json = File.ReadAllText(path);
		JArray jArray = JArray.Parse(json);
		List<string> list = new List<string>();
		foreach (JToken item in jArray)
		{
			list.Add(item.ToString());
		}
		toolTip.SetToolTip(SAC_InfoPic, "Enter anything you want to use as a Support-a-Creator code!\r\nCurrent Codes: " + string.Join(", ", list));
	}

	private void SaveSAC()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "Lawin", "responses", "SAC.json");
		if (!File.Exists(path))
		{
			MessageBox.Show("ERROR: Backend files could not be found.\nPlease try again", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			manage_dependencies.CheckLawin();
		}
		if (!string.IsNullOrWhiteSpace(SAC_Textbox.Text))
		{
			JArray jArray = JArray.Parse(File.ReadAllText(path));
			if (!jArray.ToObject<List<string>>().Contains(SAC_Textbox.Text))
			{
				jArray.Add(SAC_Textbox.Text);
				File.WriteAllText(path, JsonConvert.SerializeObject(jArray));
			}
		}
	}

	private void ConsoleDLLKeybind_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(ConsoleDLLKeybind_InfoPic, "The keybind to open the unreal engine console in-game.\r\n(will not change console keybind when connected to a custom backend)");
	}

	public void LoadConsoleKeybind()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		string path = Path.Combine(folderPath, "ButterflyLauncher", "Lawin", "CloudStorage", "DefaultInput.ini");
		if (!File.Exists(path))
		{
			manage_dependencies.ResetLawin();
			return;
		}
		string[] array = File.ReadAllLines(path);
		bool flag = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.StartsWith("+ConsoleKeys="))
			{
				if (flag)
				{
					string s = (consoleKeybind = text.Split('=')[1]);
					ConsoleDLLKeybind_Combobox.SelectedIndex = ConsoleDLLKeybind_Combobox.FindStringExact(s);
					break;
				}
				flag = true;
			}
		}
	}

	public void SaveConsoleKeybind()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		string path = Path.Combine(folderPath, "ButterflyLauncher", "Lawin", "CloudStorage", "DefaultInput.ini");
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path);
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].StartsWith("+ConsoleKeys="))
			{
				if (flag)
				{
					array[i] = "+ConsoleKeys=" + ConsoleDLLKeybind_Combobox.Text;
					consoleKeybind = ConsoleDLLKeybind_Combobox.Text;
					break;
				}
				flag = true;
			}
		}
		File.WriteAllLines(path, array);
	}

	private void ConsoleDLL_Textbox_MouseDown(object sender, MouseEventArgs e)
	{
		UnrealConsoleDLL_Label.Focus();
	}

	private void ConsoleDLL_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(ConsoleDLL_InfoPic, "This file is injected into the Fortnite game client\r\nto unlock the Unreal Engine Console in-game");
	}

	private void UnrealConsoleDLL_BrowseButton_Click(object sender, EventArgs e)
	{
		AdvancedSettingsHeader_Label.Focus();
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "DLL Files (*.dll)|*.dll";
		openFileDialog.InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher");
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			ConsoleDLLPath = openFileDialog.FileName;
			ConsoleDLL_TextBox.Text = Path.GetFileName(ConsoleDLLPath);
		}
	}

	private void noConsoleInjection_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(noConsoleInjection_InfoPic, "If this box is checked, the Unreal Engine Console DLL will not be injected when you launch Fortnite");
	}

	private void noConsoleInjection_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (noConsoleInjection_Checkbox.Checked)
		{
			bNoConsoleInjection = true;
		}
		else
		{
			bNoConsoleInjection = false;
		}
	}

	private void BackendDLL_Textbox_MouseDown(object sender, MouseEventArgs e)
	{
		BackendDLL_Label.Focus();
	}

	private void BackendDLL_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(BackendDLL_InfoPic, "This file is injected to redirect all HTTP requests to a Fortnite backend.\r\n(used by both game clients and game servers)");
	}

	private void BackendDLL_BrowseButton_Click(object sender, EventArgs e)
	{
		AdvancedSettingsHeader_Label.Focus();
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "DLL Files (*.dll)|*.dll";
		openFileDialog.InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher");
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			BackendDLLPath = openFileDialog.FileName;
			BackendDLL_TextBox.Text = Path.GetFileName(BackendDLLPath);
		}
	}

	private void noBackendInjection_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(noBackendInjection_InfoPic, "If this box is checked, the backend DLL will not be injected when you launch Fortnite");
	}

	private void noBackendInjection_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (noBackendInjection_Checkbox.Checked)
		{
			bNoBackendInjection = true;
		}
		else
		{
			bNoBackendInjection = false;
		}
	}

	private void GameArgs_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(GameArgs_InfoPic, "Enter any additional arguments you want to use\r\nwhen launching a Fortnite game client");
	}

	private void ServerArgs_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(ServerArgs_InfoPic, "Enter any additional arguments you want to use\r\nwhen launching a Fortnite server client");
	}

	private void Compactor_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(Compactor_InfoPic, "A simple way to compress Fortnite Builds and save disk space\r\nProvided by 'Freaky' on GitHub");
	}

	private void openCompactor_Button_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(openCompactor_Button, "Open Compactor");
	}

	private void openCompactor_Button_Click(object sender, EventArgs e)
	{
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ButterflyLauncher.Resources.compactor.exe");
		string tempFileName = Path.GetTempFileName();
		using (FileStream destination = File.Create(tempFileName))
		{
			manifestResourceStream.CopyTo(destination);
		}
		Process.Start(tempFileName);
	}

	private void ProjectRebootV3_GitHub_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://github.com/Freaky",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private void LocalBackendOptions_InfoPic_MouseHover(object sender, EventArgs e)
	{
		toolTip.SetToolTip(LocalBackendOptions_InfoPic, "Check 'Start Detached Backend' to start the local backend as a separate process (not silent)\r\nCheck 'No Backend' to not start a the local backend process\r\n");
	}

	private void StartBackendDetached_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (StartBackendDetached_Checkbox.Checked)
		{
			bDetachedBackend = true;
			StartNoBackend_Checkbox.Checked = false;
		}
		else
		{
			bDetachedBackend = false;
		}
	}

	private void StartNoBackend_Checkbox_CheckedChanged(object sender, EventArgs e)
	{
		if (StartNoBackend_Checkbox.Checked)
		{
			bNoBackendProcess = true;
			StartBackendDetached_Checkbox.Checked = false;
		}
		else
		{
			bNoBackendProcess = false;
		}
	}

	private void SaveAdvancedSettings()
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey.SetValue("ButterflyLauncher_ConsoleDLLPath", ConsoleDLLPath);
		RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey2.SetValue("ButterflyLauncher_BackendDLLPath", BackendDLLPath);
		RegistryKey registryKey3 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey3.SetValue("ButterflyLauncher_AdditionalGameArgs", GameArgs_TextBox.Text);
		RegistryKey registryKey4 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ButterflyLauncher");
		registryKey4.SetValue("ButterflyLauncher_AdditionalServerArgs", ServerArgs_TextBox.Text);
	}

	private async void ResetButton_Click(object sender, EventArgs e)
	{
		AdvancedSettingsHeader_Label.Focus();
		DialogResult result = MessageBox.Show("Are you sure you want to reset all settings to default?\n\nThis includes:\nIn-game username\nSaved Butterfly Login Info (not actual account)\nList of downloaded Fortnite builds (not the actual files)\nMatchmaking Host IP\nMatchmaking Host Port\nItem Shup Customizations\nVBucks Amount\nAdded Support a Creator Codes\nUnreal Engine Keybind\nUnreal Engine Console DLL\nBackend DLL\nServer DLL\nAdditonal Game Launch Args\nAdditonal Server Launch Args\nBackend Host URL\nBackend Host Port", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (result != DialogResult.Yes)
		{
			return;
		}
		try
		{
			string[] processNames = new string[5] { "FortniteClient-Win64-Shipping", "FortniteClient-Win64-Shipping_EAC", "FortniteClient-Win64-Shipping_BE", "FortniteLauncher", "lawin_server" };
			string[] array = processNames;
			foreach (string name in array)
			{
				Process[] other_processes = Process.GetProcessesByName(name);
				Process[] array2 = other_processes;
				foreach (Process process in array2)
				{
					process.Kill();
				}
			}
			await manage_dependencies.ResetFiles();
			await manage_dependencies.ResetLawin();
			await manage_dependencies.ResetRegistry();
			matchmaking_form.matchmakingHostIPText.Text = "127.0.0.1";
			matchmaking_form.matchmakingHostPortText.Text = "7777";
			home_form.clientUsername_Textbox.Text = null;
			home_form.clientPassword_Textbox.Text = null;
			home_form.destinationList.Items.Clear();
			home_form.destinationList.ForeColor = Color.FromArgb(193, 200, 207);
			home_form.destinationList.Items.Insert(0, "Select a version:");
			home_form.destinationList.SelectedIndex = 0;
			home_form.gamemode_ComboBox.SelectedIndex = 0;
			matchmaking_form.serverDestinationList.Items.Clear();
			matchmaking_form.serverDestinationList.ForeColor = Color.FromArgb(193, 200, 207);
			matchmaking_form.serverDestinationList.Items.Insert(0, "Select a version:");
			matchmaking_form.serverDestinationList.SelectedIndex = 0;
			matchmaking_form.game_serverDLL.Text = null;
			matchmaking_form.serverHostUsername_Textbox.Text = null;
			matchmaking_form.serverHostPassword_Textbox.Text = null;
			selectfeatured1.SelectedIndex = 0;
			selectfeatured2.SelectedIndex = 0;
			selectdaily1.SelectedIndex = 0;
			selectdaily2.SelectedIndex = 0;
			selectdaily3.SelectedIndex = 0;
			selectdaily4.SelectedIndex = 0;
			selectdaily5.SelectedIndex = 0;
			selectdaily6.SelectedIndex = 0;
			vbucksText.Text = "10,000,000";
			SAC_Textbox.Text = null;
			ConsoleDLLKeybind_Combobox.SelectedIndex = 0;
			SaveConsoleKeybind();
			ConsoleDLLPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "console.dll");
			ConsoleDLL_TextBox.Text = Path.GetFileName(ConsoleDLLPath);
			noConsoleInjection_Checkbox.Checked = false;
			bNoConsoleInjection = false;
			BackendDLLPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ButterflyLauncher", "backend.dll");
			BackendDLL_TextBox.Text = Path.GetFileName(BackendDLLPath);
			noBackendInjection_Checkbox.Checked = false;
			bNoBackendInjection = false;
			GameArgs_TextBox.Text = null;
			ServerArgs_TextBox.Text = null;
			StartBackendDetached_Checkbox.Checked = false;
			StartNoBackend_Checkbox.Checked = false;
			bDetachedBackend = false;
			bNoBackendProcess = false;
			MatchmakingForm.backendHostURL = "127.0.0.1";
			matchmaking_form.backendURLHost_Textbox.Text = MatchmakingForm.backendHostURL;
			MatchmakingForm.backendHostPort = "3551";
			matchmaking_form.backendURLPort_Textbox.Text = MatchmakingForm.backendHostPort;
			matchmaking_form.saveMatchmakingSettings();
			ManageProcesses.bServerDiscoverable = false;
			ManageProcesses.bAutoRestartServer = false;
			MatchmakingForm.serverBuild = "";
			MatchmakingForm.serverDLL = "";
			MatchmakingForm.serverType = "";
			MatchmakingForm.serverName = "";
			MatchmakingForm.serverPort = "";
			MatchmakingForm.serverRestartGamemode = "";
			MatchmakingForm.serverRestartPlayersRequired = "";
			MatchmakingForm.serverRestartInfiniteMaterials = false;
			MatchmakingForm.serverRestartInfiniteAmmo = false;
			MatchmakingForm.thisServerDiscoverable = false;
			ManageProcesses.serverButterflyName = "";
			ManageProcesses.serverButterflyUsername = "";
			ManageProcesses.serverButterflyPassword = "";
			ManageProcesses.serverVersion = "";
			ManageProcesses.bUseCustomIP = false;
			ManageProcesses.serverCustomIP = "";
			ManageProcesses.serverIP = "";
			ManageProcesses.userGamemode = "Solos";
			ManageProcesses.serverPlayersRequired = "2";
			ManageProcesses.bServerInfiniteMaterials = false;
			ManageProcesses.bServerInfiniteAmmo = false;
			ManageProcesses.bServerRedeploy = false;
			ManageProcesses.bServerRespawning = false;
			AutoStartBusCountdown_Textbox.Text = "60";
			singleplayerGamemode_Combobox.SelectedItem = "Solos";
			InfiniteMaterials_Checkbox.Checked = false;
			InfiniteAmmo_Checkbox.Checked = false;
			SaveSingleplayerSettings();
			SaveVBucks();
			SaveAdvancedSettings();
			UpdateJSON(selectfeatured1, catalogValues);
			UpdateJSON(selectfeatured2, catalogValues);
			UpdateJSON(selectdaily1, catalogValues);
			UpdateJSON(selectdaily2, catalogValues);
			UpdateJSON(selectdaily3, catalogValues);
			UpdateJSON(selectdaily4, catalogValues);
			UpdateJSON(selectdaily5, catalogValues);
			UpdateJSON(selectdaily6, catalogValues);
			MessageBox.Show("Successfully Reset All Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("ERROR: A problem occured trying to reset settings:\n\n" + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void applySettings_Click(object sender, EventArgs e)
	{
		AdvancedSettingsHeader_Label.Focus();
		DialogResult dialogResult = MessageBox.Show("Are you sure you want to apply all settings?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		if (double.TryParse(AutoStartBusCountdown_Textbox.Text, out var result) && result % 1.0 == 0.0)
		{
			if (result < 10.0)
			{
				MessageBox.Show("ERROR: Countdown value must be greater than or equal to 10.\n\nPlease try again.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			SaveSingleplayerSettings();
			string s = vbucksText.Text.Replace(",", "").Replace(".", "");
			if (int.TryParse(s, NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var _))
			{
				SaveVBucks();
				SaveSAC();
				SaveAdvancedSettings();
				SaveConsoleKeybind();
				UpdateJSON(selectfeatured1, catalogValues);
				UpdateJSON(selectfeatured2, catalogValues);
				UpdateJSON(selectdaily1, catalogValues);
				UpdateJSON(selectdaily2, catalogValues);
				UpdateJSON(selectdaily3, catalogValues);
				UpdateJSON(selectdaily4, catalogValues);
				UpdateJSON(selectdaily5, catalogValues);
				UpdateJSON(selectdaily6, catalogValues);
				MessageBox.Show("Successfully Applied All Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("ERROR: Please enter a VBuck amount between 0 and 2,147,483,647", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else
		{
			MessageBox.Show("ERROR: Countdown value must be a whole number.\n\nPlease try again.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
	}

	private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		home_form.Activate();
	}

	private void applySingleplayerSettings_Button_Click(object sender, EventArgs e)
	{
		if (double.TryParse(AutoStartBusCountdown_Textbox.Text, out var result) && result % 1.0 == 0.0)
		{
			if (result < 10.0)
			{
				MessageBox.Show("ERROR: Countdown value must be greater than or equal to 10.\n\nPlease try again.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			SaveSingleplayerSettings();
			MessageBox.Show("Successfully Applied Singleplayer Settings!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("ERROR: Countdown value must be a whole number.\n\nPlease try again.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.SettingsForm));
		this.daily5 = new System.Windows.Forms.PictureBox();
		this.selectdaily4 = new System.Windows.Forms.ComboBox();
		this.selectdaily5 = new System.Windows.Forms.ComboBox();
		this.daily4 = new System.Windows.Forms.PictureBox();
		this.daily3 = new System.Windows.Forms.PictureBox();
		this.selectdaily3 = new System.Windows.Forms.ComboBox();
		this.selectdaily6 = new System.Windows.Forms.ComboBox();
		this.daily6 = new System.Windows.Forms.PictureBox();
		this.selectdaily2 = new System.Windows.Forms.ComboBox();
		this.daily2 = new System.Windows.Forms.PictureBox();
		this.ItemShopWarningLabel = new System.Windows.Forms.Label();
		this.selectdaily1 = new System.Windows.Forms.ComboBox();
		this.daily1 = new System.Windows.Forms.PictureBox();
		this.selectfeatured2 = new System.Windows.Forms.ComboBox();
		this.selectfeatured1 = new System.Windows.Forms.ComboBox();
		this.featured1 = new System.Windows.Forms.PictureBox();
		this.featured2 = new System.Windows.Forms.PictureBox();
		this.vbucksText = new System.Windows.Forms.RichTextBox();
		this.ChangeVBucks_Picture = new System.Windows.Forms.PictureBox();
		this.backendOptionsLabel = new System.Windows.Forms.Label();
		this.detachedOptions_Panel = new System.Windows.Forms.Panel();
		this.StartNoBackend_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.StartBackendDetached_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.LocalBackendOptions_InfoPic = new System.Windows.Forms.PictureBox();
		this.SAC_InfoPic = new System.Windows.Forms.PictureBox();
		this.SAC_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.AddSAC_Picture = new System.Windows.Forms.PictureBox();
		this.ServerArgs_InfoPic = new System.Windows.Forms.PictureBox();
		this.GameArgs_InfoPic = new System.Windows.Forms.PictureBox();
		this.BackendDLL_InfoPic = new System.Windows.Forms.PictureBox();
		this.ConsoleDLL_InfoPic = new System.Windows.Forms.PictureBox();
		this.ServerArgs_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
		this.BackendDLL_BrowseButton = new Guna.UI2.WinForms.Guna2Button();
		this.BackendDLL_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
		this.ConsoleDLL_BrowseButton = new Guna.UI2.WinForms.Guna2Button();
		this.ConsoleDLL_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
		this.ServerLaunchArgs_Label = new System.Windows.Forms.Label();
		this.GameLaunchArgs_Label = new System.Windows.Forms.Label();
		this.BackendDLL_Label = new System.Windows.Forms.Label();
		this.UnrealConsoleDLL_Label = new System.Windows.Forms.Label();
		this.GameArgs_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
		this.resetSettingsButton = new Guna.UI2.WinForms.Guna2Button();
		this.applySettingsButton = new Guna.UI2.WinForms.Guna2Button();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.label2 = new System.Windows.Forms.Label();
		this.SingleplayerEventWarning_Label = new System.Windows.Forms.Label();
		this.InfiniteMaterials_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.InfiniteAmmo_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.panel1 = new System.Windows.Forms.Panel();
		this.BusCountdownTimer_Label = new System.Windows.Forms.Label();
		this.AutoStartBusCountdown_Textbox = new Guna.UI2.WinForms.Guna2TextBox();
		this.singleplayerGamemode_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.Gamemode_Header_Label = new System.Windows.Forms.Label();
		this.ManuallyConnect_Step1_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
		this.Compactor_InfoPic = new System.Windows.Forms.PictureBox();
		this.label4 = new System.Windows.Forms.Label();
		this.compactor_Panel = new System.Windows.Forms.Panel();
		this.compactor_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.openCompactor_Button = new Guna.UI2.WinForms.Guna2Button();
		this.ProjectRebootV3_GitHub_Link = new System.Windows.Forms.LinkLabel();
		this.label5 = new System.Windows.Forms.Label();
		this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
		this.ConsoleDLLKeybind_InfoPic = new System.Windows.Forms.PictureBox();
		this.label6 = new System.Windows.Forms.Label();
		this.ConsoleDLLKeybind_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.noConsoleInjection_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.noConsole_Panel = new System.Windows.Forms.Panel();
		this.noConsole_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.noConsoleInjection_InfoPic = new System.Windows.Forms.PictureBox();
		this.noBackend_Panel = new System.Windows.Forms.Panel();
		this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
		this.noBackendInjection_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.noBackendInjection_InfoPic = new System.Windows.Forms.PictureBox();
		this.label7 = new System.Windows.Forms.Label();
		this.Respawning_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.GliderRedeploy_Checkbox = new Guna.UI2.WinForms.Guna2CheckBox();
		this.singleplayerSettings_Panel = new System.Windows.Forms.Panel();
		this.applySingleplayerSettings_Button = new Guna.UI2.WinForms.Guna2Button();
		this.ItemGiveMessage_Label = new System.Windows.Forms.Label();
		this.AddItemToInventoryQuantity_Label = new System.Windows.Forms.Label();
		this.itemToGiveQuantity_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.giveItem_Button = new Guna.UI2.WinForms.Guna2Button();
		this.AddItemToInventory_Label = new System.Windows.Forms.Label();
		this.itemToGive_Combobox = new Guna.UI2.WinForms.Guna2ComboBox();
		this.InGame_Label = new System.Windows.Forms.Label();
		this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
		this.label1 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.ItemShop_Panel = new System.Windows.Forms.Panel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.SingleplayerHeaderMessage_Label = new System.Windows.Forms.Label();
		this.SingleplayerSettingsHeader_Label = new System.Windows.Forms.Label();
		this.panel3 = new System.Windows.Forms.Panel();
		this.CustomizeHeaderMessage_Label = new System.Windows.Forms.Label();
		this.CustomizeHeader_Label = new System.Windows.Forms.Label();
		this.panel4 = new System.Windows.Forms.Panel();
		this.AdvancedSettingsHeaderMessage_Label = new System.Windows.Forms.Label();
		this.AdvancedSettingsHeader_Label = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.daily5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.daily4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.daily3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.daily6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.daily2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.daily1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.featured1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.featured2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ChangeVBucks_Picture).BeginInit();
		this.detachedOptions_Panel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LocalBackendOptions_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SAC_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AddSAC_Picture).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ServerArgs_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GameArgs_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BackendDLL_InfoPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ConsoleDLL_InfoPic).BeginInit();
		this.tableLayoutPanel1.SuspendLayout();
		this.ManuallyConnect_Step1_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		this.tableLayoutPanel3.SuspendLayout();
		this.tableLayoutPanel4.SuspendLayout();
		this.tableLayoutPanel5.SuspendLayout();
		this.tableLayoutPanel6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Compactor_InfoPic).BeginInit();
		this.compactor_Panel.SuspendLayout();
		this.compactor_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ConsoleDLLKeybind_InfoPic).BeginInit();
		this.noConsole_Panel.SuspendLayout();
		this.noConsole_TableLayoutPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.noConsoleInjection_InfoPic).BeginInit();
		this.noBackend_Panel.SuspendLayout();
		this.tableLayoutPanel7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.noBackendInjection_InfoPic).BeginInit();
		this.singleplayerSettings_Panel.SuspendLayout();
		this.tableLayoutPanel9.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		this.panel4.SuspendLayout();
		base.SuspendLayout();
		this.daily5.BackColor = System.Drawing.Color.FromArgb(87, 164, 1);
		this.daily5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily5.Location = new System.Drawing.Point(485, 774);
		this.daily5.Name = "daily5";
		this.daily5.Size = new System.Drawing.Size(109, 120);
		this.daily5.TabIndex = 28;
		this.daily5.TabStop = false;
		this.selectdaily4.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily4.FormattingEnabled = true;
		this.selectdaily4.Location = new System.Drawing.Point(372, 872);
		this.selectdaily4.Name = "selectdaily4";
		this.selectdaily4.Size = new System.Drawing.Size(108, 24);
		this.selectdaily4.TabIndex = 27;
		this.selectdaily4.TabStop = false;
		this.selectdaily4.DropDown += new System.EventHandler(this.selectdaily4_DropDown);
		this.selectdaily5.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily5.FormattingEnabled = true;
		this.selectdaily5.Location = new System.Drawing.Point(485, 872);
		this.selectdaily5.Name = "selectdaily5";
		this.selectdaily5.Size = new System.Drawing.Size(109, 24);
		this.selectdaily5.TabIndex = 29;
		this.selectdaily5.TabStop = false;
		this.selectdaily5.DropDown += new System.EventHandler(this.selectdaily5_DropDown);
		this.daily4.BackColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.daily4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily4.Location = new System.Drawing.Point(372, 774);
		this.daily4.Name = "daily4";
		this.daily4.Size = new System.Drawing.Size(108, 120);
		this.daily4.TabIndex = 26;
		this.daily4.TabStop = false;
		this.daily3.BackColor = System.Drawing.Color.FromArgb(87, 164, 1);
		this.daily3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily3.Location = new System.Drawing.Point(600, 647);
		this.daily3.Name = "daily3";
		this.daily3.Size = new System.Drawing.Size(109, 121);
		this.daily3.TabIndex = 30;
		this.daily3.TabStop = false;
		this.selectdaily3.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily3.FormattingEnabled = true;
		this.selectdaily3.Location = new System.Drawing.Point(600, 746);
		this.selectdaily3.Name = "selectdaily3";
		this.selectdaily3.Size = new System.Drawing.Size(109, 24);
		this.selectdaily3.TabIndex = 25;
		this.selectdaily3.TabStop = false;
		this.selectdaily3.DropDown += new System.EventHandler(this.selectdaily6_DropDown);
		this.selectdaily6.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily6.FormattingEnabled = true;
		this.selectdaily6.Location = new System.Drawing.Point(600, 872);
		this.selectdaily6.Name = "selectdaily6";
		this.selectdaily6.Size = new System.Drawing.Size(109, 24);
		this.selectdaily6.TabIndex = 31;
		this.selectdaily6.TabStop = false;
		this.selectdaily6.DropDown += new System.EventHandler(this.selectdaily3_DropDown);
		this.daily6.BackColor = System.Drawing.Color.FromArgb(163, 76, 203);
		this.daily6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily6.Location = new System.Drawing.Point(600, 774);
		this.daily6.Name = "daily6";
		this.daily6.Size = new System.Drawing.Size(109, 120);
		this.daily6.TabIndex = 24;
		this.daily6.TabStop = false;
		this.selectdaily2.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily2.FormattingEnabled = true;
		this.selectdaily2.Location = new System.Drawing.Point(485, 746);
		this.selectdaily2.Name = "selectdaily2";
		this.selectdaily2.Size = new System.Drawing.Size(109, 24);
		this.selectdaily2.TabIndex = 23;
		this.selectdaily2.TabStop = false;
		this.selectdaily2.DropDown += new System.EventHandler(this.selectdaily2_DropDown);
		this.daily2.BackColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.daily2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily2.Location = new System.Drawing.Point(485, 647);
		this.daily2.Name = "daily2";
		this.daily2.Size = new System.Drawing.Size(109, 121);
		this.daily2.TabIndex = 22;
		this.daily2.TabStop = false;
		this.ItemShopWarningLabel.AutoSize = true;
		this.ItemShopWarningLabel.BackColor = System.Drawing.Color.Transparent;
		this.ItemShopWarningLabel.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ItemShopWarningLabel.ForeColor = System.Drawing.Color.White;
		this.ItemShopWarningLabel.Location = new System.Drawing.Point(14, 912);
		this.ItemShopWarningLabel.Name = "ItemShopWarningLabel";
		this.ItemShopWarningLabel.Size = new System.Drawing.Size(600, 32);
		this.ItemShopWarningLabel.TabIndex = 999;
		this.ItemShopWarningLabel.Text = "Note: If you choose a skin that doesn't exist in the verison you launch, the item shop slot will be empty\r\nAlso, the Daily Item slots in-game don't always match the exact location you set above\r\n";
		this.selectdaily1.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectdaily1.FormattingEnabled = true;
		this.selectdaily1.Location = new System.Drawing.Point(372, 746);
		this.selectdaily1.Name = "selectdaily1";
		this.selectdaily1.Size = new System.Drawing.Size(108, 24);
		this.selectdaily1.TabIndex = 20;
		this.selectdaily1.TabStop = false;
		this.selectdaily1.DropDown += new System.EventHandler(this.selectdaily1_DropDown);
		this.daily1.BackColor = System.Drawing.Color.FromArgb(163, 76, 203);
		this.daily1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.daily1.Location = new System.Drawing.Point(371, 647);
		this.daily1.Name = "daily1";
		this.daily1.Size = new System.Drawing.Size(109, 121);
		this.daily1.TabIndex = 19;
		this.daily1.TabStop = false;
		this.selectfeatured2.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectfeatured2.FormattingEnabled = true;
		this.selectfeatured2.Location = new System.Drawing.Point(199, 872);
		this.selectfeatured2.Name = "selectfeatured2";
		this.selectfeatured2.Size = new System.Drawing.Size(167, 24);
		this.selectfeatured2.TabIndex = 18;
		this.selectfeatured2.TabStop = false;
		this.selectfeatured2.DropDown += new System.EventHandler(this.selectfeatured2_DropDown);
		this.selectfeatured1.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.selectfeatured1.FormattingEnabled = true;
		this.selectfeatured1.Location = new System.Drawing.Point(27, 872);
		this.selectfeatured1.Name = "selectfeatured1";
		this.selectfeatured1.Size = new System.Drawing.Size(167, 24);
		this.selectfeatured1.TabIndex = 17;
		this.selectfeatured1.TabStop = false;
		this.selectfeatured1.DropDown += new System.EventHandler(this.selectfeatured1_DropDown);
		this.featured1.BackColor = System.Drawing.Color.FromArgb(213, 110, 16);
		this.featured1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.featured1.Location = new System.Drawing.Point(27, 647);
		this.featured1.Name = "featured1";
		this.featured1.Size = new System.Drawing.Size(167, 247);
		this.featured1.TabIndex = 16;
		this.featured1.TabStop = false;
		this.featured2.BackColor = System.Drawing.Color.FromArgb(98, 185, 1);
		this.featured2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.featured2.Location = new System.Drawing.Point(199, 647);
		this.featured2.Name = "featured2";
		this.featured2.Size = new System.Drawing.Size(167, 247);
		this.featured2.TabIndex = 15;
		this.featured2.TabStop = false;
		this.vbucksText.BackColor = System.Drawing.Color.FromArgb(0, 5, 32);
		this.vbucksText.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.vbucksText.Font = new System.Drawing.Font("Burbank Big Cd Bk", 27.84906f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.vbucksText.ForeColor = System.Drawing.Color.White;
		this.vbucksText.Location = new System.Drawing.Point(80, 968);
		this.vbucksText.Name = "vbucksText";
		this.vbucksText.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.vbucksText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.vbucksText.Size = new System.Drawing.Size(257, 35);
		this.vbucksText.TabIndex = 999;
		this.vbucksText.TabStop = false;
		this.vbucksText.Text = "";
		this.vbucksText.TextChanged += new System.EventHandler(this.vbucksText_TextChanged);
		this.ChangeVBucks_Picture.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_ChangeVBucks;
		this.ChangeVBucks_Picture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.ChangeVBucks_Picture.Location = new System.Drawing.Point(14, 950);
		this.ChangeVBucks_Picture.Name = "ChangeVBucks_Picture";
		this.ChangeVBucks_Picture.Size = new System.Drawing.Size(338, 70);
		this.ChangeVBucks_Picture.TabIndex = 9;
		this.ChangeVBucks_Picture.TabStop = false;
		this.backendOptionsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.backendOptionsLabel.AutoSize = true;
		this.backendOptionsLabel.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.backendOptionsLabel.ForeColor = System.Drawing.Color.White;
		this.backendOptionsLabel.Location = new System.Drawing.Point(0, 1);
		this.backendOptionsLabel.Margin = new System.Windows.Forms.Padding(0);
		this.backendOptionsLabel.Name = "backendOptionsLabel";
		this.backendOptionsLabel.Size = new System.Drawing.Size(176, 18);
		this.backendOptionsLabel.TabIndex = 999;
		this.backendOptionsLabel.Text = "Local Backend Options:";
		this.detachedOptions_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.detachedOptions_Panel.Controls.Add(this.StartNoBackend_Checkbox);
		this.detachedOptions_Panel.Controls.Add(this.StartBackendDetached_Checkbox);
		this.detachedOptions_Panel.Location = new System.Drawing.Point(365, 1311);
		this.detachedOptions_Panel.Name = "detachedOptions_Panel";
		this.detachedOptions_Panel.Size = new System.Drawing.Size(358, 41);
		this.detachedOptions_Panel.TabIndex = 999;
		this.StartNoBackend_Checkbox.AutoSize = true;
		this.StartNoBackend_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.StartNoBackend_Checkbox.CheckedState.BorderRadius = 0;
		this.StartNoBackend_Checkbox.CheckedState.BorderThickness = 0;
		this.StartNoBackend_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.StartNoBackend_Checkbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.StartNoBackend_Checkbox.ForeColor = System.Drawing.Color.White;
		this.StartNoBackend_Checkbox.Location = new System.Drawing.Point(233, 10);
		this.StartNoBackend_Checkbox.Name = "StartNoBackend_Checkbox";
		this.StartNoBackend_Checkbox.Size = new System.Drawing.Size(113, 22);
		this.StartNoBackend_Checkbox.TabIndex = 999;
		this.StartNoBackend_Checkbox.TabStop = false;
		this.StartNoBackend_Checkbox.Text = "No Backend";
		this.StartNoBackend_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.StartNoBackend_Checkbox.UncheckedState.BorderRadius = 0;
		this.StartNoBackend_Checkbox.UncheckedState.BorderThickness = 0;
		this.StartNoBackend_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.StartNoBackend_Checkbox.CheckedChanged += new System.EventHandler(this.StartNoBackend_Checkbox_CheckedChanged);
		this.StartBackendDetached_Checkbox.AutoSize = true;
		this.StartBackendDetached_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.StartBackendDetached_Checkbox.CheckedState.BorderRadius = 0;
		this.StartBackendDetached_Checkbox.CheckedState.BorderThickness = 0;
		this.StartBackendDetached_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.StartBackendDetached_Checkbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.StartBackendDetached_Checkbox.ForeColor = System.Drawing.Color.White;
		this.StartBackendDetached_Checkbox.Location = new System.Drawing.Point(10, 10);
		this.StartBackendDetached_Checkbox.Name = "StartBackendDetached_Checkbox";
		this.StartBackendDetached_Checkbox.Size = new System.Drawing.Size(199, 22);
		this.StartBackendDetached_Checkbox.TabIndex = 999;
		this.StartBackendDetached_Checkbox.TabStop = false;
		this.StartBackendDetached_Checkbox.Text = "Start Detached Backend";
		this.StartBackendDetached_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.StartBackendDetached_Checkbox.UncheckedState.BorderRadius = 0;
		this.StartBackendDetached_Checkbox.UncheckedState.BorderThickness = 0;
		this.StartBackendDetached_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.StartBackendDetached_Checkbox.CheckedChanged += new System.EventHandler(this.StartBackendDetached_Checkbox_CheckedChanged);
		this.LocalBackendOptions_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.LocalBackendOptions_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.LocalBackendOptions_InfoPic.Location = new System.Drawing.Point(176, 0);
		this.LocalBackendOptions_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.LocalBackendOptions_InfoPic.Name = "LocalBackendOptions_InfoPic";
		this.LocalBackendOptions_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.LocalBackendOptions_InfoPic.TabIndex = 115;
		this.LocalBackendOptions_InfoPic.TabStop = false;
		this.LocalBackendOptions_InfoPic.MouseHover += new System.EventHandler(this.LocalBackendOptions_InfoPic_MouseHover);
		this.SAC_InfoPic.BackColor = System.Drawing.Color.FromArgb(0, 5, 32);
		this.SAC_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.SAC_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.SAC_InfoPic.Location = new System.Drawing.Point(668, 960);
		this.SAC_InfoPic.Name = "SAC_InfoPic";
		this.SAC_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.SAC_InfoPic.TabIndex = 109;
		this.SAC_InfoPic.TabStop = false;
		this.SAC_InfoPic.MouseHover += new System.EventHandler(this.SAC_InfoPic_MouseHover);
		this.SAC_Textbox.BorderThickness = 0;
		this.SAC_Textbox.CustomizableEdges = customizableEdges;
		this.SAC_Textbox.DefaultText = "";
		this.SAC_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.SAC_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.SAC_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.SAC_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.SAC_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.SAC_Textbox.Font = new System.Drawing.Font("Arial", 8.830189f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.SAC_Textbox.ForeColor = System.Drawing.Color.Black;
		this.SAC_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.SAC_Textbox.Location = new System.Drawing.Point(373, 984);
		this.SAC_Textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.SAC_Textbox.Name = "SAC_Textbox";
		this.SAC_Textbox.PasswordChar = '\0';
		this.SAC_Textbox.PlaceholderForeColor = System.Drawing.Color.DimGray;
		this.SAC_Textbox.PlaceholderText = "Enter any creator code here:";
		this.SAC_Textbox.SelectedText = "";
		this.SAC_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges2;
		this.SAC_Textbox.Size = new System.Drawing.Size(339, 26);
		this.SAC_Textbox.TabIndex = 999;
		this.SAC_Textbox.TabStop = false;
		this.SAC_Textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.AddSAC_Picture.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_AddSAC;
		this.AddSAC_Picture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.AddSAC_Picture.Location = new System.Drawing.Point(364, 950);
		this.AddSAC_Picture.Name = "AddSAC_Picture";
		this.AddSAC_Picture.Size = new System.Drawing.Size(358, 70);
		this.AddSAC_Picture.TabIndex = 106;
		this.AddSAC_Picture.TabStop = false;
		this.ServerArgs_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.ServerArgs_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ServerArgs_InfoPic.Location = new System.Drawing.Point(272, 0);
		this.ServerArgs_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.ServerArgs_InfoPic.Name = "ServerArgs_InfoPic";
		this.ServerArgs_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.ServerArgs_InfoPic.TabIndex = 102;
		this.ServerArgs_InfoPic.TabStop = false;
		this.ServerArgs_InfoPic.MouseHover += new System.EventHandler(this.ServerArgs_InfoPic_MouseHover);
		this.GameArgs_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.GameArgs_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.GameArgs_InfoPic.Location = new System.Drawing.Point(264, 0);
		this.GameArgs_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.GameArgs_InfoPic.Name = "GameArgs_InfoPic";
		this.GameArgs_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.GameArgs_InfoPic.TabIndex = 101;
		this.GameArgs_InfoPic.TabStop = false;
		this.GameArgs_InfoPic.MouseHover += new System.EventHandler(this.GameArgs_InfoPic_MouseHover);
		this.BackendDLL_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.BackendDLL_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.BackendDLL_InfoPic.Location = new System.Drawing.Point(107, 0);
		this.BackendDLL_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.BackendDLL_InfoPic.Name = "BackendDLL_InfoPic";
		this.BackendDLL_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.BackendDLL_InfoPic.TabIndex = 100;
		this.BackendDLL_InfoPic.TabStop = false;
		this.BackendDLL_InfoPic.MouseHover += new System.EventHandler(this.BackendDLL_InfoPic_MouseHover);
		this.ConsoleDLL_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.ConsoleDLL_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ConsoleDLL_InfoPic.Location = new System.Drawing.Point(209, 0);
		this.ConsoleDLL_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.ConsoleDLL_InfoPic.Name = "ConsoleDLL_InfoPic";
		this.ConsoleDLL_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.ConsoleDLL_InfoPic.TabIndex = 99;
		this.ConsoleDLL_InfoPic.TabStop = false;
		this.ConsoleDLL_InfoPic.MouseHover += new System.EventHandler(this.ConsoleDLL_InfoPic_MouseHover);
		this.ServerArgs_TextBox.BorderThickness = 0;
		this.ServerArgs_TextBox.CustomizableEdges = customizableEdges3;
		this.ServerArgs_TextBox.DefaultText = "";
		this.ServerArgs_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.ServerArgs_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.ServerArgs_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.ServerArgs_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.ServerArgs_TextBox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ServerArgs_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.ServerArgs_TextBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ServerArgs_TextBox.ForeColor = System.Drawing.Color.White;
		this.ServerArgs_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.ServerArgs_TextBox.Location = new System.Drawing.Point(365, 1239);
		this.ServerArgs_TextBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.ServerArgs_TextBox.Name = "ServerArgs_TextBox";
		this.ServerArgs_TextBox.PasswordChar = '\0';
		this.ServerArgs_TextBox.PlaceholderText = "";
		this.ServerArgs_TextBox.SelectedText = "";
		this.ServerArgs_TextBox.ShadowDecoration.CustomizableEdges = customizableEdges4;
		this.ServerArgs_TextBox.Size = new System.Drawing.Size(358, 36);
		this.ServerArgs_TextBox.TabIndex = 999;
		this.ServerArgs_TextBox.TabStop = false;
		this.BackendDLL_BrowseButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.BackendDLL_BrowseButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_BrowseIcon;
		this.BackendDLL_BrowseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.BackendDLL_BrowseButton.CustomizableEdges = customizableEdges5;
		this.BackendDLL_BrowseButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.BackendDLL_BrowseButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.BackendDLL_BrowseButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.BackendDLL_BrowseButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.BackendDLL_BrowseButton.FillColor = System.Drawing.Color.Transparent;
		this.BackendDLL_BrowseButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.BackendDLL_BrowseButton.ForeColor = System.Drawing.Color.White;
		this.BackendDLL_BrowseButton.Location = new System.Drawing.Point(688, 1127);
		this.BackendDLL_BrowseButton.Name = "BackendDLL_BrowseButton";
		this.BackendDLL_BrowseButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
		this.BackendDLL_BrowseButton.Size = new System.Drawing.Size(36, 36);
		this.BackendDLL_BrowseButton.TabIndex = 999;
		this.BackendDLL_BrowseButton.TabStop = false;
		this.BackendDLL_BrowseButton.Click += new System.EventHandler(this.BackendDLL_BrowseButton_Click);
		this.BackendDLL_TextBox.BorderThickness = 0;
		this.BackendDLL_TextBox.CustomizableEdges = customizableEdges7;
		this.BackendDLL_TextBox.DefaultText = "";
		this.BackendDLL_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.BackendDLL_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.BackendDLL_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.BackendDLL_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.BackendDLL_TextBox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.BackendDLL_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.BackendDLL_TextBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.BackendDLL_TextBox.ForeColor = System.Drawing.Color.White;
		this.BackendDLL_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.BackendDLL_TextBox.Location = new System.Drawing.Point(365, 1127);
		this.BackendDLL_TextBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.BackendDLL_TextBox.Name = "BackendDLL_TextBox";
		this.BackendDLL_TextBox.PasswordChar = '\0';
		this.BackendDLL_TextBox.PlaceholderText = "";
		this.BackendDLL_TextBox.ReadOnly = true;
		this.BackendDLL_TextBox.SelectedText = "";
		this.BackendDLL_TextBox.ShadowDecoration.CustomizableEdges = customizableEdges8;
		this.BackendDLL_TextBox.Size = new System.Drawing.Size(316, 36);
		this.BackendDLL_TextBox.TabIndex = 999;
		this.BackendDLL_TextBox.TabStop = false;
		this.BackendDLL_TextBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BackendDLL_Textbox_MouseDown);
		this.ConsoleDLL_BrowseButton.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConsoleDLL_BrowseButton.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_BrowseIcon;
		this.ConsoleDLL_BrowseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ConsoleDLL_BrowseButton.CustomizableEdges = customizableEdges9;
		this.ConsoleDLL_BrowseButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.ConsoleDLL_BrowseButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.ConsoleDLL_BrowseButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.ConsoleDLL_BrowseButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.ConsoleDLL_BrowseButton.FillColor = System.Drawing.Color.Transparent;
		this.ConsoleDLL_BrowseButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ConsoleDLL_BrowseButton.ForeColor = System.Drawing.Color.White;
		this.ConsoleDLL_BrowseButton.Location = new System.Drawing.Point(317, 1127);
		this.ConsoleDLL_BrowseButton.Name = "ConsoleDLL_BrowseButton";
		this.ConsoleDLL_BrowseButton.ShadowDecoration.CustomizableEdges = customizableEdges10;
		this.ConsoleDLL_BrowseButton.Size = new System.Drawing.Size(36, 36);
		this.ConsoleDLL_BrowseButton.TabIndex = 999;
		this.ConsoleDLL_BrowseButton.TabStop = false;
		this.ConsoleDLL_BrowseButton.Click += new System.EventHandler(this.UnrealConsoleDLL_BrowseButton_Click);
		this.ConsoleDLL_TextBox.BorderThickness = 0;
		this.ConsoleDLL_TextBox.CustomizableEdges = customizableEdges11;
		this.ConsoleDLL_TextBox.DefaultText = "";
		this.ConsoleDLL_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.ConsoleDLL_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.ConsoleDLL_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.ConsoleDLL_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.ConsoleDLL_TextBox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConsoleDLL_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.ConsoleDLL_TextBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ConsoleDLL_TextBox.ForeColor = System.Drawing.Color.White;
		this.ConsoleDLL_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.ConsoleDLL_TextBox.Location = new System.Drawing.Point(117, 1127);
		this.ConsoleDLL_TextBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.ConsoleDLL_TextBox.Name = "ConsoleDLL_TextBox";
		this.ConsoleDLL_TextBox.PasswordChar = '\0';
		this.ConsoleDLL_TextBox.PlaceholderText = "";
		this.ConsoleDLL_TextBox.ReadOnly = true;
		this.ConsoleDLL_TextBox.SelectedText = "";
		this.ConsoleDLL_TextBox.ShadowDecoration.CustomizableEdges = customizableEdges12;
		this.ConsoleDLL_TextBox.Size = new System.Drawing.Size(193, 36);
		this.ConsoleDLL_TextBox.TabIndex = 999;
		this.ConsoleDLL_TextBox.TabStop = false;
		this.ConsoleDLL_TextBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ConsoleDLL_Textbox_MouseDown);
		this.ServerLaunchArgs_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.ServerLaunchArgs_Label.AutoSize = true;
		this.ServerLaunchArgs_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.ServerLaunchArgs_Label.ForeColor = System.Drawing.Color.White;
		this.ServerLaunchArgs_Label.Location = new System.Drawing.Point(0, 1);
		this.ServerLaunchArgs_Label.Margin = new System.Windows.Forms.Padding(0);
		this.ServerLaunchArgs_Label.Name = "ServerLaunchArgs_Label";
		this.ServerLaunchArgs_Label.Size = new System.Drawing.Size(272, 18);
		this.ServerLaunchArgs_Label.TabIndex = 999;
		this.ServerLaunchArgs_Label.Text = "Additional Server Client Launch Args:";
		this.GameLaunchArgs_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.GameLaunchArgs_Label.AutoSize = true;
		this.GameLaunchArgs_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.GameLaunchArgs_Label.ForeColor = System.Drawing.Color.White;
		this.GameLaunchArgs_Label.Location = new System.Drawing.Point(0, 1);
		this.GameLaunchArgs_Label.Margin = new System.Windows.Forms.Padding(0);
		this.GameLaunchArgs_Label.Name = "GameLaunchArgs_Label";
		this.GameLaunchArgs_Label.Size = new System.Drawing.Size(264, 18);
		this.GameLaunchArgs_Label.TabIndex = 999;
		this.GameLaunchArgs_Label.Text = "Additional Game Client Launch Args:";
		this.BackendDLL_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.BackendDLL_Label.AutoSize = true;
		this.BackendDLL_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.BackendDLL_Label.ForeColor = System.Drawing.Color.White;
		this.BackendDLL_Label.Location = new System.Drawing.Point(0, 1);
		this.BackendDLL_Label.Margin = new System.Windows.Forms.Padding(0);
		this.BackendDLL_Label.Name = "BackendDLL_Label";
		this.BackendDLL_Label.Size = new System.Drawing.Size(107, 18);
		this.BackendDLL_Label.TabIndex = 999;
		this.BackendDLL_Label.Text = "Backend DLL:";
		this.UnrealConsoleDLL_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.UnrealConsoleDLL_Label.AutoSize = true;
		this.UnrealConsoleDLL_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.UnrealConsoleDLL_Label.ForeColor = System.Drawing.Color.White;
		this.UnrealConsoleDLL_Label.Location = new System.Drawing.Point(0, 1);
		this.UnrealConsoleDLL_Label.Margin = new System.Windows.Forms.Padding(0);
		this.UnrealConsoleDLL_Label.Name = "UnrealConsoleDLL_Label";
		this.UnrealConsoleDLL_Label.Size = new System.Drawing.Size(209, 18);
		this.UnrealConsoleDLL_Label.TabIndex = 999;
		this.UnrealConsoleDLL_Label.Text = "Unreal Engine Console DLL:";
		this.GameArgs_TextBox.BorderThickness = 0;
		this.GameArgs_TextBox.CustomizableEdges = customizableEdges13;
		this.GameArgs_TextBox.DefaultText = "";
		this.GameArgs_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.GameArgs_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.GameArgs_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.GameArgs_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.GameArgs_TextBox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.GameArgs_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.GameArgs_TextBox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.GameArgs_TextBox.ForeColor = System.Drawing.Color.White;
		this.GameArgs_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.GameArgs_TextBox.Location = new System.Drawing.Point(15, 1239);
		this.GameArgs_TextBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.GameArgs_TextBox.Name = "GameArgs_TextBox";
		this.GameArgs_TextBox.PasswordChar = '\0';
		this.GameArgs_TextBox.PlaceholderText = "";
		this.GameArgs_TextBox.SelectedText = "";
		this.GameArgs_TextBox.ShadowDecoration.CustomizableEdges = customizableEdges14;
		this.GameArgs_TextBox.Size = new System.Drawing.Size(338, 36);
		this.GameArgs_TextBox.TabIndex = 999;
		this.GameArgs_TextBox.TabStop = false;
		this.resetSettingsButton.CustomizableEdges = customizableEdges15;
		this.resetSettingsButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.resetSettingsButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.resetSettingsButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.resetSettingsButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.resetSettingsButton.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.resetSettingsButton.Font = new System.Drawing.Font("Burbank Big Cd Bk", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.resetSettingsButton.ForeColor = System.Drawing.Color.Black;
		this.resetSettingsButton.Location = new System.Drawing.Point(14, 1358);
		this.resetSettingsButton.Name = "resetSettingsButton";
		this.resetSettingsButton.ShadowDecoration.CustomizableEdges = customizableEdges16;
		this.resetSettingsButton.Size = new System.Drawing.Size(338, 47);
		this.resetSettingsButton.TabIndex = 999;
		this.resetSettingsButton.TabStop = false;
		this.resetSettingsButton.Text = "RESET ALL";
		this.resetSettingsButton.Click += new System.EventHandler(this.ResetButton_Click);
		this.applySettingsButton.CustomizableEdges = customizableEdges17;
		this.applySettingsButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.applySettingsButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.applySettingsButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.applySettingsButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.applySettingsButton.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.applySettingsButton.Font = new System.Drawing.Font("Burbank Big Cd Bk", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.applySettingsButton.ForeColor = System.Drawing.Color.Black;
		this.applySettingsButton.Location = new System.Drawing.Point(364, 1358);
		this.applySettingsButton.Name = "applySettingsButton";
		this.applySettingsButton.ShadowDecoration.CustomizableEdges = customizableEdges18;
		this.applySettingsButton.Size = new System.Drawing.Size(358, 47);
		this.applySettingsButton.TabIndex = 999;
		this.applySettingsButton.TabStop = false;
		this.applySettingsButton.Text = "APPLY ALL";
		this.applySettingsButton.Click += new System.EventHandler(this.applySettings_Click);
		this.tableLayoutPanel1.AutoSize = true;
		this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel1.ColumnCount = 1;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.SingleplayerEventWarning_Label, 0, 0);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(253, 111);
		this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 2;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel1.Size = new System.Drawing.Size(215, 143);
		this.tableLayoutPanel1.TabIndex = 11;
		this.tableLayoutPanel1.TabStop = true;
		this.label2.AutoSize = true;
		this.label2.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label2.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label2.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.label2.Location = new System.Drawing.Point(0, 122);
		this.label2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(124, 18);
		this.label2.TabIndex = 8;
		this.label2.Text = "cheat startevent";
		this.SingleplayerEventWarning_Label.AutoSize = true;
		this.SingleplayerEventWarning_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.SingleplayerEventWarning_Label.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.SingleplayerEventWarning_Label.ForeColor = System.Drawing.Color.White;
		this.SingleplayerEventWarning_Label.Location = new System.Drawing.Point(0, 0);
		this.SingleplayerEventWarning_Label.Margin = new System.Windows.Forms.Padding(0);
		this.SingleplayerEventWarning_Label.Name = "SingleplayerEventWarning_Label";
		this.SingleplayerEventWarning_Label.Size = new System.Drawing.Size(210, 112);
		this.SingleplayerEventWarning_Label.TabIndex = 7;
		this.SingleplayerEventWarning_Label.Text = "\"Event\" will only load events if\r\nthe version you launch contains \r\nan event\r\n\r\nOnce you're on the Battle Bus, \r\nthe event will automatically start \r\nafter 90 seconds";
		this.InfiniteMaterials_Checkbox.AutoSize = true;
		this.InfiniteMaterials_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.InfiniteMaterials_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.InfiniteMaterials_Checkbox.CheckedState.BorderRadius = 0;
		this.InfiniteMaterials_Checkbox.CheckedState.BorderThickness = 0;
		this.InfiniteMaterials_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.InfiniteMaterials_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.InfiniteMaterials_Checkbox.ForeColor = System.Drawing.Color.White;
		this.InfiniteMaterials_Checkbox.Location = new System.Drawing.Point(13, 318);
		this.InfiniteMaterials_Checkbox.Name = "InfiniteMaterials_Checkbox";
		this.InfiniteMaterials_Checkbox.Size = new System.Drawing.Size(151, 23);
		this.InfiniteMaterials_Checkbox.TabIndex = 12;
		this.InfiniteMaterials_Checkbox.Text = "Infinite Materials";
		this.InfiniteMaterials_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.InfiniteMaterials_Checkbox.UncheckedState.BorderRadius = 0;
		this.InfiniteMaterials_Checkbox.UncheckedState.BorderThickness = 0;
		this.InfiniteMaterials_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.InfiniteMaterials_Checkbox.UseVisualStyleBackColor = false;
		this.InfiniteAmmo_Checkbox.AutoSize = true;
		this.InfiniteAmmo_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.InfiniteAmmo_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.InfiniteAmmo_Checkbox.CheckedState.BorderRadius = 0;
		this.InfiniteAmmo_Checkbox.CheckedState.BorderThickness = 0;
		this.InfiniteAmmo_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.InfiniteAmmo_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.InfiniteAmmo_Checkbox.ForeColor = System.Drawing.Color.White;
		this.InfiniteAmmo_Checkbox.Location = new System.Drawing.Point(13, 349);
		this.InfiniteAmmo_Checkbox.Name = "InfiniteAmmo_Checkbox";
		this.InfiniteAmmo_Checkbox.Size = new System.Drawing.Size(131, 23);
		this.InfiniteAmmo_Checkbox.TabIndex = 13;
		this.InfiniteAmmo_Checkbox.Text = "Infinite Ammo";
		this.InfiniteAmmo_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.InfiniteAmmo_Checkbox.UncheckedState.BorderRadius = 0;
		this.InfiniteAmmo_Checkbox.UncheckedState.BorderThickness = 0;
		this.InfiniteAmmo_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.InfiniteAmmo_Checkbox.UseVisualStyleBackColor = false;
		this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new System.Drawing.Point(0, 1405);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(724, 16);
		this.panel1.TabIndex = 999;
		this.BusCountdownTimer_Label.AutoSize = true;
		this.BusCountdownTimer_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.BusCountdownTimer_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.BusCountdownTimer_Label.ForeColor = System.Drawing.Color.White;
		this.BusCountdownTimer_Label.Location = new System.Drawing.Point(8, 47);
		this.BusCountdownTimer_Label.Name = "BusCountdownTimer_Label";
		this.BusCountdownTimer_Label.Size = new System.Drawing.Size(186, 19);
		this.BusCountdownTimer_Label.TabIndex = 3;
		this.BusCountdownTimer_Label.Text = "Auto Start Game Timer:";
		this.AutoStartBusCountdown_Textbox.BackColor = System.Drawing.Color.Transparent;
		this.AutoStartBusCountdown_Textbox.BorderThickness = 0;
		this.AutoStartBusCountdown_Textbox.CustomizableEdges = customizableEdges19;
		this.AutoStartBusCountdown_Textbox.DefaultText = "";
		this.AutoStartBusCountdown_Textbox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
		this.AutoStartBusCountdown_Textbox.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
		this.AutoStartBusCountdown_Textbox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.AutoStartBusCountdown_Textbox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
		this.AutoStartBusCountdown_Textbox.FillColor = System.Drawing.Color.Transparent;
		this.AutoStartBusCountdown_Textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.AutoStartBusCountdown_Textbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.AutoStartBusCountdown_Textbox.ForeColor = System.Drawing.Color.White;
		this.AutoStartBusCountdown_Textbox.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.AutoStartBusCountdown_Textbox.Location = new System.Drawing.Point(10, 70);
		this.AutoStartBusCountdown_Textbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		this.AutoStartBusCountdown_Textbox.Name = "AutoStartBusCountdown_Textbox";
		this.AutoStartBusCountdown_Textbox.PasswordChar = '\0';
		this.AutoStartBusCountdown_Textbox.PlaceholderText = "";
		this.AutoStartBusCountdown_Textbox.SelectedText = "";
		this.AutoStartBusCountdown_Textbox.ShadowDecoration.CustomizableEdges = customizableEdges20;
		this.AutoStartBusCountdown_Textbox.Size = new System.Drawing.Size(219, 36);
		this.AutoStartBusCountdown_Textbox.TabIndex = 999;
		this.AutoStartBusCountdown_Textbox.TabStop = false;
		this.singleplayerGamemode_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.singleplayerGamemode_Combobox.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.singleplayerGamemode_Combobox.BorderThickness = 0;
		this.singleplayerGamemode_Combobox.CustomizableEdges = customizableEdges21;
		this.singleplayerGamemode_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.singleplayerGamemode_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.singleplayerGamemode_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.singleplayerGamemode_Combobox.FocusedColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.singleplayerGamemode_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.singleplayerGamemode_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.singleplayerGamemode_Combobox.ForeColor = System.Drawing.Color.White;
		this.singleplayerGamemode_Combobox.ItemHeight = 30;
		this.singleplayerGamemode_Combobox.Items.AddRange(new object[4] { "Solos", "Playground", "Creative", "Event" });
		this.singleplayerGamemode_Combobox.Location = new System.Drawing.Point(254, 70);
		this.singleplayerGamemode_Combobox.Name = "singleplayerGamemode_Combobox";
		this.singleplayerGamemode_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges22;
		this.singleplayerGamemode_Combobox.Size = new System.Drawing.Size(215, 36);
		this.singleplayerGamemode_Combobox.TabIndex = 5;
		this.Gamemode_Header_Label.AutoSize = true;
		this.Gamemode_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.Gamemode_Header_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.Gamemode_Header_Label.ForeColor = System.Drawing.Color.White;
		this.Gamemode_Header_Label.Location = new System.Drawing.Point(254, 47);
		this.Gamemode_Header_Label.Name = "Gamemode_Header_Label";
		this.Gamemode_Header_Label.Size = new System.Drawing.Size(102, 19);
		this.Gamemode_Header_Label.TabIndex = 4;
		this.Gamemode_Header_Label.Text = "Gamemode:";
		this.ManuallyConnect_Step1_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnCount = 2;
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.Controls.Add(this.ConsoleDLL_InfoPic, 1, 0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Controls.Add(this.UnrealConsoleDLL_Label, 0, 0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Location = new System.Drawing.Point(117, 1104);
		this.ManuallyConnect_Step1_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Name = "ManuallyConnect_Step1_TableLayoutPanel";
		this.ManuallyConnect_Step1_TableLayoutPanel.RowCount = 1;
		this.ManuallyConnect_Step1_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.Size = new System.Drawing.Size(236, 20);
		this.ManuallyConnect_Step1_TableLayoutPanel.TabIndex = 999;
		this.tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel2.ColumnCount = 2;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Controls.Add(this.BackendDLL_InfoPic, 1, 0);
		this.tableLayoutPanel2.Controls.Add(this.BackendDLL_Label, 0, 0);
		this.tableLayoutPanel2.Location = new System.Drawing.Point(365, 1103);
		this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 1;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.Size = new System.Drawing.Size(359, 20);
		this.tableLayoutPanel2.TabIndex = 999;
		this.tableLayoutPanel3.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel3.ColumnCount = 2;
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.Controls.Add(this.GameArgs_InfoPic, 1, 0);
		this.tableLayoutPanel3.Controls.Add(this.GameLaunchArgs_Label, 0, 0);
		this.tableLayoutPanel3.Location = new System.Drawing.Point(15, 1217);
		this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel3.Name = "tableLayoutPanel3";
		this.tableLayoutPanel3.RowCount = 1;
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel3.Size = new System.Drawing.Size(338, 20);
		this.tableLayoutPanel3.TabIndex = 999;
		this.tableLayoutPanel4.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel4.ColumnCount = 2;
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.Controls.Add(this.ServerArgs_InfoPic, 1, 0);
		this.tableLayoutPanel4.Controls.Add(this.ServerLaunchArgs_Label, 0, 0);
		this.tableLayoutPanel4.Location = new System.Drawing.Point(365, 1217);
		this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel4.Name = "tableLayoutPanel4";
		this.tableLayoutPanel4.RowCount = 1;
		this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel4.Size = new System.Drawing.Size(358, 20);
		this.tableLayoutPanel4.TabIndex = 999;
		this.tableLayoutPanel5.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel5.ColumnCount = 2;
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.Controls.Add(this.LocalBackendOptions_InfoPic, 1, 0);
		this.tableLayoutPanel5.Controls.Add(this.backendOptionsLabel, 0, 0);
		this.tableLayoutPanel5.Location = new System.Drawing.Point(365, 1288);
		this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel5.Name = "tableLayoutPanel5";
		this.tableLayoutPanel5.RowCount = 1;
		this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel5.Size = new System.Drawing.Size(358, 20);
		this.tableLayoutPanel5.TabIndex = 999;
		this.tableLayoutPanel6.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.tableLayoutPanel6.ColumnCount = 2;
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.Controls.Add(this.Compactor_InfoPic, 1, 0);
		this.tableLayoutPanel6.Controls.Add(this.label4, 0, 0);
		this.tableLayoutPanel6.Location = new System.Drawing.Point(15, 1288);
		this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel6.Name = "tableLayoutPanel6";
		this.tableLayoutPanel6.RowCount = 1;
		this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel6.Size = new System.Drawing.Size(338, 20);
		this.tableLayoutPanel6.TabIndex = 999;
		this.Compactor_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.Compactor_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.Compactor_InfoPic.Location = new System.Drawing.Point(127, 0);
		this.Compactor_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.Compactor_InfoPic.Name = "Compactor_InfoPic";
		this.Compactor_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.Compactor_InfoPic.TabIndex = 115;
		this.Compactor_InfoPic.TabStop = false;
		this.Compactor_InfoPic.MouseHover += new System.EventHandler(this.Compactor_InfoPic_MouseHover);
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label4.ForeColor = System.Drawing.Color.White;
		this.label4.Location = new System.Drawing.Point(0, 1);
		this.label4.Margin = new System.Windows.Forms.Padding(0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(127, 18);
		this.label4.TabIndex = 999;
		this.label4.Text = "Save Disk Space";
		this.compactor_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.compactor_Panel.Controls.Add(this.compactor_TableLayoutPanel);
		this.compactor_Panel.Location = new System.Drawing.Point(15, 1311);
		this.compactor_Panel.Name = "compactor_Panel";
		this.compactor_Panel.Size = new System.Drawing.Size(338, 41);
		this.compactor_Panel.TabIndex = 999;
		this.compactor_TableLayoutPanel.ColumnCount = 3;
		this.compactor_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.compactor_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.compactor_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.compactor_TableLayoutPanel.Controls.Add(this.openCompactor_Button, 0, 0);
		this.compactor_TableLayoutPanel.Controls.Add(this.ProjectRebootV3_GitHub_Link, 2, 0);
		this.compactor_TableLayoutPanel.Controls.Add(this.label5, 1, 0);
		this.compactor_TableLayoutPanel.Location = new System.Drawing.Point(8, 9);
		this.compactor_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.compactor_TableLayoutPanel.Name = "compactor_TableLayoutPanel";
		this.compactor_TableLayoutPanel.RowCount = 1;
		this.compactor_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.compactor_TableLayoutPanel.Size = new System.Drawing.Size(320, 24);
		this.compactor_TableLayoutPanel.TabIndex = 999;
		this.openCompactor_Button.CustomizableEdges = customizableEdges23;
		this.openCompactor_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.openCompactor_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.openCompactor_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.openCompactor_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.openCompactor_Button.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.openCompactor_Button.ForeColor = System.Drawing.Color.White;
		this.openCompactor_Button.Location = new System.Drawing.Point(0, 0);
		this.openCompactor_Button.Margin = new System.Windows.Forms.Padding(0);
		this.openCompactor_Button.Name = "openCompactor_Button";
		this.openCompactor_Button.ShadowDecoration.CustomizableEdges = customizableEdges24;
		this.openCompactor_Button.Size = new System.Drawing.Size(106, 24);
		this.openCompactor_Button.TabIndex = 999;
		this.openCompactor_Button.TabStop = false;
		this.openCompactor_Button.Text = "Compactor";
		this.openCompactor_Button.Click += new System.EventHandler(this.openCompactor_Button_Click);
		this.openCompactor_Button.MouseHover += new System.EventHandler(this.openCompactor_Button_MouseHover);
		this.ProjectRebootV3_GitHub_Link.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.ProjectRebootV3_GitHub_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ProjectRebootV3_GitHub_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.ProjectRebootV3_GitHub_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.ProjectRebootV3_GitHub_Link.Location = new System.Drawing.Point(216, 3);
		this.ProjectRebootV3_GitHub_Link.Margin = new System.Windows.Forms.Padding(0);
		this.ProjectRebootV3_GitHub_Link.Name = "ProjectRebootV3_GitHub_Link";
		this.ProjectRebootV3_GitHub_Link.Size = new System.Drawing.Size(55, 18);
		this.ProjectRebootV3_GitHub_Link.TabIndex = 999;
		this.ProjectRebootV3_GitHub_Link.TabStop = true;
		this.ProjectRebootV3_GitHub_Link.Text = "Freaky";
		this.ProjectRebootV3_GitHub_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ProjectRebootV3_GitHub_Link_LinkClicked);
		this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label5.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label5.ForeColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(106, 3);
		this.label5.Margin = new System.Windows.Forms.Padding(0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(110, 18);
		this.label5.TabIndex = 999;
		this.label5.Text = " -  Provided by";
		this.tableLayoutPanel8.ColumnCount = 2;
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.Controls.Add(this.ConsoleDLLKeybind_InfoPic, 0, 0);
		this.tableLayoutPanel8.Controls.Add(this.label6, 0, 0);
		this.tableLayoutPanel8.Location = new System.Drawing.Point(15, 1104);
		this.tableLayoutPanel8.Name = "tableLayoutPanel8";
		this.tableLayoutPanel8.RowCount = 1;
		this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel8.Size = new System.Drawing.Size(95, 19);
		this.tableLayoutPanel8.TabIndex = 999;
		this.ConsoleDLLKeybind_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.ConsoleDLLKeybind_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.ConsoleDLLKeybind_InfoPic.Location = new System.Drawing.Point(70, 0);
		this.ConsoleDLLKeybind_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.ConsoleDLLKeybind_InfoPic.Name = "ConsoleDLLKeybind_InfoPic";
		this.ConsoleDLLKeybind_InfoPic.Size = new System.Drawing.Size(20, 19);
		this.ConsoleDLLKeybind_InfoPic.TabIndex = 1019;
		this.ConsoleDLLKeybind_InfoPic.TabStop = false;
		this.ConsoleDLLKeybind_InfoPic.MouseHover += new System.EventHandler(this.ConsoleDLLKeybind_InfoPic_MouseHover);
		this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label6.ForeColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(0, 0);
		this.label6.Margin = new System.Windows.Forms.Padding(0);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(70, 18);
		this.label6.TabIndex = 999;
		this.label6.Text = "Keybind:";
		this.ConsoleDLLKeybind_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.ConsoleDLLKeybind_Combobox.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.ConsoleDLLKeybind_Combobox.BorderThickness = 0;
		this.ConsoleDLLKeybind_Combobox.CustomizableEdges = customizableEdges25;
		this.ConsoleDLLKeybind_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.ConsoleDLLKeybind_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ConsoleDLLKeybind_Combobox.DropDownWidth = 200;
		this.ConsoleDLLKeybind_Combobox.FillColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConsoleDLLKeybind_Combobox.FocusedColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConsoleDLLKeybind_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConsoleDLLKeybind_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.ConsoleDLLKeybind_Combobox.ForeColor = System.Drawing.Color.White;
		this.ConsoleDLLKeybind_Combobox.IntegralHeight = false;
		this.ConsoleDLLKeybind_Combobox.ItemHeight = 30;
		this.ConsoleDLLKeybind_Combobox.Items.AddRange(new object[32]
		{
			"Tilde", "F1", "F2", "F4", "F5", "F6", "F7", "F8", "F9", "F10",
			"F12", "F13", "F14", "F15", "F16", "F17", "F18", "F19", "F20", "F21",
			"F22", "F23", "F24", "Tab", "CapsLock", "ScrollLock", "Insert", "Delete", "Home", "End",
			"PageUp", "PageDown"
		});
		this.ConsoleDLLKeybind_Combobox.Location = new System.Drawing.Point(15, 1127);
		this.ConsoleDLLKeybind_Combobox.MaxDropDownItems = 7;
		this.ConsoleDLLKeybind_Combobox.Name = "ConsoleDLLKeybind_Combobox";
		this.ConsoleDLLKeybind_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges26;
		this.ConsoleDLLKeybind_Combobox.Size = new System.Drawing.Size(95, 36);
		this.ConsoleDLLKeybind_Combobox.StartIndex = 0;
		this.ConsoleDLLKeybind_Combobox.TabIndex = 999;
		this.ConsoleDLLKeybind_Combobox.TabStop = false;
		this.noConsoleInjection_Checkbox.AutoSize = true;
		this.noConsoleInjection_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.noConsoleInjection_Checkbox.CheckedState.BorderRadius = 0;
		this.noConsoleInjection_Checkbox.CheckedState.BorderThickness = 0;
		this.noConsoleInjection_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.noConsoleInjection_Checkbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.noConsoleInjection_Checkbox.ForeColor = System.Drawing.Color.White;
		this.noConsoleInjection_Checkbox.Location = new System.Drawing.Point(0, 0);
		this.noConsoleInjection_Checkbox.Margin = new System.Windows.Forms.Padding(0);
		this.noConsoleInjection_Checkbox.Name = "noConsoleInjection_Checkbox";
		this.noConsoleInjection_Checkbox.Size = new System.Drawing.Size(241, 22);
		this.noConsoleInjection_Checkbox.TabIndex = 999;
		this.noConsoleInjection_Checkbox.TabStop = false;
		this.noConsoleInjection_Checkbox.Text = "Disable Console DLL Injection";
		this.noConsoleInjection_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.noConsoleInjection_Checkbox.UncheckedState.BorderRadius = 0;
		this.noConsoleInjection_Checkbox.UncheckedState.BorderThickness = 0;
		this.noConsoleInjection_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.noConsoleInjection_Checkbox.CheckedChanged += new System.EventHandler(this.noConsoleInjection_Checkbox_CheckedChanged);
		this.noConsole_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.noConsole_Panel.Controls.Add(this.noConsole_TableLayoutPanel);
		this.noConsole_Panel.Location = new System.Drawing.Point(16, 1169);
		this.noConsole_Panel.Name = "noConsole_Panel";
		this.noConsole_Panel.Size = new System.Drawing.Size(337, 33);
		this.noConsole_Panel.TabIndex = 999;
		this.noConsole_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.noConsole_TableLayoutPanel.ColumnCount = 2;
		this.noConsole_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.noConsole_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.noConsole_TableLayoutPanel.Controls.Add(this.noConsoleInjection_Checkbox, 0, 0);
		this.noConsole_TableLayoutPanel.Controls.Add(this.noConsoleInjection_InfoPic, 1, 0);
		this.noConsole_TableLayoutPanel.Location = new System.Drawing.Point(7, 7);
		this.noConsole_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.noConsole_TableLayoutPanel.Name = "noConsole_TableLayoutPanel";
		this.noConsole_TableLayoutPanel.RowCount = 1;
		this.noConsole_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.noConsole_TableLayoutPanel.Size = new System.Drawing.Size(320, 21);
		this.noConsole_TableLayoutPanel.TabIndex = 999;
		this.noConsoleInjection_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.noConsoleInjection_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.noConsoleInjection_InfoPic.Location = new System.Drawing.Point(241, 0);
		this.noConsoleInjection_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.noConsoleInjection_InfoPic.Name = "noConsoleInjection_InfoPic";
		this.noConsoleInjection_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.noConsoleInjection_InfoPic.TabIndex = 99;
		this.noConsoleInjection_InfoPic.TabStop = false;
		this.noConsoleInjection_InfoPic.MouseHover += new System.EventHandler(this.noConsoleInjection_InfoPic_MouseHover);
		this.noBackend_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.noBackend_Panel.Controls.Add(this.tableLayoutPanel7);
		this.noBackend_Panel.Location = new System.Drawing.Point(365, 1169);
		this.noBackend_Panel.Name = "noBackend_Panel";
		this.noBackend_Panel.Size = new System.Drawing.Size(359, 33);
		this.noBackend_Panel.TabIndex = 999;
		this.tableLayoutPanel7.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel7.ColumnCount = 2;
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.Controls.Add(this.noBackendInjection_Checkbox, 0, 0);
		this.tableLayoutPanel7.Controls.Add(this.noBackendInjection_InfoPic, 1, 0);
		this.tableLayoutPanel7.Location = new System.Drawing.Point(7, 7);
		this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel7.Name = "tableLayoutPanel7";
		this.tableLayoutPanel7.RowCount = 1;
		this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel7.Size = new System.Drawing.Size(341, 21);
		this.tableLayoutPanel7.TabIndex = 999;
		this.noBackendInjection_Checkbox.AutoSize = true;
		this.noBackendInjection_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.noBackendInjection_Checkbox.CheckedState.BorderRadius = 0;
		this.noBackendInjection_Checkbox.CheckedState.BorderThickness = 0;
		this.noBackendInjection_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.noBackendInjection_Checkbox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.noBackendInjection_Checkbox.ForeColor = System.Drawing.Color.White;
		this.noBackendInjection_Checkbox.Location = new System.Drawing.Point(0, 0);
		this.noBackendInjection_Checkbox.Margin = new System.Windows.Forms.Padding(0);
		this.noBackendInjection_Checkbox.Name = "noBackendInjection_Checkbox";
		this.noBackendInjection_Checkbox.Size = new System.Drawing.Size(244, 22);
		this.noBackendInjection_Checkbox.TabIndex = 999;
		this.noBackendInjection_Checkbox.TabStop = false;
		this.noBackendInjection_Checkbox.Text = "Disable Backend DLL Injection";
		this.noBackendInjection_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.noBackendInjection_Checkbox.UncheckedState.BorderRadius = 0;
		this.noBackendInjection_Checkbox.UncheckedState.BorderThickness = 0;
		this.noBackendInjection_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.noBackendInjection_Checkbox.CheckedChanged += new System.EventHandler(this.noBackendInjection_Checkbox_CheckedChanged);
		this.noBackendInjection_InfoPic.BackgroundImage = ButterflyLauncher.Properties.Resources.ButterflyLauncher_InfoIcon;
		this.noBackendInjection_InfoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.noBackendInjection_InfoPic.Location = new System.Drawing.Point(244, 0);
		this.noBackendInjection_InfoPic.Margin = new System.Windows.Forms.Padding(0);
		this.noBackendInjection_InfoPic.Name = "noBackendInjection_InfoPic";
		this.noBackendInjection_InfoPic.Size = new System.Drawing.Size(20, 20);
		this.noBackendInjection_InfoPic.TabIndex = 99;
		this.noBackendInjection_InfoPic.TabStop = false;
		this.noBackendInjection_InfoPic.MouseHover += new System.EventHandler(this.noBackendInjection_InfoPic_MouseHover);
		this.label7.AutoSize = true;
		this.label7.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label7.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(6, 11);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(190, 24);
		this.label7.TabIndex = 2;
		this.label7.Text = "Before you start...";
		this.Respawning_Checkbox.AutoSize = true;
		this.Respawning_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.Respawning_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.Respawning_Checkbox.CheckedState.BorderRadius = 0;
		this.Respawning_Checkbox.CheckedState.BorderThickness = 0;
		this.Respawning_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.Respawning_Checkbox.Enabled = false;
		this.Respawning_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.Respawning_Checkbox.ForeColor = System.Drawing.Color.White;
		this.Respawning_Checkbox.Location = new System.Drawing.Point(13, 396);
		this.Respawning_Checkbox.Name = "Respawning_Checkbox";
		this.Respawning_Checkbox.Size = new System.Drawing.Size(181, 23);
		this.Respawning_Checkbox.TabIndex = 14;
		this.Respawning_Checkbox.Text = "Enable Respawning";
		this.Respawning_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.Respawning_Checkbox.UncheckedState.BorderRadius = 0;
		this.Respawning_Checkbox.UncheckedState.BorderThickness = 0;
		this.Respawning_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.Respawning_Checkbox.UseVisualStyleBackColor = false;
		this.GliderRedeploy_Checkbox.AutoSize = true;
		this.GliderRedeploy_Checkbox.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.GliderRedeploy_Checkbox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.GliderRedeploy_Checkbox.CheckedState.BorderRadius = 0;
		this.GliderRedeploy_Checkbox.CheckedState.BorderThickness = 0;
		this.GliderRedeploy_Checkbox.CheckedState.FillColor = System.Drawing.Color.FromArgb(94, 148, 255);
		this.GliderRedeploy_Checkbox.Enabled = false;
		this.GliderRedeploy_Checkbox.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.GliderRedeploy_Checkbox.ForeColor = System.Drawing.Color.White;
		this.GliderRedeploy_Checkbox.Location = new System.Drawing.Point(13, 425);
		this.GliderRedeploy_Checkbox.Name = "GliderRedeploy_Checkbox";
		this.GliderRedeploy_Checkbox.Size = new System.Drawing.Size(207, 23);
		this.GliderRedeploy_Checkbox.TabIndex = 15;
		this.GliderRedeploy_Checkbox.Text = "Enable Glider Redeploy";
		this.GliderRedeploy_Checkbox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.GliderRedeploy_Checkbox.UncheckedState.BorderRadius = 0;
		this.GliderRedeploy_Checkbox.UncheckedState.BorderThickness = 0;
		this.GliderRedeploy_Checkbox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(125, 137, 149);
		this.GliderRedeploy_Checkbox.UseVisualStyleBackColor = false;
		this.singleplayerSettings_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.singleplayerSettings_Panel.Controls.Add(this.applySingleplayerSettings_Button);
		this.singleplayerSettings_Panel.Controls.Add(this.ItemGiveMessage_Label);
		this.singleplayerSettings_Panel.Controls.Add(this.AddItemToInventoryQuantity_Label);
		this.singleplayerSettings_Panel.Controls.Add(this.itemToGiveQuantity_Combobox);
		this.singleplayerSettings_Panel.Controls.Add(this.giveItem_Button);
		this.singleplayerSettings_Panel.Controls.Add(this.AddItemToInventory_Label);
		this.singleplayerSettings_Panel.Controls.Add(this.itemToGive_Combobox);
		this.singleplayerSettings_Panel.Controls.Add(this.InGame_Label);
		this.singleplayerSettings_Panel.Controls.Add(this.label7);
		this.singleplayerSettings_Panel.Controls.Add(this.GliderRedeploy_Checkbox);
		this.singleplayerSettings_Panel.Controls.Add(this.Respawning_Checkbox);
		this.singleplayerSettings_Panel.Controls.Add(this.tableLayoutPanel9);
		this.singleplayerSettings_Panel.Controls.Add(this.BusCountdownTimer_Label);
		this.singleplayerSettings_Panel.Controls.Add(this.AutoStartBusCountdown_Textbox);
		this.singleplayerSettings_Panel.Controls.Add(this.InfiniteMaterials_Checkbox);
		this.singleplayerSettings_Panel.Controls.Add(this.InfiniteAmmo_Checkbox);
		this.singleplayerSettings_Panel.Controls.Add(this.tableLayoutPanel1);
		this.singleplayerSettings_Panel.Controls.Add(this.singleplayerGamemode_Combobox);
		this.singleplayerSettings_Panel.Controls.Add(this.Gamemode_Header_Label);
		this.singleplayerSettings_Panel.Location = new System.Drawing.Point(14, 89);
		this.singleplayerSettings_Panel.Name = "singleplayerSettings_Panel";
		this.singleplayerSettings_Panel.Size = new System.Drawing.Size(708, 459);
		this.singleplayerSettings_Panel.TabIndex = 1;
		this.applySingleplayerSettings_Button.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.applySingleplayerSettings_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
		this.applySingleplayerSettings_Button.CustomizableEdges = customizableEdges27;
		this.applySingleplayerSettings_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.applySingleplayerSettings_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.applySingleplayerSettings_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.applySingleplayerSettings_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.applySingleplayerSettings_Button.FillColor = System.Drawing.Color.FromArgb(243, 249, 44);
		this.applySingleplayerSettings_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.applySingleplayerSettings_Button.ForeColor = System.Drawing.Color.Black;
		this.applySingleplayerSettings_Button.Location = new System.Drawing.Point(599, 415);
		this.applySingleplayerSettings_Button.Name = "applySingleplayerSettings_Button";
		this.applySingleplayerSettings_Button.ShadowDecoration.CustomizableEdges = customizableEdges28;
		this.applySingleplayerSettings_Button.Size = new System.Drawing.Size(96, 32);
		this.applySingleplayerSettings_Button.TabIndex = 189;
		this.applySingleplayerSettings_Button.Text = "Apply";
		this.applySingleplayerSettings_Button.Click += new System.EventHandler(this.applySingleplayerSettings_Button_Click);
		this.ItemGiveMessage_Label.AutoSize = true;
		this.ItemGiveMessage_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ItemGiveMessage_Label.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.ItemGiveMessage_Label.ForeColor = System.Drawing.Color.White;
		this.ItemGiveMessage_Label.Location = new System.Drawing.Point(254, 414);
		this.ItemGiveMessage_Label.Margin = new System.Windows.Forms.Padding(0);
		this.ItemGiveMessage_Label.Name = "ItemGiveMessage_Label";
		this.ItemGiveMessage_Label.Size = new System.Drawing.Size(291, 32);
		this.ItemGiveMessage_Label.TabIndex = 20;
		this.ItemGiveMessage_Label.Text = "This will only add items to your inventory. \r\nIf your inventory is full, no items will be added";
		this.AddItemToInventoryQuantity_Label.AutoSize = true;
		this.AddItemToInventoryQuantity_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.AddItemToInventoryQuantity_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.AddItemToInventoryQuantity_Label.ForeColor = System.Drawing.Color.White;
		this.AddItemToInventoryQuantity_Label.Location = new System.Drawing.Point(444, 310);
		this.AddItemToInventoryQuantity_Label.Name = "AddItemToInventoryQuantity_Label";
		this.AddItemToInventoryQuantity_Label.Size = new System.Drawing.Size(79, 19);
		this.AddItemToInventoryQuantity_Label.TabIndex = 19;
		this.AddItemToInventoryQuantity_Label.Text = "Quantity:";
		this.itemToGiveQuantity_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.itemToGiveQuantity_Combobox.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGiveQuantity_Combobox.BorderThickness = 0;
		this.itemToGiveQuantity_Combobox.CustomizableEdges = customizableEdges29;
		this.itemToGiveQuantity_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.itemToGiveQuantity_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.itemToGiveQuantity_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGiveQuantity_Combobox.FocusedColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGiveQuantity_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGiveQuantity_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.itemToGiveQuantity_Combobox.ForeColor = System.Drawing.Color.White;
		this.itemToGiveQuantity_Combobox.ItemHeight = 30;
		this.itemToGiveQuantity_Combobox.Items.AddRange(new object[5] { "1", "2", "3", "4", "5" });
		this.itemToGiveQuantity_Combobox.Location = new System.Drawing.Point(444, 332);
		this.itemToGiveQuantity_Combobox.Name = "itemToGiveQuantity_Combobox";
		this.itemToGiveQuantity_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges30;
		this.itemToGiveQuantity_Combobox.Size = new System.Drawing.Size(79, 36);
		this.itemToGiveQuantity_Combobox.StartIndex = 0;
		this.itemToGiveQuantity_Combobox.TabIndex = 18;
		this.giveItem_Button.CustomizableEdges = customizableEdges31;
		this.giveItem_Button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
		this.giveItem_Button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
		this.giveItem_Button.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
		this.giveItem_Button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
		this.giveItem_Button.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.giveItem_Button.ForeColor = System.Drawing.Color.White;
		this.giveItem_Button.Location = new System.Drawing.Point(254, 374);
		this.giveItem_Button.Name = "giveItem_Button";
		this.giveItem_Button.ShadowDecoration.CustomizableEdges = customizableEdges32;
		this.giveItem_Button.Size = new System.Drawing.Size(269, 30);
		this.giveItem_Button.TabIndex = 1;
		this.giveItem_Button.Text = "Give Me Item!";
		this.giveItem_Button.Click += new System.EventHandler(this.giveItem_Button_Click);
		this.AddItemToInventory_Label.AutoSize = true;
		this.AddItemToInventory_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.AddItemToInventory_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.AddItemToInventory_Label.ForeColor = System.Drawing.Color.White;
		this.AddItemToInventory_Label.Location = new System.Drawing.Point(254, 310);
		this.AddItemToInventory_Label.Name = "AddItemToInventory_Label";
		this.AddItemToInventory_Label.Size = new System.Drawing.Size(177, 19);
		this.AddItemToInventory_Label.TabIndex = 17;
		this.AddItemToInventory_Label.Text = "Add Item to Inventory:";
		this.itemToGive_Combobox.BackColor = System.Drawing.Color.Transparent;
		this.itemToGive_Combobox.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGive_Combobox.BorderThickness = 0;
		this.itemToGive_Combobox.CustomizableEdges = customizableEdges33;
		this.itemToGive_Combobox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.itemToGive_Combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.itemToGive_Combobox.FillColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGive_Combobox.FocusedColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGive_Combobox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(5, 5, 5);
		this.itemToGive_Combobox.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.itemToGive_Combobox.ForeColor = System.Drawing.Color.White;
		this.itemToGive_Combobox.ItemHeight = 30;
		this.itemToGive_Combobox.Items.AddRange(new object[1] { "Gold Scar" });
		this.itemToGive_Combobox.Location = new System.Drawing.Point(254, 332);
		this.itemToGive_Combobox.Name = "itemToGive_Combobox";
		this.itemToGive_Combobox.ShadowDecoration.CustomizableEdges = customizableEdges34;
		this.itemToGive_Combobox.Size = new System.Drawing.Size(184, 36);
		this.itemToGive_Combobox.TabIndex = 16;
		this.itemToGive_Combobox.DropDown += new System.EventHandler(this.itemToGive_Combobox_DropDown);
		this.itemToGive_Combobox.DropDownClosed += new System.EventHandler(this.itemToGive_Combobox_DropDownClosed);
		this.InGame_Label.AutoSize = true;
		this.InGame_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.InGame_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point);
		this.InGame_Label.ForeColor = System.Drawing.Color.White;
		this.InGame_Label.Location = new System.Drawing.Point(10, 282);
		this.InGame_Label.Name = "InGame_Label";
		this.InGame_Label.Size = new System.Drawing.Size(112, 24);
		this.InGame_Label.TabIndex = 11;
		this.InGame_Label.Text = "In-Game...";
		this.tableLayoutPanel9.AutoSize = true;
		this.tableLayoutPanel9.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel9.ColumnCount = 1;
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.Controls.Add(this.label1, 0, 1);
		this.tableLayoutPanel9.Controls.Add(this.label3, 0, 0);
		this.tableLayoutPanel9.Location = new System.Drawing.Point(9, 111);
		this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel9.Name = "tableLayoutPanel9";
		this.tableLayoutPanel9.RowCount = 2;
		this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel9.Size = new System.Drawing.Size(219, 157);
		this.tableLayoutPanel9.TabIndex = 10;
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label1.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label1.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.label1.Location = new System.Drawing.Point(0, 138);
		this.label1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(109, 18);
		this.label1.TabIndex = 9;
		this.label1.Text = "cheat startbus";
		this.label3.AutoSize = true;
		this.label3.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label3.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label3.ForeColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(0, 0);
		this.label3.Margin = new System.Windows.Forms.Padding(0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(219, 128);
		this.label3.TabIndex = 6;
		this.label3.Text = resources.GetString("label3.Text");
		this.ItemShop_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ItemShop_Panel.Location = new System.Drawing.Point(14, 631);
		this.ItemShop_Panel.Name = "ItemShop_Panel";
		this.ItemShop_Panel.Size = new System.Drawing.Size(708, 278);
		this.ItemShop_Panel.TabIndex = 999;
		this.panel2.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.panel2.Controls.Add(this.SingleplayerHeaderMessage_Label);
		this.panel2.Controls.Add(this.SingleplayerSettingsHeader_Label);
		this.panel2.Location = new System.Drawing.Point(13, 16);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(709, 60);
		this.panel2.TabIndex = 1020;
		this.SingleplayerHeaderMessage_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.SingleplayerHeaderMessage_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.SingleplayerHeaderMessage_Label.ForeColor = System.Drawing.Color.White;
		this.SingleplayerHeaderMessage_Label.Location = new System.Drawing.Point(6, 36);
		this.SingleplayerHeaderMessage_Label.Name = "SingleplayerHeaderMessage_Label";
		this.SingleplayerHeaderMessage_Label.Size = new System.Drawing.Size(690, 21);
		this.SingleplayerHeaderMessage_Label.TabIndex = 1007;
		this.SingleplayerHeaderMessage_Label.Text = "Customize your singleplayer experience to re-live old Fortnite exactly how you want!";
		this.SingleplayerSettingsHeader_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.SingleplayerSettingsHeader_Label.Font = new System.Drawing.Font("Arial", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.SingleplayerSettingsHeader_Label.ForeColor = System.Drawing.Color.White;
		this.SingleplayerSettingsHeader_Label.Location = new System.Drawing.Point(2, 6);
		this.SingleplayerSettingsHeader_Label.Name = "SingleplayerSettingsHeader_Label";
		this.SingleplayerSettingsHeader_Label.Size = new System.Drawing.Size(694, 38);
		this.SingleplayerSettingsHeader_Label.TabIndex = 1006;
		this.SingleplayerSettingsHeader_Label.Text = "Singleplayer Settings";
		this.panel3.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.panel3.Controls.Add(this.CustomizeHeaderMessage_Label);
		this.panel3.Controls.Add(this.CustomizeHeader_Label);
		this.panel3.Location = new System.Drawing.Point(14, 561);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(708, 60);
		this.panel3.TabIndex = 1021;
		this.CustomizeHeaderMessage_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.CustomizeHeaderMessage_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.CustomizeHeaderMessage_Label.ForeColor = System.Drawing.Color.White;
		this.CustomizeHeaderMessage_Label.Location = new System.Drawing.Point(6, 35);
		this.CustomizeHeaderMessage_Label.Name = "CustomizeHeaderMessage_Label";
		this.CustomizeHeaderMessage_Label.Size = new System.Drawing.Size(690, 21);
		this.CustomizeHeaderMessage_Label.TabIndex = 1007;
		this.CustomizeHeaderMessage_Label.Text = "Customize item Item Shop, vBucks, and Support-a-Creator codes to your heart's content!";
		this.CustomizeHeader_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.CustomizeHeader_Label.Font = new System.Drawing.Font("Arial", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.CustomizeHeader_Label.ForeColor = System.Drawing.Color.White;
		this.CustomizeHeader_Label.Location = new System.Drawing.Point(2, 7);
		this.CustomizeHeader_Label.Name = "CustomizeHeader_Label";
		this.CustomizeHeader_Label.Size = new System.Drawing.Size(694, 38);
		this.CustomizeHeader_Label.TabIndex = 1006;
		this.CustomizeHeader_Label.Text = "Customize:";
		this.panel4.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.panel4.Controls.Add(this.AdvancedSettingsHeaderMessage_Label);
		this.panel4.Controls.Add(this.AdvancedSettingsHeader_Label);
		this.panel4.Location = new System.Drawing.Point(15, 1031);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(708, 60);
		this.panel4.TabIndex = 1022;
		this.AdvancedSettingsHeaderMessage_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.AdvancedSettingsHeaderMessage_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.AdvancedSettingsHeaderMessage_Label.ForeColor = System.Drawing.Color.White;
		this.AdvancedSettingsHeaderMessage_Label.Location = new System.Drawing.Point(6, 36);
		this.AdvancedSettingsHeaderMessage_Label.Name = "AdvancedSettingsHeaderMessage_Label";
		this.AdvancedSettingsHeaderMessage_Label.Size = new System.Drawing.Size(690, 21);
		this.AdvancedSettingsHeaderMessage_Label.TabIndex = 1007;
		this.AdvancedSettingsHeaderMessage_Label.Text = "More options for advanced users";
		this.AdvancedSettingsHeader_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.AdvancedSettingsHeader_Label.Font = new System.Drawing.Font("Arial", 18.339622f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.AdvancedSettingsHeader_Label.ForeColor = System.Drawing.Color.White;
		this.AdvancedSettingsHeader_Label.Location = new System.Drawing.Point(2, 6);
		this.AdvancedSettingsHeader_Label.Name = "AdvancedSettingsHeader_Label";
		this.AdvancedSettingsHeader_Label.Size = new System.Drawing.Size(694, 38);
		this.AdvancedSettingsHeader_Label.TabIndex = 1006;
		this.AdvancedSettingsHeader_Label.Text = "Advanced Settings:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoScroll = true;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(743, 914);
		base.Controls.Add(this.panel4);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.noBackend_Panel);
		base.Controls.Add(this.noConsole_Panel);
		base.Controls.Add(this.ConsoleDLLKeybind_Combobox);
		base.Controls.Add(this.tableLayoutPanel8);
		base.Controls.Add(this.compactor_Panel);
		base.Controls.Add(this.tableLayoutPanel6);
		base.Controls.Add(this.tableLayoutPanel5);
		base.Controls.Add(this.tableLayoutPanel4);
		base.Controls.Add(this.tableLayoutPanel3);
		base.Controls.Add(this.tableLayoutPanel2);
		base.Controls.Add(this.ManuallyConnect_Step1_TableLayoutPanel);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.applySettingsButton);
		base.Controls.Add(this.resetSettingsButton);
		base.Controls.Add(this.GameArgs_TextBox);
		base.Controls.Add(this.selectfeatured1);
		base.Controls.Add(this.selectfeatured2);
		base.Controls.Add(this.detachedOptions_Panel);
		base.Controls.Add(this.selectdaily1);
		base.Controls.Add(this.ItemShopWarningLabel);
		base.Controls.Add(this.selectdaily3);
		base.Controls.Add(this.SAC_InfoPic);
		base.Controls.Add(this.SAC_Textbox);
		base.Controls.Add(this.selectdaily5);
		base.Controls.Add(this.AddSAC_Picture);
		base.Controls.Add(this.selectdaily6);
		base.Controls.Add(this.vbucksText);
		base.Controls.Add(this.selectdaily4);
		base.Controls.Add(this.ConsoleDLL_TextBox);
		base.Controls.Add(this.selectdaily2);
		base.Controls.Add(this.ConsoleDLL_BrowseButton);
		base.Controls.Add(this.ServerArgs_TextBox);
		base.Controls.Add(this.BackendDLL_TextBox);
		base.Controls.Add(this.BackendDLL_BrowseButton);
		base.Controls.Add(this.featured1);
		base.Controls.Add(this.featured2);
		base.Controls.Add(this.daily1);
		base.Controls.Add(this.daily2);
		base.Controls.Add(this.daily3);
		base.Controls.Add(this.daily4);
		base.Controls.Add(this.daily5);
		base.Controls.Add(this.daily6);
		base.Controls.Add(this.ChangeVBucks_Picture);
		base.Controls.Add(this.singleplayerSettings_Panel);
		base.Controls.Add(this.ItemShop_Panel);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "SettingsForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Settings";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SettingsForm_FormClosing);
		base.Load += new System.EventHandler(this.SettingsForm_Load);
		((System.ComponentModel.ISupportInitialize)this.daily5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.daily4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.daily3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.daily6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.daily2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.daily1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.featured1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.featured2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ChangeVBucks_Picture).EndInit();
		this.detachedOptions_Panel.ResumeLayout(false);
		this.detachedOptions_Panel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.LocalBackendOptions_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SAC_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AddSAC_Picture).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ServerArgs_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GameArgs_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BackendDLL_InfoPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ConsoleDLL_InfoPic).EndInit();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.ManuallyConnect_Step1_TableLayoutPanel.ResumeLayout(false);
		this.ManuallyConnect_Step1_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		this.tableLayoutPanel3.ResumeLayout(false);
		this.tableLayoutPanel3.PerformLayout();
		this.tableLayoutPanel4.ResumeLayout(false);
		this.tableLayoutPanel4.PerformLayout();
		this.tableLayoutPanel5.ResumeLayout(false);
		this.tableLayoutPanel5.PerformLayout();
		this.tableLayoutPanel6.ResumeLayout(false);
		this.tableLayoutPanel6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Compactor_InfoPic).EndInit();
		this.compactor_Panel.ResumeLayout(false);
		this.compactor_TableLayoutPanel.ResumeLayout(false);
		this.tableLayoutPanel8.ResumeLayout(false);
		this.tableLayoutPanel8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ConsoleDLLKeybind_InfoPic).EndInit();
		this.noConsole_Panel.ResumeLayout(false);
		this.noConsole_TableLayoutPanel.ResumeLayout(false);
		this.noConsole_TableLayoutPanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.noConsoleInjection_InfoPic).EndInit();
		this.noBackend_Panel.ResumeLayout(false);
		this.tableLayoutPanel7.ResumeLayout(false);
		this.tableLayoutPanel7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.noBackendInjection_InfoPic).EndInit();
		this.singleplayerSettings_Panel.ResumeLayout(false);
		this.singleplayerSettings_Panel.PerformLayout();
		this.tableLayoutPanel9.ResumeLayout(false);
		this.tableLayoutPanel9.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
