using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ButterflyLauncher;

public class FAQForm : Form
{
	private IContainer components = null;

	private TableLayoutPanel tableLayoutPanel4;

	private Label singleplayer_Message_Divider;

	private Label singleplayer_Message_Label;

	private LinkLabel ProjectRebootV3_GitHub_Link;

	private Label HowToSingleplayer_Label;

	private Label singleplayer_Header_Label;

	private Panel HowToSingleplayer_Panel;

	private Panel FAQ_Header_Panel;

	private Label FAQ_Header_Label;

	private Label label1;

	private Label HowToConnectPlayButton_Part1_Label;

	private Label HowToConnectPlayButton_Header_Label;

	private Panel ConnectUsingPlayButton_Panel;

	private Label label7;

	private Label label6;

	private Label WhatIsBackend_Header_Label;

	private Panel ConnectToCustomBackend_Panel;

	private TableLayoutPanel tableLayoutPanel1;

	private Label label2;

	private Label AboutButterflyLawinServer_Label;

	private LinkLabel LawinServerV1_GitHub_Link;

	private Label youCanChangeThisKeybind_Label;

	private TableLayoutPanel tableLayoutPanel7;

	private Label label9;

	private Label label4;

	private Label label5;

	private TableLayoutPanel ManuallyConnect_Step1_TableLayoutPanel;

	private Label label8;

	private Label consoleKeybind_Label;

	private Label KeyOnYourKeyboard;

	private Label PublicIPWarning_Label;

	private Label label15;

	private Label label14;

	private Label label10;

	private Label youCanShowSeeCommandLine_Label;

	private Label label11;

	private TableLayoutPanel tableLayoutPanel3;

	private Label YourPublicIPLabel;

	private LinkLabel copyIPLabel;

	private LinkLabel UserPublicIPLabel;

	private TableLayoutPanel tableLayoutPanel2;

	private GroupBox PortReminderGroup;

	private TableLayoutPanel tableLayoutPanel5;

	private LinkLabel WindowsDefenderLink_Label;

	private Label PortForwardWindowsDefenderFirewall_Label;

	private TableLayoutPanel portForwardRouter_TableLayout;

	private LinkLabel PortForwardLink_Label;

	private Label PortForwardRouter_Label;

	private Label label12;

	private TableLayoutPanel tableLayoutPanel6;

	private Label label13;

	private Label label16;

	private Label label17;

	private TableLayoutPanel tableLayoutPanel8;

	private Label label18;

	private Label unrealConsoleKeybind_Label;

	private Label label20;

	private Label PublicIPTrustWarning_Label;

	private Label label22;

	private Label label23;

	private Label label24;

	private Label label25;

	private Label label26;

	private TableLayoutPanel tableLayoutPanel9;

	private Label yourPublicIP_Label;

	private LinkLabel copyIP_Label;

	private LinkLabel UserPublicIP_Label;

	private GroupBox groupBox1;

	private TableLayoutPanel tableLayoutPanel11;

	private LinkLabel linkLabel3;

	private Label label28;

	private TableLayoutPanel tableLayoutPanel12;

	private LinkLabel linkLabel4;

	private Label label29;

	private Label PortReminderText;

	private Label HowToJoinLabel;

	private Panel ConnectToAnyServer_Panel;

	private Panel panel1;

	[DllImport("DwmApi")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

	public FAQForm()
	{
		InitializeComponent();
	}

	private void FAQForm_Load(object sender, EventArgs e)
	{
		PublicIPTrustWarning_Label.Visible = false;
		SettingsForm settingsForm = new SettingsForm();
		settingsForm.LoadConsoleKeybind();
		unrealConsoleKeybind_Label.Text = SettingsForm.consoleKeybind;
	}

	private void ProjectRebootV3_GitHub_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		singleplayer_Message_Label.Focus();
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://github.com/Milxnor/Project-Reboot-3.0",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private void LawinServerV1_GitHub_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		AboutButterflyLawinServer_Label.Focus();
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://github.com/Lawin0129/LawinServer",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private async void UserPublicIPLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		yourPublicIP_Label.Focus();
		if (UserPublicIP_Label.Text == "click to see your IP")
		{
			UserPublicIP_Label.Text = "retrieving IP...";
			copyIP_Label.Visible = false;
			PublicIPTrustWarning_Label.Visible = false;
			string userPublicIP = ManageProcesses.GetPublicIPAddress();
			if (userPublicIP.Contains("failed to get IP"))
			{
				UserPublicIP_Label.Text = "failed to get IP";
				return;
			}
			UserPublicIP_Label.Text = userPublicIP;
			copyIP_Label.Text = "(click to copy)";
			copyIP_Label.Visible = true;
			PublicIPTrustWarning_Label.Visible = true;
		}
		else if (!(UserPublicIP_Label.Text == "retrieving IP..."))
		{
			UserPublicIP_Label.Text = "click to see your IP";
			copyIP_Label.Visible = false;
			PublicIPTrustWarning_Label.Visible = false;
		}
	}

