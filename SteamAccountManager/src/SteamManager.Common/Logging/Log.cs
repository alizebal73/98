using Serilog;
using Serilog.Events;
using System;
using System.IO;

namespace SteamManager.Common.Logging
{
	public static class Log
	{
		private static bool _configured;
		public static void Configure(string appName)
		{
			if (_configured) return;
			var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			var dir = Path.Combine(appData, appName, "logs");
			Directory.CreateDirectory(dir);
			var logPath = Path.Combine(dir, "log-.txt");
			Log.Logger = new LoggerConfiguration()
				.MinimumLevel.Debug()
				.Enrich.FromLogContext()
				.WriteTo.File(logPath, rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Information)
				.WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Debug)
				.CreateLogger();
			_configured = true;
		}
	}
}