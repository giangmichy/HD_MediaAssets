using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HD.Station.Contents.ViewServices
{
    public static class FileNameHepler
    {
        private static Regex _regex = new Regex(@"\$\((\w+)\)");
        /// <summary>
        /// Build file name by the pattern and mapping dictionary
        /// <para>$(broadcastDate)/$(contentCode)_$(contentName)$(ext)</para>
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static string BuildFileName(string pattern, Dictionary<string, string?> dict)
        {
            var paths = pattern.Split('/');

            for (var i = 0; i < paths.Length; i++)
            {
                var path = paths[i];
                var matches = _regex.Matches(path);
                foreach (Match match in matches)
                {
                    var key = match.Groups[1].Value;
                    if (dict.ContainsKey(key))
                    {
                        path = path.Replace(match.Value, dict[key] ?? string.Empty);
                    }
                }
                paths[i] = path;
            }
            return Path.Combine(paths).Replace(Path.DirectorySeparatorChar, '/');
        }

        public static string MakeValidFileNameWithSpace(string name)
        {
            string arg = Regex.Escape(new string(Path.GetInvalidFileNameChars()));
            string pattern = string.Format("([{0}]*\\.+$)|([{0}]+)", arg);
            name = Regex.Replace(name, pattern, "_");
            name = Regex.Replace(name, "[^\\w().\\s-]+", "_");
            name = Regex.Replace(name, "[-]+", "-");
            return Regex.Replace(name, "[_]+", "_");
        }

        public static string ToValidFileNameWithSpace(this string name)
        {
            return MakeValidFileNameWithSpace(name);
        }
    }
}
