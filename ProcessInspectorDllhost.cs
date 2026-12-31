using Microsoft.Win32;
using System;
using System.Text.RegularExpressions;

namespace prkiller_ng
{
	/// <summary>
	/// Windows COM Surrogate (DllHost) processes inspector
	/// </summary>
	class DllhostProcessInspector : ProcessInspector
	{
		public override bool Applicable(string ProcessName)
		{
			if (ProcessName.ToLowerInvariant() == "dllhost") return true;
			else return false;
		}

		/// <summary>
		/// Inspect an svchost.exe process for details
		/// </summary>
		public override string Inspect(ProcessInfo PI)
		{
			if (!PI.CommandLine.ToLowerInvariant().StartsWith(Environment.SystemDirectory.ToLowerInvariant()))
				throw new Exception("Not a true COM Surrogate process!");

			string ComponentId;
			Match CmdLineRegex = Regex.Match(PI.CommandLine, @"/Processid:{([A-Za-z0-9\-]*)}");
			if (!CmdLineRegex.Success) throw new Exception("Strange command line!");
			ComponentId = CmdLineRegex.Groups[1].Value;

			string ObjectName = "[no name]", InProcServer32 = "[no InProcServer32]", ProgId = "[no ProgId]";
			RegistryKey ObjectKey = Registry.ClassesRoot.OpenSubKey(@"CLSID").OpenSubKey("{" + ComponentId + "}");
			if (ObjectKey == null) ObjectKey = Registry.ClassesRoot.OpenSubKey(@"Wow6432Node\CLSID").OpenSubKey("{" + ComponentId + "}");
			if (ObjectKey == null) throw new Exception("Unknown CLSID: " + ComponentId);

			ObjectName = ObjectKey.GetValue(null).ToString() ?? "[no name]";

			RegistryKey InProcServer32Key = ObjectKey.OpenSubKey("InProcServer32");
			if (InProcServer32Key != null) InProcServer32 = InProcServer32Key.GetValue(null).ToString() ?? "[no InProcServer32]";

			RegistryKey ProgIdKey = ObjectKey.OpenSubKey("ProgId");
			if (ProgIdKey != null) ProgId = ProgIdKey.GetValue(null).ToString() ?? "[no ProgId]";

			return string.Format("COM Object '{0}' ({1}) for {2}.", ObjectName, InProcServer32, ProgId);
		}
	}
}
