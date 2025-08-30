using System;
using System.Windows.Forms;
using SteamManager.Common.Config;
using SteamManager.Common.Logging;

namespace SteamManager.Server
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Log.Configure("SteamManager.Server");
			var config = AppConfig.LoadOrCreate("SteamManager.Server");
			Application.Run(new ServerMainForm(config));
		}
	}
}