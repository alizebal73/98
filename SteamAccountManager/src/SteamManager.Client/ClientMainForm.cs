using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using SteamManager.Common.Config;

namespace SteamManager.Client
{
	public sealed class ClientMainForm : Form
	{
		private readonly AppConfig _config;
		private readonly Label _macLabel = new Label();
		private readonly Button _autoLogin = new Button();
		private readonly Button _manualLogin = new Button();
		private readonly Button _settings = new Button();

		public ClientMainForm(AppConfig config)
		{
			_config = config;
			Text = "Steam Account Manager - Client";
			Width = 600;
			Height = 300;
			StartPosition = FormStartPosition.CenterScreen;
			InitializeUi();
		}

		private void InitializeUi()
		{
			var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
			_macLabel.Text = $"MAC: {GetPrimaryMac()}";
			_autoLogin.Text = "Auto Login";
			_manualLogin.Text = "Manual Login";
			_settings.Text = "Settings";

			_autoLogin.Click += (s,e) => MessageBox.Show("Auto Login - TODO: connect to server and fetch account, then launch Steam");
			_manualLogin.Click += (s,e) => LaunchSteam();
			_settings.Click += (s,e) => MessageBox.Show("Settings - TODO: password protected panel");

			panel.Controls.Add(new Label { Text = "Steam Client Controller", Dock = DockStyle.Top, AutoSize = true });
			panel.Controls.Add(_macLabel);
			panel.Controls.Add(_autoLogin);
			panel.Controls.Add(_manualLogin);
			panel.Controls.Add(_settings);
			Controls.Add(panel);
		}

		private static string GetPrimaryMac()
		{
			foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
			{
				if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback || nic.OperationalStatus != OperationalStatus.Up) continue;
				return nic.GetPhysicalAddress().ToString();
			}
			return "UNKNOWN";
		}

		private void LaunchSteam()
		{
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = "steam://open/main",
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to launch Steam: {ex.Message}");
			}
		}
	}
}