	private void copyIPLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		yourPublicIP_Label.Focus();
		Clipboard.SetText(UserPublicIP_Label.Text);
		copyIP_Label.Text = "Copied!";
	}

	private void WindowsDefenderLink_Label_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		yourPublicIP_Label.Focus();
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://pureinfotech.com/open-port-firewall-windows-10/",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	private void PortForwardLink_Label_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		PortForwardRouter_Label.Focus();
		Process.Start(new ProcessStartInfo
		{
			FileName = "cmd",
			Arguments = "/c start https://portforward.com/",
			CreateNoWindow = true,
			UseShellExecute = false
		});
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		if (DwmSetWindowAttribute(Handle, 19, new int[1] { 1 }, 4) != 0)
		{
			DwmSetWindowAttribute(Handle, 20, new int[1] { 1 }, 4);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButterflyLauncher.FAQForm));
		this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
		this.singleplayer_Message_Divider = new System.Windows.Forms.Label();
		this.singleplayer_Message_Label = new System.Windows.Forms.Label();
		this.ProjectRebootV3_GitHub_Link = new System.Windows.Forms.LinkLabel();
		this.HowToSingleplayer_Label = new System.Windows.Forms.Label();
		this.singleplayer_Header_Label = new System.Windows.Forms.Label();
		this.HowToSingleplayer_Panel = new System.Windows.Forms.Panel();
		this.FAQ_Header_Panel = new System.Windows.Forms.Panel();
		this.label1 = new System.Windows.Forms.Label();
		this.FAQ_Header_Label = new System.Windows.Forms.Label();
		this.HowToConnectPlayButton_Part1_Label = new System.Windows.Forms.Label();
		this.HowToConnectPlayButton_Header_Label = new System.Windows.Forms.Label();
		this.ConnectUsingPlayButton_Panel = new System.Windows.Forms.Panel();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.WhatIsBackend_Header_Label = new System.Windows.Forms.Label();
		this.ConnectToCustomBackend_Panel = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.label2 = new System.Windows.Forms.Label();
		this.AboutButterflyLawinServer_Label = new System.Windows.Forms.Label();
		this.LawinServerV1_GitHub_Link = new System.Windows.Forms.LinkLabel();
		this.youCanChangeThisKeybind_Label = new System.Windows.Forms.Label();
		this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
		this.label9 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.ManuallyConnect_Step1_TableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.label8 = new System.Windows.Forms.Label();
		this.consoleKeybind_Label = new System.Windows.Forms.Label();
		this.KeyOnYourKeyboard = new System.Windows.Forms.Label();
		this.PublicIPWarning_Label = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.youCanShowSeeCommandLine_Label = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.YourPublicIPLabel = new System.Windows.Forms.Label();
		this.copyIPLabel = new System.Windows.Forms.LinkLabel();
		this.UserPublicIPLabel = new System.Windows.Forms.LinkLabel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.PortReminderGroup = new System.Windows.Forms.GroupBox();
		this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
		this.WindowsDefenderLink_Label = new System.Windows.Forms.LinkLabel();
		this.PortForwardWindowsDefenderFirewall_Label = new System.Windows.Forms.Label();
		this.portForwardRouter_TableLayout = new System.Windows.Forms.TableLayoutPanel();
		this.PortForwardLink_Label = new System.Windows.Forms.LinkLabel();
		this.PortForwardRouter_Label = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
		this.label13 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
		this.label18 = new System.Windows.Forms.Label();
		this.unrealConsoleKeybind_Label = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.PublicIPTrustWarning_Label = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.label25 = new System.Windows.Forms.Label();
		this.label26 = new System.Windows.Forms.Label();
		this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
		this.copyIP_Label = new System.Windows.Forms.LinkLabel();
		this.UserPublicIP_Label = new System.Windows.Forms.LinkLabel();
		this.yourPublicIP_Label = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
		this.linkLabel4 = new System.Windows.Forms.LinkLabel();
		this.label29 = new System.Windows.Forms.Label();
		this.PortReminderText = new System.Windows.Forms.Label();
		this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
		this.linkLabel3 = new System.Windows.Forms.LinkLabel();
		this.label28 = new System.Windows.Forms.Label();
		this.HowToJoinLabel = new System.Windows.Forms.Label();
		this.ConnectToAnyServer_Panel = new System.Windows.Forms.Panel();
		this.panel1 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel4.SuspendLayout();
		this.HowToSingleplayer_Panel.SuspendLayout();
		this.FAQ_Header_Panel.SuspendLayout();
		this.ConnectUsingPlayButton_Panel.SuspendLayout();
		this.ConnectToCustomBackend_Panel.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.tableLayoutPanel7.SuspendLayout();
		this.ManuallyConnect_Step1_TableLayoutPanel.SuspendLayout();
		this.tableLayoutPanel3.SuspendLayout();
		this.PortReminderGroup.SuspendLayout();
		this.tableLayoutPanel5.SuspendLayout();
		this.portForwardRouter_TableLayout.SuspendLayout();
		this.tableLayoutPanel6.SuspendLayout();
		this.tableLayoutPanel8.SuspendLayout();
		this.tableLayoutPanel9.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.tableLayoutPanel12.SuspendLayout();
		this.tableLayoutPanel11.SuspendLayout();
		this.ConnectToAnyServer_Panel.SuspendLayout();
		base.SuspendLayout();
		this.tableLayoutPanel4.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel4.ColumnCount = 3;
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel4.Controls.Add(this.singleplayer_Message_Divider, 0, 0);
		this.tableLayoutPanel4.Controls.Add(this.singleplayer_Message_Label, 0, 0);
		this.tableLayoutPanel4.Controls.Add(this.ProjectRebootV3_GitHub_Link, 2, 0);
		this.tableLayoutPanel4.Location = new System.Drawing.Point(10, 72);
		this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel4.Name = "tableLayoutPanel4";
		this.tableLayoutPanel4.RowCount = 1;
		this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel4.Size = new System.Drawing.Size(938, 23);
		this.tableLayoutPanel4.TabIndex = 1000;
		this.singleplayer_Message_Divider.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.singleplayer_Message_Divider.AutoSize = true;
		this.singleplayer_Message_Divider.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.singleplayer_Message_Divider.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.singleplayer_Message_Divider.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.singleplayer_Message_Divider.Location = new System.Drawing.Point(714, 3);
		this.singleplayer_Message_Divider.Margin = new System.Windows.Forms.Padding(0);
		this.singleplayer_Message_Divider.Name = "singleplayer_Message_Divider";
		this.singleplayer_Message_Divider.Size = new System.Drawing.Size(13, 17);
		this.singleplayer_Message_Divider.TabIndex = 999;
		this.singleplayer_Message_Divider.Text = "-";
		this.singleplayer_Message_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.singleplayer_Message_Label.AutoSize = true;
		this.singleplayer_Message_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.singleplayer_Message_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.singleplayer_Message_Label.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.singleplayer_Message_Label.Location = new System.Drawing.Point(0, 3);
		this.singleplayer_Message_Label.Margin = new System.Windows.Forms.Padding(0);
		this.singleplayer_Message_Label.Name = "singleplayer_Message_Label";
		this.singleplayer_Message_Label.Size = new System.Drawing.Size(714, 17);
		this.singleplayer_Message_Label.TabIndex = 999;
		this.singleplayer_Message_Label.Text = "Singleplayer made possible using Project Reboot by Milxnor. Does not work for all Fortnite versions (S3-S15)\r\n";
		this.ProjectRebootV3_GitHub_Link.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.ProjectRebootV3_GitHub_Link.AutoSize = true;
		this.ProjectRebootV3_GitHub_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ProjectRebootV3_GitHub_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.ProjectRebootV3_GitHub_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.ProjectRebootV3_GitHub_Link.Location = new System.Drawing.Point(727, 3);
		this.ProjectRebootV3_GitHub_Link.Margin = new System.Windows.Forms.Padding(0);
		this.ProjectRebootV3_GitHub_Link.Name = "ProjectRebootV3_GitHub_Link";
		this.ProjectRebootV3_GitHub_Link.Size = new System.Drawing.Size(177, 17);
		this.ProjectRebootV3_GitHub_Link.TabIndex = 1;
		this.ProjectRebootV3_GitHub_Link.TabStop = true;
		this.ProjectRebootV3_GitHub_Link.Text = "Project Reboot V3 GitHub";
		this.ProjectRebootV3_GitHub_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ProjectRebootV3_GitHub_Link_LinkClicked);
		this.HowToSingleplayer_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.HowToSingleplayer_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.HowToSingleplayer_Label.ForeColor = System.Drawing.Color.White;
		this.HowToSingleplayer_Label.Location = new System.Drawing.Point(10, 37);
		this.HowToSingleplayer_Label.Name = "HowToSingleplayer_Label";
		this.HowToSingleplayer_Label.Size = new System.Drawing.Size(938, 36);
		this.HowToSingleplayer_Label.TabIndex = 1001;
		this.HowToSingleplayer_Label.Text = resources.GetString("HowToSingleplayer_Label.Text");
		this.singleplayer_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.singleplayer_Header_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.singleplayer_Header_Label.ForeColor = System.Drawing.Color.White;
		this.singleplayer_Header_Label.Location = new System.Drawing.Point(10, 10);
		this.singleplayer_Header_Label.Name = "singleplayer_Header_Label";
		this.singleplayer_Header_Label.Size = new System.Drawing.Size(909, 28);
		this.singleplayer_Header_Label.TabIndex = 1002;
		this.singleplayer_Header_Label.Text = "How To Play Singleplayer:";
		this.HowToSingleplayer_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.HowToSingleplayer_Panel.Controls.Add(this.singleplayer_Header_Label);
		this.HowToSingleplayer_Panel.Controls.Add(this.tableLayoutPanel4);
		this.HowToSingleplayer_Panel.Controls.Add(this.HowToSingleplayer_Label);
		this.HowToSingleplayer_Panel.Location = new System.Drawing.Point(14, 122);
		this.HowToSingleplayer_Panel.Name = "HowToSingleplayer_Panel";
		this.HowToSingleplayer_Panel.Size = new System.Drawing.Size(961, 106);
		this.HowToSingleplayer_Panel.TabIndex = 1003;
		this.FAQ_Header_Panel.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.FAQ_Header_Panel.Controls.Add(this.label1);
		this.FAQ_Header_Panel.Controls.Add(this.FAQ_Header_Label);
		this.FAQ_Header_Panel.Location = new System.Drawing.Point(14, 18);
		this.FAQ_Header_Panel.Name = "FAQ_Header_Panel";
		this.FAQ_Header_Panel.Size = new System.Drawing.Size(961, 87);
		this.FAQ_Header_Panel.TabIndex = 1004;
		this.label1.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.label1.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label1.ForeColor = System.Drawing.Color.White;
		this.label1.Location = new System.Drawing.Point(12, 57);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(906, 21);
		this.label1.TabIndex = 1005;
		this.label1.Text = "Find answers to common beginner questions about how to take advantage of all the Butterfly Launcher's functionality";
		this.FAQ_Header_Label.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
		this.FAQ_Header_Label.Font = new System.Drawing.Font("Arial", 23.773584f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.FAQ_Header_Label.ForeColor = System.Drawing.Color.White;
		this.FAQ_Header_Label.Location = new System.Drawing.Point(7, 13);
		this.FAQ_Header_Label.Name = "FAQ_Header_Label";
		this.FAQ_Header_Label.Size = new System.Drawing.Size(909, 38);
		this.FAQ_Header_Label.TabIndex = 1005;
		this.FAQ_Header_Label.Text = "Frequently Asked Questions";
		this.HowToConnectPlayButton_Part1_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.HowToConnectPlayButton_Part1_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.HowToConnectPlayButton_Part1_Label.ForeColor = System.Drawing.Color.White;
		this.HowToConnectPlayButton_Part1_Label.Location = new System.Drawing.Point(10, 42);
		this.HowToConnectPlayButton_Part1_Label.Name = "HowToConnectPlayButton_Part1_Label";
		this.HowToConnectPlayButton_Part1_Label.Size = new System.Drawing.Size(938, 204);
		this.HowToConnectPlayButton_Part1_Label.TabIndex = 1007;
		this.HowToConnectPlayButton_Part1_Label.Text = resources.GetString("HowToConnectPlayButton_Part1_Label.Text");
		this.HowToConnectPlayButton_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.HowToConnectPlayButton_Header_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.HowToConnectPlayButton_Header_Label.ForeColor = System.Drawing.Color.White;
		this.HowToConnectPlayButton_Header_Label.Location = new System.Drawing.Point(8, 12);
		this.HowToConnectPlayButton_Header_Label.Name = "HowToConnectPlayButton_Header_Label";
		this.HowToConnectPlayButton_Header_Label.Size = new System.Drawing.Size(534, 26);
		this.HowToConnectPlayButton_Header_Label.TabIndex = 1008;
		this.HowToConnectPlayButton_Header_Label.Text = "Can I join a server using the Play! button in-game?";
		this.ConnectUsingPlayButton_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConnectUsingPlayButton_Panel.Controls.Add(this.HowToConnectPlayButton_Header_Label);
		this.ConnectUsingPlayButton_Panel.Controls.Add(this.HowToConnectPlayButton_Part1_Label);
		this.ConnectUsingPlayButton_Panel.Location = new System.Drawing.Point(14, 247);
		this.ConnectUsingPlayButton_Panel.Name = "ConnectUsingPlayButton_Panel";
		this.ConnectUsingPlayButton_Panel.Size = new System.Drawing.Size(961, 255);
		this.ConnectUsingPlayButton_Panel.TabIndex = 1009;
		this.label7.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label7.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(10, 125);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(938, 60);
		this.label7.TabIndex = 1018;
		this.label7.Text = resources.GetString("label7.Text");
		this.label6.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label6.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label6.ForeColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(10, 52);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(938, 38);
		this.label6.TabIndex = 1019;
		this.label6.Text = resources.GetString("label6.Text");
		this.WhatIsBackend_Header_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.WhatIsBackend_Header_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.WhatIsBackend_Header_Label.ForeColor = System.Drawing.Color.White;
		this.WhatIsBackend_Header_Label.Location = new System.Drawing.Point(10, 15);
		this.WhatIsBackend_Header_Label.Name = "WhatIsBackend_Header_Label";
		this.WhatIsBackend_Header_Label.Size = new System.Drawing.Size(532, 25);
		this.WhatIsBackend_Header_Label.TabIndex = 1020;
		this.WhatIsBackend_Header_Label.Text = "How To Connect To A Custom Backend?";
		this.ConnectToCustomBackend_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConnectToCustomBackend_Panel.Controls.Add(this.label6);
		this.ConnectToCustomBackend_Panel.Controls.Add(this.tableLayoutPanel1);
		this.ConnectToCustomBackend_Panel.Controls.Add(this.WhatIsBackend_Header_Label);
		this.ConnectToCustomBackend_Panel.Controls.Add(this.label7);
		this.ConnectToCustomBackend_Panel.Location = new System.Drawing.Point(14, 524);
		this.ConnectToCustomBackend_Panel.Name = "ConnectToCustomBackend_Panel";
		this.ConnectToCustomBackend_Panel.Size = new System.Drawing.Size(961, 194);
		this.ConnectToCustomBackend_Panel.TabIndex = 1021;
		this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel1.ColumnCount = 3;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.AboutButterflyLawinServer_Label, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.LawinServerV1_GitHub_Link, 2, 0);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(8, 90);
		this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(940, 23);
		this.tableLayoutPanel1.TabIndex = 1022;
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label2.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label2.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.label2.Location = new System.Drawing.Point(628, 3);
		this.label2.Margin = new System.Windows.Forms.Padding(0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(13, 17);
		this.label2.TabIndex = 999;
		this.label2.Text = "-";
		this.AboutButterflyLawinServer_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.AboutButterflyLawinServer_Label.AutoSize = true;
		this.AboutButterflyLawinServer_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.AboutButterflyLawinServer_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.AboutButterflyLawinServer_Label.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.AboutButterflyLawinServer_Label.Location = new System.Drawing.Point(0, 3);
		this.AboutButterflyLawinServer_Label.Margin = new System.Windows.Forms.Padding(0);
		this.AboutButterflyLawinServer_Label.Name = "AboutButterflyLawinServer_Label";
		this.AboutButterflyLawinServer_Label.Size = new System.Drawing.Size(628, 17);
		this.AboutButterflyLawinServer_Label.TabIndex = 999;
		this.AboutButterflyLawinServer_Label.Text = "The Butterfly Launcher uses a modified version of LawinServer V1 by default, provided by Lawin";
		this.LawinServerV1_GitHub_Link.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.LawinServerV1_GitHub_Link.AutoSize = true;
		this.LawinServerV1_GitHub_Link.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.LawinServerV1_GitHub_Link.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.LawinServerV1_GitHub_Link.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.LawinServerV1_GitHub_Link.Location = new System.Drawing.Point(641, 3);
		this.LawinServerV1_GitHub_Link.Margin = new System.Windows.Forms.Padding(0);
		this.LawinServerV1_GitHub_Link.Name = "LawinServerV1_GitHub_Link";
		this.LawinServerV1_GitHub_Link.Size = new System.Drawing.Size(156, 17);
		this.LawinServerV1_GitHub_Link.TabIndex = 1;
		this.LawinServerV1_GitHub_Link.TabStop = true;
		this.LawinServerV1_GitHub_Link.Text = "LawinServerV1 GitHub";
		this.LawinServerV1_GitHub_Link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LawinServerV1_GitHub_Link_LinkClicked);
		this.youCanChangeThisKeybind_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.youCanChangeThisKeybind_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.youCanChangeThisKeybind_Label.ForeColor = System.Drawing.Color.White;
		this.youCanChangeThisKeybind_Label.Location = new System.Drawing.Point(210, 428);
		this.youCanChangeThisKeybind_Label.Name = "youCanChangeThisKeybind_Label";
		this.youCanChangeThisKeybind_Label.Size = new System.Drawing.Size(533, 42);
		this.youCanChangeThisKeybind_Label.TabIndex = 1023;
		this.youCanChangeThisKeybind_Label.Text = "(you can change this keybind in Settings)";
		this.tableLayoutPanel7.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel7.ColumnCount = 3;
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel7.Controls.Add(this.label9, 0, 0);
		this.tableLayoutPanel7.Controls.Add(this.label4, 1, 0);
		this.tableLayoutPanel7.Controls.Add(this.label5, 2, 0);
		this.tableLayoutPanel7.Location = new System.Drawing.Point(210, 508);
		this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel7.Name = "tableLayoutPanel7";
		this.tableLayoutPanel7.RowCount = 1;
		this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel7.Size = new System.Drawing.Size(533, 24);
		this.tableLayoutPanel7.TabIndex = 1035;
		this.label9.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label9.AutoSize = true;
		this.label9.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label9.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label9.ForeColor = System.Drawing.Color.White;
		this.label9.Location = new System.Drawing.Point(0, 1);
		this.label9.Margin = new System.Windows.Forms.Padding(0);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(73, 21);
		this.label9.TabIndex = 999;
		this.label9.Text = "2. Type\r\n";
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label4.AutoSize = true;
		this.label4.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label4.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label4.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.label4.Location = new System.Drawing.Point(73, 1);
		this.label4.Margin = new System.Windows.Forms.Padding(0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(172, 21);
		this.label4.TabIndex = 999;
		this.label4.Text = "open <IP Address>";
		this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label5.AutoSize = true;
		this.label5.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label5.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label5.ForeColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(245, 1);
		this.label5.Margin = new System.Windows.Forms.Padding(0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(205, 21);
		this.label5.TabIndex = 999;
		this.label5.Text = "into the command line";
		this.ManuallyConnect_Step1_TableLayoutPanel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnCount = 3;
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.Controls.Add(this.label8, 0, 0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Controls.Add(this.consoleKeybind_Label, 1, 0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Controls.Add(this.KeyOnYourKeyboard, 2, 0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Location = new System.Drawing.Point(210, 403);
		this.ManuallyConnect_Step1_TableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
		this.ManuallyConnect_Step1_TableLayoutPanel.Name = "ManuallyConnect_Step1_TableLayoutPanel";
		this.ManuallyConnect_Step1_TableLayoutPanel.RowCount = 1;
		this.ManuallyConnect_Step1_TableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.ManuallyConnect_Step1_TableLayoutPanel.Size = new System.Drawing.Size(533, 31);
		this.ManuallyConnect_Step1_TableLayoutPanel.TabIndex = 1024;
		this.label8.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label8.AutoSize = true;
		this.label8.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label8.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label8.ForeColor = System.Drawing.Color.White;
		this.label8.Location = new System.Drawing.Point(0, 5);
		this.label8.Margin = new System.Windows.Forms.Padding(0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(291, 21);
		this.label8.TabIndex = 999;
		this.label8.Text = "1. Launch Fortnite and press the";
		this.consoleKeybind_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.consoleKeybind_Label.AutoSize = true;
		this.consoleKeybind_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.consoleKeybind_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.consoleKeybind_Label.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.consoleKeybind_Label.Location = new System.Drawing.Point(291, 3);
		this.consoleKeybind_Label.Margin = new System.Windows.Forms.Padding(0);
		this.consoleKeybind_Label.Name = "consoleKeybind_Label";
		this.consoleKeybind_Label.Size = new System.Drawing.Size(58, 24);
		this.consoleKeybind_Label.TabIndex = 999;
		this.consoleKeybind_Label.Text = "Tilde";
		this.KeyOnYourKeyboard.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.KeyOnYourKeyboard.AutoSize = true;
		this.KeyOnYourKeyboard.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.KeyOnYourKeyboard.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.KeyOnYourKeyboard.ForeColor = System.Drawing.Color.White;
		this.KeyOnYourKeyboard.Location = new System.Drawing.Point(349, 5);
		this.KeyOnYourKeyboard.Margin = new System.Windows.Forms.Padding(0);
		this.KeyOnYourKeyboard.Name = "KeyOnYourKeyboard";
		this.KeyOnYourKeyboard.Size = new System.Drawing.Size(42, 21);
		this.KeyOnYourKeyboard.TabIndex = 999;
		this.KeyOnYourKeyboard.Text = "key";
		this.PublicIPWarning_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.PublicIPWarning_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.PublicIPWarning_Label.ForeColor = System.Drawing.Color.White;
		this.PublicIPWarning_Label.Location = new System.Drawing.Point(209, 702);
		this.PublicIPWarning_Label.Name = "PublicIPWarning_Label";
		this.PublicIPWarning_Label.Size = new System.Drawing.Size(534, 19);
		this.PublicIPWarning_Label.TabIndex = 1025;
		this.PublicIPWarning_Label.Text = "Note: Only share your public IP with people you trust";
		this.label15.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label15.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label15.ForeColor = System.Drawing.Color.White;
		this.label15.Location = new System.Drawing.Point(208, 760);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(535, 19);
		this.label15.TabIndex = 1026;
		this.label15.Text = "Enjoy playing old Fortnite!";
		this.label14.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label14.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label14.ForeColor = System.Drawing.Color.White;
		this.label14.Location = new System.Drawing.Point(209, 739);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(534, 21);
		this.label14.TabIndex = 1027;
		this.label14.Text = "3. Press enter to join the server!";
		this.label10.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label10.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label10.ForeColor = System.Drawing.Color.White;
		this.label10.Location = new System.Drawing.Point(210, 567);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(522, 90);
		this.label10.TabIndex = 1028;
		this.label10.Text = resources.GetString("label10.Text");
		this.youCanShowSeeCommandLine_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.youCanShowSeeCommandLine_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.youCanShowSeeCommandLine_Label.ForeColor = System.Drawing.Color.White;
		this.youCanShowSeeCommandLine_Label.Location = new System.Drawing.Point(210, 468);
		this.youCanShowSeeCommandLine_Label.Name = "youCanShowSeeCommandLine_Label";
		this.youCanShowSeeCommandLine_Label.Size = new System.Drawing.Size(533, 38);
		this.youCanShowSeeCommandLine_Label.TabIndex = 1029;
		this.youCanShowSeeCommandLine_Label.Text = "You should now see a tiny command line appear at the bottom of Fortnite";
		this.label11.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label11.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label11.ForeColor = System.Drawing.Color.White;
		this.label11.Location = new System.Drawing.Point(209, 530);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(523, 19);
		this.label11.TabIndex = 1030;
		this.label11.Text = "(replace <IP ADDRESS> with the server host IP address/hostname)";
		this.tableLayoutPanel3.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel3.ColumnCount = 3;
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel3.Controls.Add(this.YourPublicIPLabel, 0, 0);
		this.tableLayoutPanel3.Controls.Add(this.copyIPLabel, 2, 0);
		this.tableLayoutPanel3.Controls.Add(this.UserPublicIPLabel, 1, 0);
		this.tableLayoutPanel3.Location = new System.Drawing.Point(210, 677);
		this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel3.Name = "tableLayoutPanel3";
		this.tableLayoutPanel3.RowCount = 1;
		this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel3.Size = new System.Drawing.Size(533, 25);
		this.tableLayoutPanel3.TabIndex = 1031;
		this.YourPublicIPLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.YourPublicIPLabel.AutoSize = true;
		this.YourPublicIPLabel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.YourPublicIPLabel.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.YourPublicIPLabel.ForeColor = System.Drawing.Color.White;
		this.YourPublicIPLabel.Location = new System.Drawing.Point(0, 3);
		this.YourPublicIPLabel.Margin = new System.Windows.Forms.Padding(0);
		this.YourPublicIPLabel.Name = "YourPublicIPLabel";
		this.YourPublicIPLabel.Size = new System.Drawing.Size(121, 19);
		this.YourPublicIPLabel.TabIndex = 999;
		this.YourPublicIPLabel.Text = "Your Public IP:";
		this.copyIPLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.copyIPLabel.AutoSize = true;
		this.copyIPLabel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.copyIPLabel.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.copyIPLabel.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.copyIPLabel.Location = new System.Drawing.Point(258, 4);
		this.copyIPLabel.Margin = new System.Windows.Forms.Padding(0);
		this.copyIPLabel.Name = "copyIPLabel";
		this.copyIPLabel.Size = new System.Drawing.Size(98, 17);
		this.copyIPLabel.TabIndex = 999;
		this.copyIPLabel.TabStop = true;
		this.copyIPLabel.Text = "(click to copy)";
		this.copyIPLabel.Visible = false;
		this.UserPublicIPLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.UserPublicIPLabel.AutoSize = true;
		this.UserPublicIPLabel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.UserPublicIPLabel.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.UserPublicIPLabel.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.UserPublicIPLabel.Location = new System.Drawing.Point(121, 3);
		this.UserPublicIPLabel.Margin = new System.Windows.Forms.Padding(0);
		this.UserPublicIPLabel.Name = "UserPublicIPLabel";
		this.UserPublicIPLabel.Size = new System.Drawing.Size(137, 18);
		this.UserPublicIPLabel.TabIndex = 999;
		this.UserPublicIPLabel.TabStop = true;
		this.UserPublicIPLabel.Text = "click to see your IP";
		this.tableLayoutPanel2.AutoSize = true;
		this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel2.ColumnCount = 2;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Location = new System.Drawing.Point(308, 672);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 1;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel2.Size = new System.Drawing.Size(0, 0);
		this.tableLayoutPanel2.TabIndex = 1022;
		this.PortReminderGroup.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.PortReminderGroup.Controls.Add(this.tableLayoutPanel5);
		this.PortReminderGroup.Location = new System.Drawing.Point(0, 0);
		this.PortReminderGroup.Name = "PortReminderGroup";
		this.PortReminderGroup.Size = new System.Drawing.Size(200, 100);
		this.PortReminderGroup.TabIndex = 0;
		this.PortReminderGroup.TabStop = false;
		this.tableLayoutPanel5.ColumnCount = 2;
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel5.Controls.Add(this.WindowsDefenderLink_Label, 1, 0);
		this.tableLayoutPanel5.Controls.Add(this.PortForwardWindowsDefenderFirewall_Label, 0, 0);
		this.tableLayoutPanel5.Location = new System.Drawing.Point(9, 190);
		this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel5.Name = "tableLayoutPanel5";
		this.tableLayoutPanel5.RowCount = 1;
		this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel5.Size = new System.Drawing.Size(513, 27);
		this.tableLayoutPanel5.TabIndex = 999;
		this.WindowsDefenderLink_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.WindowsDefenderLink_Label.AutoSize = true;
		this.WindowsDefenderLink_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.WindowsDefenderLink_Label.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.WindowsDefenderLink_Label.Location = new System.Drawing.Point(382, 4);
		this.WindowsDefenderLink_Label.Margin = new System.Windows.Forms.Padding(0);
		this.WindowsDefenderLink_Label.Name = "WindowsDefenderLink_Label";
		this.WindowsDefenderLink_Label.Size = new System.Drawing.Size(77, 19);
		this.WindowsDefenderLink_Label.TabIndex = 999;
		this.WindowsDefenderLink_Label.TabStop = true;
		this.WindowsDefenderLink_Label.Text = "click here";
		this.PortForwardWindowsDefenderFirewall_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.PortForwardWindowsDefenderFirewall_Label.AutoSize = true;
		this.PortForwardWindowsDefenderFirewall_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.PortForwardWindowsDefenderFirewall_Label.ForeColor = System.Drawing.Color.White;
		this.PortForwardWindowsDefenderFirewall_Label.Location = new System.Drawing.Point(0, 4);
		this.PortForwardWindowsDefenderFirewall_Label.Margin = new System.Windows.Forms.Padding(0);
		this.PortForwardWindowsDefenderFirewall_Label.Name = "PortForwardWindowsDefenderFirewall_Label";
		this.PortForwardWindowsDefenderFirewall_Label.Size = new System.Drawing.Size(382, 19);
		this.PortForwardWindowsDefenderFirewall_Label.TabIndex = 999;
		this.PortForwardWindowsDefenderFirewall_Label.Text = "Learn how to port forward Windows Defender Firewall:\r\n";
		this.portForwardRouter_TableLayout.ColumnCount = 2;
		this.portForwardRouter_TableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.portForwardRouter_TableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.portForwardRouter_TableLayout.Controls.Add(this.PortForwardLink_Label, 1, 0);
		this.portForwardRouter_TableLayout.Location = new System.Drawing.Point(0, 0);
		this.portForwardRouter_TableLayout.Margin = new System.Windows.Forms.Padding(0);
		this.portForwardRouter_TableLayout.Name = "portForwardRouter_TableLayout";
		this.portForwardRouter_TableLayout.RowCount = 1;
		this.portForwardRouter_TableLayout.Size = new System.Drawing.Size(200, 100);
		this.portForwardRouter_TableLayout.TabIndex = 0;
		this.PortForwardLink_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.PortForwardLink_Label.AutoSize = true;
		this.PortForwardLink_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.PortForwardLink_Label.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.PortForwardLink_Label.Location = new System.Drawing.Point(0, 40);
		this.PortForwardLink_Label.Margin = new System.Windows.Forms.Padding(0);
		this.PortForwardLink_Label.Name = "PortForwardLink_Label";
		this.PortForwardLink_Label.Size = new System.Drawing.Size(77, 19);
		this.PortForwardLink_Label.TabIndex = 999;
		this.PortForwardLink_Label.TabStop = true;
		this.PortForwardLink_Label.Text = "click here";
		this.PortForwardRouter_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.PortForwardRouter_Label.AutoSize = true;
		this.PortForwardRouter_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.PortForwardRouter_Label.ForeColor = System.Drawing.Color.White;
		this.PortForwardRouter_Label.Location = new System.Drawing.Point(0, 31);
		this.PortForwardRouter_Label.Margin = new System.Windows.Forms.Padding(0);
		this.PortForwardRouter_Label.Name = "PortForwardRouter_Label";
		this.PortForwardRouter_Label.Size = new System.Drawing.Size(267, 38);
		this.PortForwardRouter_Label.TabIndex = 999;
		this.PortForwardRouter_Label.Text = "Learn how to port forward your router:\r\n\r\n";
		this.label12.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label12.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label12.ForeColor = System.Drawing.Color.White;
		this.label12.Location = new System.Drawing.Point(9, 82);
		this.label12.Margin = new System.Windows.Forms.Padding(0);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(533, 23);
		this.label12.TabIndex = 1023;
		this.label12.Text = "(you can change this keybind in Settings)";
		this.tableLayoutPanel6.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel6.ColumnCount = 3;
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel6.Controls.Add(this.label13, 0, 0);
		this.tableLayoutPanel6.Controls.Add(this.label16, 1, 0);
		this.tableLayoutPanel6.Controls.Add(this.label17, 2, 0);
		this.tableLayoutPanel6.Location = new System.Drawing.Point(10, 176);
		this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel6.Name = "tableLayoutPanel6";
		this.tableLayoutPanel6.RowCount = 1;
		this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel6.Size = new System.Drawing.Size(533, 24);
		this.tableLayoutPanel6.TabIndex = 1035;
		this.label13.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label13.AutoSize = true;
		this.label13.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label13.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label13.ForeColor = System.Drawing.Color.White;
		this.label13.Location = new System.Drawing.Point(0, 1);
		this.label13.Margin = new System.Windows.Forms.Padding(0);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(73, 21);
		this.label13.TabIndex = 999;
		this.label13.Text = "2. Type\r\n";
		this.label16.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label16.AutoSize = true;
		this.label16.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label16.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label16.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.label16.Location = new System.Drawing.Point(73, 1);
		this.label16.Margin = new System.Windows.Forms.Padding(0);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(172, 21);
		this.label16.TabIndex = 999;
		this.label16.Text = "open <IP Address>";
		this.label17.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label17.AutoSize = true;
		this.label17.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label17.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label17.ForeColor = System.Drawing.Color.White;
		this.label17.Location = new System.Drawing.Point(245, 1);
		this.label17.Margin = new System.Windows.Forms.Padding(0);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(205, 21);
		this.label17.TabIndex = 999;
		this.label17.Text = "into the command line";
		this.tableLayoutPanel8.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel8.ColumnCount = 3;
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel8.Controls.Add(this.label18, 0, 0);
		this.tableLayoutPanel8.Controls.Add(this.unrealConsoleKeybind_Label, 1, 0);
		this.tableLayoutPanel8.Controls.Add(this.label20, 2, 0);
		this.tableLayoutPanel8.Location = new System.Drawing.Point(10, 51);
		this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel8.Name = "tableLayoutPanel8";
		this.tableLayoutPanel8.RowCount = 1;
		this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel8.Size = new System.Drawing.Size(533, 31);
		this.tableLayoutPanel8.TabIndex = 1024;
		this.label18.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label18.AutoSize = true;
		this.label18.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label18.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label18.ForeColor = System.Drawing.Color.White;
		this.label18.Location = new System.Drawing.Point(0, 5);
		this.label18.Margin = new System.Windows.Forms.Padding(0);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(291, 21);
		this.label18.TabIndex = 999;
		this.label18.Text = "1. Launch Fortnite and press the";
		this.unrealConsoleKeybind_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.unrealConsoleKeybind_Label.AutoSize = true;
		this.unrealConsoleKeybind_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.unrealConsoleKeybind_Label.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.unrealConsoleKeybind_Label.ForeColor = System.Drawing.Color.FromArgb(193, 200, 207);
		this.unrealConsoleKeybind_Label.Location = new System.Drawing.Point(291, 3);
		this.unrealConsoleKeybind_Label.Margin = new System.Windows.Forms.Padding(0);
		this.unrealConsoleKeybind_Label.Name = "unrealConsoleKeybind_Label";
		this.unrealConsoleKeybind_Label.Size = new System.Drawing.Size(58, 24);
		this.unrealConsoleKeybind_Label.TabIndex = 999;
		this.unrealConsoleKeybind_Label.Text = "Tilde";
		this.label20.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label20.AutoSize = true;
		this.label20.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label20.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label20.ForeColor = System.Drawing.Color.White;
		this.label20.Location = new System.Drawing.Point(349, 5);
		this.label20.Margin = new System.Windows.Forms.Padding(0);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(42, 21);
		this.label20.TabIndex = 999;
		this.label20.Text = "key";
		this.PublicIPTrustWarning_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.PublicIPTrustWarning_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.PublicIPTrustWarning_Label.ForeColor = System.Drawing.Color.White;
		this.PublicIPTrustWarning_Label.Location = new System.Drawing.Point(563, 43);
		this.PublicIPTrustWarning_Label.Name = "PublicIPTrustWarning_Label";
		this.PublicIPTrustWarning_Label.Size = new System.Drawing.Size(385, 42);
		this.PublicIPTrustWarning_Label.TabIndex = 1025;
		this.PublicIPTrustWarning_Label.Text = "Note: Only share your public IP with people you trust";
		this.label22.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label22.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label22.ForeColor = System.Drawing.Color.White;
		this.label22.Location = new System.Drawing.Point(10, 400);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(532, 19);
		this.label22.TabIndex = 1026;
		this.label22.Text = "Enjoy playing old Fortnite!";
		this.label23.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label23.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.label23.ForeColor = System.Drawing.Color.White;
		this.label23.Location = new System.Drawing.Point(10, 376);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(534, 21);
		this.label23.TabIndex = 1027;
		this.label23.Text = "3. Press the Enter key to join the server!";
		this.label24.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label24.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label24.ForeColor = System.Drawing.Color.White;
		this.label24.Location = new System.Drawing.Point(8, 252);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(535, 90);
		this.label24.TabIndex = 1028;
		this.label24.Text = resources.GetString("label24.Text");
		this.label25.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label25.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.label25.ForeColor = System.Drawing.Color.White;
		this.label25.Location = new System.Drawing.Point(10, 126);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(533, 22);
		this.label25.TabIndex = 1029;
		this.label25.Text = "You should now see a tiny command line appear at the bottom of Fortnite";
		this.label26.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.label26.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label26.ForeColor = System.Drawing.Color.White;
		this.label26.Location = new System.Drawing.Point(8, 201);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(535, 19);
		this.label26.TabIndex = 1030;
		this.label26.Text = "(replace <IP ADDRESS> with the IP address of the server you want to connect to)";
		this.tableLayoutPanel9.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.tableLayoutPanel9.ColumnCount = 3;
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel9.Controls.Add(this.copyIP_Label, 2, 0);
		this.tableLayoutPanel9.Controls.Add(this.UserPublicIP_Label, 1, 0);
		this.tableLayoutPanel9.Controls.Add(this.yourPublicIP_Label, 0, 0);
		this.tableLayoutPanel9.Location = new System.Drawing.Point(563, 18);
		this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel9.Name = "tableLayoutPanel9";
		this.tableLayoutPanel9.RowCount = 1;
		this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel9.Size = new System.Drawing.Size(354, 25);
		this.tableLayoutPanel9.TabIndex = 1031;
		this.copyIP_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.copyIP_Label.AutoSize = true;
		this.copyIP_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.copyIP_Label.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.copyIP_Label.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.copyIP_Label.Location = new System.Drawing.Point(258, 4);
		this.copyIP_Label.Margin = new System.Windows.Forms.Padding(0);
		this.copyIP_Label.Name = "copyIP_Label";
		this.copyIP_Label.Size = new System.Drawing.Size(98, 17);
		this.copyIP_Label.TabIndex = 999;
		this.copyIP_Label.TabStop = true;
		this.copyIP_Label.Text = "(click to copy)";
		this.copyIP_Label.Visible = false;
		this.copyIP_Label.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.copyIPLabel_LinkClicked);
		this.UserPublicIP_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.UserPublicIP_Label.AutoSize = true;
		this.UserPublicIP_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.UserPublicIP_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.UserPublicIP_Label.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.UserPublicIP_Label.Location = new System.Drawing.Point(121, 3);
		this.UserPublicIP_Label.Margin = new System.Windows.Forms.Padding(0);
		this.UserPublicIP_Label.Name = "UserPublicIP_Label";
		this.UserPublicIP_Label.Size = new System.Drawing.Size(137, 18);
		this.UserPublicIP_Label.TabIndex = 999;
		this.UserPublicIP_Label.TabStop = true;
		this.UserPublicIP_Label.Text = "click to see your IP";
		this.UserPublicIP_Label.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.UserPublicIPLabel_LinkClicked);
		this.yourPublicIP_Label.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.yourPublicIP_Label.AutoSize = true;
		this.yourPublicIP_Label.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.yourPublicIP_Label.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.yourPublicIP_Label.ForeColor = System.Drawing.Color.White;
		this.yourPublicIP_Label.Location = new System.Drawing.Point(0, 3);
		this.yourPublicIP_Label.Margin = new System.Windows.Forms.Padding(0);
		this.yourPublicIP_Label.Name = "yourPublicIP_Label";
		this.yourPublicIP_Label.Size = new System.Drawing.Size(121, 19);
		this.yourPublicIP_Label.TabIndex = 999;
		this.yourPublicIP_Label.Text = "Your Public IP:";
		this.groupBox1.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.groupBox1.Controls.Add(this.tableLayoutPanel12);
		this.groupBox1.Controls.Add(this.PortReminderText);
		this.groupBox1.Controls.Add(this.tableLayoutPanel11);
		this.groupBox1.Font = new System.Drawing.Font("Arial", 12.226416f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.groupBox1.ForeColor = System.Drawing.Color.White;
		this.groupBox1.Location = new System.Drawing.Point(563, 82);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(385, 351);
		this.groupBox1.TabIndex = 1032;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "IMPORTANT";
		this.tableLayoutPanel12.ColumnCount = 2;
		this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel12.Controls.Add(this.linkLabel4, 1, 0);
		this.tableLayoutPanel12.Controls.Add(this.label29, 0, 0);
		this.tableLayoutPanel12.Location = new System.Drawing.Point(10, 316);
		this.tableLayoutPanel12.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel12.Name = "tableLayoutPanel12";
		this.tableLayoutPanel12.RowCount = 1;
		this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tableLayoutPanel12.Size = new System.Drawing.Size(365, 19);
		this.tableLayoutPanel12.TabIndex = 999;
		this.linkLabel4.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.linkLabel4.AutoSize = true;
		this.linkLabel4.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.linkLabel4.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.linkLabel4.Location = new System.Drawing.Point(267, 0);
		this.linkLabel4.Margin = new System.Windows.Forms.Padding(0);
		this.linkLabel4.Name = "linkLabel4";
		this.linkLabel4.Size = new System.Drawing.Size(77, 19);
		this.linkLabel4.TabIndex = 999;
		this.linkLabel4.TabStop = true;
		this.linkLabel4.Text = "click here";
		this.linkLabel4.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.PortForwardLink_Label_LinkClicked);
		this.label29.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label29.AutoSize = true;
		this.label29.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label29.ForeColor = System.Drawing.Color.White;
		this.label29.Location = new System.Drawing.Point(0, 0);
		this.label29.Margin = new System.Windows.Forms.Padding(0);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(267, 19);
		this.label29.TabIndex = 999;
		this.label29.Text = "Learn how to port forward your router:\r\n\r\n";
		this.PortReminderText.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.PortReminderText.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		this.PortReminderText.ForeColor = System.Drawing.Color.White;
		this.PortReminderText.Location = new System.Drawing.Point(10, 28);
		this.PortReminderText.Name = "PortReminderText";
		this.PortReminderText.Size = new System.Drawing.Size(365, 261);
		this.PortReminderText.TabIndex = 999;
		this.PortReminderText.Text = resources.GetString("PortReminderText.Text");
		this.tableLayoutPanel11.ColumnCount = 2;
		this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel11.Controls.Add(this.linkLabel3, 1, 0);
		this.tableLayoutPanel11.Controls.Add(this.label28, 0, 0);
		this.tableLayoutPanel11.Location = new System.Drawing.Point(10, 289);
		this.tableLayoutPanel11.Margin = new System.Windows.Forms.Padding(0);
		this.tableLayoutPanel11.Name = "tableLayoutPanel11";
		this.tableLayoutPanel11.RowCount = 1;
		this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel11.Size = new System.Drawing.Size(365, 27);
		this.tableLayoutPanel11.TabIndex = 999;
		this.linkLabel3.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.linkLabel3.AutoSize = true;
		this.linkLabel3.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.linkLabel3.LinkColor = System.Drawing.Color.FromArgb(0, 147, 211);
		this.linkLabel3.Location = new System.Drawing.Point(281, 4);
		this.linkLabel3.Margin = new System.Windows.Forms.Padding(0);
		this.linkLabel3.Name = "linkLabel3";
		this.linkLabel3.Size = new System.Drawing.Size(77, 19);
		this.linkLabel3.TabIndex = 999;
		this.linkLabel3.TabStop = true;
		this.linkLabel3.Text = "click here";
		this.linkLabel3.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.WindowsDefenderLink_Label_LinkClicked);
		this.label28.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label28.AutoSize = true;
		this.label28.Font = new System.Drawing.Font("Arial", 10.867925f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
		this.label28.ForeColor = System.Drawing.Color.White;
		this.label28.Location = new System.Drawing.Point(0, 4);
		this.label28.Margin = new System.Windows.Forms.Padding(0);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(281, 19);
		this.label28.TabIndex = 999;
		this.label28.Text = "Learn to port forward Windows Firewall:";
		this.HowToJoinLabel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.HowToJoinLabel.Font = new System.Drawing.Font("Arial", 14.264151f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
		this.HowToJoinLabel.ForeColor = System.Drawing.Color.White;
		this.HowToJoinLabel.Location = new System.Drawing.Point(10, 15);
		this.HowToJoinLabel.Name = "HowToJoinLabel";
		this.HowToJoinLabel.Size = new System.Drawing.Size(533, 27);
		this.HowToJoinLabel.TabIndex = 1033;
		this.HowToJoinLabel.Text = "How To Manually Connect To Any Server:";
		this.ConnectToAnyServer_Panel.BackColor = System.Drawing.Color.FromArgb(20, 21, 27);
		this.ConnectToAnyServer_Panel.Controls.Add(this.PublicIPTrustWarning_Label);
		this.ConnectToAnyServer_Panel.Controls.Add(this.groupBox1);
		this.ConnectToAnyServer_Panel.Controls.Add(this.tableLayoutPanel6);
		this.ConnectToAnyServer_Panel.Controls.Add(this.tableLayoutPanel9);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label22);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label12);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label23);
		this.ConnectToAnyServer_Panel.Controls.Add(this.HowToJoinLabel);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label24);
		this.ConnectToAnyServer_Panel.Controls.Add(this.tableLayoutPanel8);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label26);
		this.ConnectToAnyServer_Panel.Controls.Add(this.label25);
		this.ConnectToAnyServer_Panel.Location = new System.Drawing.Point(14, 743);
		this.ConnectToAnyServer_Panel.Name = "ConnectToAnyServer_Panel";
		this.ConnectToAnyServer_Panel.Size = new System.Drawing.Size(961, 445);
		this.ConnectToAnyServer_Panel.TabIndex = 1034;
		this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new System.Drawing.Point(0, 1188);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(994, 10);
		this.panel1.TabIndex = 1035;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoScroll = true;
		this.BackColor = System.Drawing.Color.FromArgb(5, 5, 5);
		base.ClientSize = new System.Drawing.Size(1013, 736);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.ConnectToAnyServer_Panel);
		base.Controls.Add(this.ConnectToCustomBackend_Panel);
		base.Controls.Add(this.ConnectUsingPlayButton_Panel);
		base.Controls.Add(this.FAQ_Header_Panel);
		base.Controls.Add(this.HowToSingleplayer_Panel);
		this.Font = new System.Drawing.Font("Arial", 10.18868f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "FAQForm";
		this.Text = "FAQ";
		base.Load += new System.EventHandler(this.FAQForm_Load);
		this.tableLayoutPanel4.ResumeLayout(false);
		this.tableLayoutPanel4.PerformLayout();
		this.HowToSingleplayer_Panel.ResumeLayout(false);
		this.FAQ_Header_Panel.ResumeLayout(false);
		this.ConnectUsingPlayButton_Panel.ResumeLayout(false);
		this.ConnectToCustomBackend_Panel.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.tableLayoutPanel7.ResumeLayout(false);
		this.tableLayoutPanel7.PerformLayout();
		this.ManuallyConnect_Step1_TableLayoutPanel.ResumeLayout(false);
		this.ManuallyConnect_Step1_TableLayoutPanel.PerformLayout();
		this.tableLayoutPanel3.ResumeLayout(false);
		this.tableLayoutPanel3.PerformLayout();
		this.PortReminderGroup.ResumeLayout(false);
		this.tableLayoutPanel5.ResumeLayout(false);
		this.tableLayoutPanel5.PerformLayout();
		this.portForwardRouter_TableLayout.ResumeLayout(false);
		this.portForwardRouter_TableLayout.PerformLayout();
		this.tableLayoutPanel6.ResumeLayout(false);
		this.tableLayoutPanel6.PerformLayout();
		this.tableLayoutPanel8.ResumeLayout(false);
		this.tableLayoutPanel8.PerformLayout();
		this.tableLayoutPanel9.ResumeLayout(false);
		this.tableLayoutPanel9.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.tableLayoutPanel12.ResumeLayout(false);
		this.tableLayoutPanel12.PerformLayout();
		this.tableLayoutPanel11.ResumeLayout(false);
		this.tableLayoutPanel11.PerformLayout();
		this.ConnectToAnyServer_Panel.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
