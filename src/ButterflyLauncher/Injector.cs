using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ButterflyLauncher;

internal class Injector
{
	[DllImport("kernel32.dll")]
	public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesWritten);

	[DllImport("kernel32.dll")]
	private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttribute, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

	public static async Task InjectDLL(string dllLocation, int procID)
	{
		await Task.Run(() =>
		{
			if (!File.Exists(dllLocation))
			{
				MessageBox.Show("INJECTOR-ERROR: The specified DLL file could not be found: " + Path.GetFileName(dllLocation), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, procID);
				if (intPtr == IntPtr.Zero)
				{
					MessageBox.Show($"INJECTOR-ERROR: Could not open Fortnite process (ID: {procID}) with DLL file: {Path.GetFileName(dllLocation)}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					IntPtr intPtr2 = VirtualAllocEx(intPtr, IntPtr.Zero, (uint)((dllLocation.Length + 1) * Marshal.SizeOf(typeof(char))), 4096u, 64u);
					UIntPtr lpNumberOfBytesWritten;
					if (intPtr2 == IntPtr.Zero)
					{
						MessageBox.Show($"INJECTOR-ERROR: Could not allocate memory in the remote process (ID: {procID}) for DLL file: {Path.GetFileName(dllLocation)}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (!WriteProcessMemory(intPtr, intPtr2, Encoding.Default.GetBytes(dllLocation), (uint)((dllLocation.Length + 1) * Marshal.SizeOf(typeof(char))), out lpNumberOfBytesWritten))
					{
						MessageBox.Show($"INJECTOR-ERROR: Could not write to allocate memory in the remote process (ID: {procID}) for DLL file: {Path.GetFileName(dllLocation)}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						IntPtr procAddress = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
						if (procAddress == IntPtr.Zero)
						{
							MessageBox.Show("INJECTOR-ERROR: Could not find LoadLibraryA function in kernel32.dll", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							int i = 1;
							IntPtr intPtr3 = IntPtr.Zero;
							for (; i <= 3; i++)
							{
								intPtr3 = CreateRemoteThread(intPtr, IntPtr.Zero, 0u, procAddress, intPtr2, 0u, IntPtr.Zero);
								if (intPtr3 != IntPtr.Zero)
								{
									break;
								}
								Thread.Sleep(1000);
							}
							if (intPtr3 == IntPtr.Zero)
							{
								MessageBox.Show($"ERROR: Failed to inject DLL file ({Path.GetFileName(dllLocation)}) into process ({procID}) after {3} attempts", "DLL Injection Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
						}
					}
				}
			}
		});
	}
}
