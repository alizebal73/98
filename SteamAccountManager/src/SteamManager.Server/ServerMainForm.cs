using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SteamManager.Common.Config;
using SteamManager.Server.Services;

namespace SteamManager.Server
{
	public sealed class ServerMainForm : Form
	{
		private readonly AppConfig _config;
		private readonly TabControl _tabs = new TabControl();
		private readonly DataGridView _accountsGrid = new DataGridView();
		private readonly DataGridView _clientsGrid = new DataGridView();
		private readonly DataGridView _assignmentsGrid = new DataGridView();
		private readonly Button _addAccount = new Button();
		private readonly Button _editAccount = new Button();
		private readonly Button _deleteAccount = new Button();
		private readonly ServerRuntime _runtime;
		private readonly Timer _timer = new Timer();

		public ServerMainForm(AppConfig config)
		{
			_config = config;
			_runtime = new ServerRuntime(config);
			Text = "Steam Account Manager - Server";
			Width = 1100;
			Height = 700;
			StartPosition = FormStartPosition.CenterScreen;
			InitializeUi();
			_runtime.OnlineChanged += RefreshClients;
			Load += (s,e) => { _runtime.Start(); _timer.Interval = 3000; _timer.Tick += (s2,e2)=> RefreshClients(); _timer.Start(); };
			FormClosed += (s,e) => { _timer.Stop(); _runtime.Stop(); };
		}

		private void InitializeUi()
		{
			_tabs.Dock = DockStyle.Fill;
			Controls.Add(_tabs);

			var tabAccounts = new TabPage("Accounts");
			var tabClients = new TabPage("Clients");
			var tabAssignments = new TabPage("Assignments");
			var tabLogs = new TabPage("Logs");
			_tabs.TabPages.Add(tabAccounts);
			_tabs.TabPages.Add(tabClients);
			_tabs.TabPages.Add(tabAssignments);
			_tabs.TabPages.Add(tabLogs);

			_accountsGrid.Dock = DockStyle.Fill;
			_accountsGrid.ReadOnly = true;
			_accountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			var accountsPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
			var accountsButtons = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.LeftToRight, Height = 40 };
			_addAccount.Text = "Add";
			_editAccount.Text = "Edit";
			_deleteAccount.Text = "Delete";
			_addAccount.Click += (s, e) => MessageBox.Show("Add Account - TODO");
			_editAccount.Click += (s, e) => MessageBox.Show("Edit Account - TODO");
			_deleteAccount.Click += (s, e) => MessageBox.Show("Delete Account - TODO");
			accountsButtons.Controls.AddRange(new Control[] { _addAccount, _editAccount, _deleteAccount });
			accountsPanel.Controls.Add(accountsButtons, 0, 0);
			accountsPanel.Controls.Add(_accountsGrid, 0, 1);
			tabAccounts.Controls.Add(accountsPanel);

			_clientsGrid.Dock = DockStyle.Fill;
			_clientsGrid.ReadOnly = true;
			_clientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			tabClients.Controls.Add(_clientsGrid);

			_assignmentsGrid.Dock = DockStyle.Fill;
			_assignmentsGrid.ReadOnly = true;
			_assignmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			tabAssignments.Controls.Add(_assignmentsGrid);

			var logsBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, ReadOnly = true };
			tabLogs.Controls.Add(logsBox);
		}

		private void RefreshClients()
		{
			if (InvokeRequired) { BeginInvoke(new Action(RefreshClients)); return; }
			var table = new DataTable();
			table.Columns.Add("MAC");
			table.Columns.Add("LastSeenUtc");
			foreach (var kv in _runtime.Online.OrderByDescending(k => k.Value))
			{
				table.Rows.Add(kv.Key, kv.Value.ToString("u"));
			}
			_clientsGrid.DataSource = table;
		}
	}
}