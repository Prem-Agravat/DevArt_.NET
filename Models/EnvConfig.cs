using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace DevArt.Models
{
    /// <summary>
    /// Simple .env file loader for ASP.NET Web Forms (.NET Framework).
    /// Reads key=value pairs from the project's .env file so passwords
    /// and secrets stay out of Web.config and GitHub.
    /// </summary>
    public static class EnvConfig
    {
        /// <summary>Loads key=value pairs from the root .env file if present.</summary>
        private static Dictionary<string, string> LoadEnvFile()
        {
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string envPath = Path.Combine(baseDir, ".env");

            if (!File.Exists(envPath) && System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                string mapped = System.Web.Hosting.HostingEnvironment.MapPath("~/.env");
                if (!string.IsNullOrEmpty(mapped)) envPath = mapped;
            }

            if (!File.Exists(envPath)) return values;

            foreach (string rawLine in File.ReadAllLines(envPath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

                int sep = line.IndexOf('=');
                if (sep <= 0) continue;

                string key = line.Substring(0, sep).Trim();
                string val = line.Substring(sep + 1).Trim();

                // Strip surrounding quotes if present
                if (val.Length >= 2 &&
                    ((val.StartsWith("\"") && val.EndsWith("\"")) ||
                     (val.StartsWith("'") && val.EndsWith("'"))))
                {
                    val = val.Substring(1, val.Length - 2);
                }

                values[key] = val;
            }

            return values;
        }

        /// <summary>
        /// Gets a setting from .env first; falls back to Web.config appSettings
        /// or the provided default value if not found.
        /// </summary>
        public static string Get(string envKey, string webConfigKey = null, string defaultValue = "")
        {
            Dictionary<string, string> env = LoadEnvFile();
            string val;
            if (env.TryGetValue(envKey, out val) && !string.IsNullOrEmpty(val))
            {
                return val;
            }

            if (!string.IsNullOrEmpty(webConfigKey))
            {
                string cfg = ConfigurationManager.AppSettings[webConfigKey];
                if (!string.IsNullOrEmpty(cfg)) return cfg;
            }

            return defaultValue;
        }
    }
}

