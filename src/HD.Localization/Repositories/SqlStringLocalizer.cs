using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HD.Localization.Repositories
{
    public class SqlStringLocalizer : IStringLocalizer
    {
        protected LocalizationDbContext DbContext { get; private set; }

        protected CultureInfo Culture { get; private set; }

        protected string BaseName { get; private set; }

        protected IStringLocalizer Parent { get; private set; }

        protected ILogger Logger { get; private set; }

        IHostingEnvironment Environment { get; }

        public SqlStringLocalizer(LocalizationDbContext dbContext, string baseName, ILogger logger, IHostingEnvironment env)
            : this(dbContext, baseName, null, logger, env)
        {
        }

        public SqlStringLocalizer(LocalizationDbContext dbContext, string baseName, CultureInfo cultureInfo, ILogger logger, IHostingEnvironment env)
        {
            DbContext = dbContext;
            Culture = cultureInfo;
            BaseName = baseName ?? string.Empty;
            Logger = logger;
            Environment = env;
        }

        public LocalizedString this[string name]
        {
            get
            {
                name = name.Trim();
                var value = GetString(name);
                var resourceNotFound = value == null;

                if (value == null)
                {
                    value = Environment.IsDevelopment() ? "[" + name + "]" : name;
                }

                return new LocalizedString(name, value, resourceNotFound);
            }
        }

        public LocalizedString this[string name, params object[] arguments]
        {
            get
            {
                name = name.Trim();
                var format = GetString(name);
                var resourceNotFound = format == null;
                if (format == null)
                {
                    format = Environment.IsDevelopment() ? "[" + name + "]" : name;
                }

                var value = string.Format(format, arguments);
                return new LocalizedString(name, value, resourceNotFound);
            }
        }

        public IStringLocalizer WithCulture(CultureInfo culture)
        {
            return new SqlStringLocalizer(DbContext, BaseName, culture, Logger, Environment);
        }

        private string GetString(string name)
        {
            var culture = Culture ?? CultureInfo.CurrentUICulture;

            LocalizedText value = null;
            try
            {
                do
                {
                    value = DbContext.LocalizedTexts
                        .Where(l => !l.Disabled && l.Key == name && l.Culture == culture.Name)
                        .Where(l=>!string.IsNullOrWhiteSpace(l.Value))
                        .OrderBy(l=>l.Scope == BaseName ? 0 : 1)
                        .FirstOrDefault();

                    culture = culture.Parent;
                } while (value == null  && culture != null && !string.IsNullOrEmpty(culture.Name));
            }
            catch { }

            if (Environment.IsDevelopment() && (value == null || value.Key != name || value.Scope != BaseName))
            {
                try
                {
                    if (!DbContext.LocalizableTexts.Any(l => l.Key == name && l.Scope == BaseName))
                    {
                        DbContext.LocalizableTexts.Add(new LocalizableText
                        {
                            Scope = BaseName,
                            Key = name,
                            Description = name
                        });
                        DbContext.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning(ex.ToString());
                }

            }

            string text = value == null || string.IsNullOrWhiteSpace(value.Value) ? name : value.Value;


            if (Environment.IsDevelopment())
            {
                return "[" + text + "]";
            }
            else
            {
                return text;
            }
        }

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        {
            var culture = this.Culture ?? CultureInfo.CurrentUICulture;

            do
            {
                var query = DbContext.LocalizedTexts
                    .Where(l => l.Culture == culture.Name)
                    .OrderBy(l => l.Key)
                    .ThenBy(l => l.Scope);

                foreach (var s in query.Select(l => new LocalizedString(l.Key, l.Value, true)))
                {
                    yield return s;
                }

                culture = culture.Parent;
            } while (includeParentCultures && !string.IsNullOrEmpty(culture.Name));
        }
    }
}
