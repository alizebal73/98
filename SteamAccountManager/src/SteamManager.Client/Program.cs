using System;
using System.Windows.Forms;
using SteamManager.Common.Config;
using SteamManager.Common.Logging;

namespace SteamManager.Client
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Log.Configure("SteamManager.Client");
			var config = AppConfig.LoadOrCreate("SteamManager.Client");
			Application.Run(new ClientMainForm(config));
		}
	}
}