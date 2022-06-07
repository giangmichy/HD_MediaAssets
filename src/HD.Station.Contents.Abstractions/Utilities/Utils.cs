using System;
using System.Collections.Generic;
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
    }
}
