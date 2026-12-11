using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace Authenticatr.Core.Util {
    public class ServiceHelper {

        public enum AuthenticatorServiceCommands {
            RefreshSettingsNoReload = 130,
            RefreshSettingsReloadService = 131,

            ReloadServiceNoSettingsRefresh = 140,
        }


        public static string GetPathOfService( string mServiceName) {
            string registryPath = @"SYSTEM\CurrentControlSet\Services\" + mServiceName;
            RegistryKey keyHKLM = Registry.LocalMachine;

            RegistryKey key;
            key = keyHKLM.OpenSubKey(registryPath);
            string value = key.GetValue("ImagePath").ToString();
            key.Close();
            return ExpandEnvironmentVariables(value);
            //return value;
        }

        private static string ExpandEnvironmentVariables(string path) {
            return Environment.ExpandEnvironmentVariables(path);
        }

        public static string GetCleanServiceImagePath(string rawImagePath)
        {
            if (string.IsNullOrWhiteSpace(rawImagePath))
                throw new ArgumentException("ImagePath cannot be empty.", nameof(rawImagePath));

            // 1. Expand environment variables like %SystemRoot% or %ProgramFiles%
            string expanded = Environment.ExpandEnvironmentVariables(rawImagePath.Trim());

            // 2. Handle quoted paths: e.g. "C:\Program Files\MyService\service.exe" -arg1
            if (expanded.StartsWith("\""))
            {
                int closingQuote = expanded.IndexOf("\"", 1);
                string quotedPath = closingQuote > 1
                    ? expanded.Substring(1, closingQuote - 1)
                    : expanded.Trim('"');

                return Path.GetFullPath(quotedPath);
            }

            // 3. Handle unquoted paths (mimics Windows CreateProcess / SCM resolution)
            // Probes at every space: "C:\Program.exe", then "C:\Program Files\My.exe", etc.
            int spaceIndex = expanded.IndexOf(' ');
            while (spaceIndex != -1)
            {
                string candidate = expanded.Substring(0, spaceIndex);
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }

                spaceIndex = expanded.IndexOf(' ', spaceIndex + 1);
            }

            // 4. No arguments found, or the entire string is the path
            return Path.GetFullPath(expanded);
        }
    }
}
