using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace HD.Station.Contents {
    public static class Utils {
        public static string GetNumber(string str) {
            try {
                var number = Regex.Match(str, @"\d+").Value;

                return number;
            }
            catch {
                return "0";
            }
        }
        public static string ParseGuidsToString(List<Guid> guids) {
            var result = "";
            try { 
            foreach (var temp in guids) {
                result += "'" + temp.ToString() + "',";
            }
            return result.Remove(result.LastIndexOf(","));
            }
            catch {
                return "";
            }
        }
        public static string ParseToString(List<string> guids)
        {
            var result = "";
            try
            {
                foreach (var temp in guids)
                {
                    result += "'" + temp.ToString() + "',";
                }
                return result.Remove(result.LastIndexOf(","));
            }
            catch
            {
                return "";
            }
        }
        public static string ConvertFileSizeToString(long fileSizeInBytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double size = fileSizeInBytes;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }

            return $"{size:0.##} {sizes[order]}";
        }
    }
    public static class ObjectUtil
    {
        public static Dictionary<string, string> ObjectToDictionary(object obj, string name)
        {
            Dictionary<string, string> ret = new Dictionary<string, string>();
            foreach (PropertyInfo prop in obj.GetType().GetProperties().Where(p => p.GetIndexParameters().Length == 0))
            {
                string propName = prop.Name;
                var val = prop.GetValue(obj, null);
                if (val != null)
                {
                    ret.Add(name + propName, val.ToString());
                }
                else
                {
                    ret.Add(name + propName, null);
                }
            }
            return ret;
        }
    }
    public static class ConvertEpisodeName
    {
        public static string RemovePrefix(string title, string episodeStr)
        {
            Regex regex = new Regex(@"(\d+)$",
            RegexOptions.Compiled |
            RegexOptions.CultureInvariant);
            Match match = regex.Match(title);
            if (match.Success)
            {
                title = regex.Replace(title, episodeStr);
            }
            else
            {
                title = title + episodeStr;
            }
            return title;
        }
    }
}
