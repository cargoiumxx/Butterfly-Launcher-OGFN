using System;
using System.Threading;
using System.Windows.Forms;

namespace ButterflyLauncher;

internal static class Program
{
	private static Mutex mutex = new Mutex(initiallyOwned: true, "ButterflyLauncher");

	[STAThread]
	private static void Main()
	{
		if (!mutex.WaitOne(TimeSpan.Zero, exitContext: true))
		{
			MessageBox.Show("Another instance of the ButterflyLauncher is already running");
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		ApplicationConfiguration.Initialize();
		Application.Run(new Home());
		mutex.ReleaseMutex();
	}
}
