using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace HD.Station.Contents.SqlServer
{
    public class ContentDbFunctions
    {
        [DbFunction("JSON_VALUE", "")]
        public static string JsonValue(string source, [NotParameterized] string path) => throw new NotSupportedException();
        [DbFunction("ISJSON","")]
        public static bool IsJson(string source) => throw new NotSupportedException();
        public static bool JsonDeepFilter(Guid contentId, string jsonFieldName, string values) => throw new NotSupportedException();
    }
}
