using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Models
{
    public class ContentMaterialModel
    {
        public Guid Id { get; set; }
        public string MaterialStatus { get => GetProperty<string>(); set => SetProperty(value); }
        public string MaterialStatusModifiedUser { get => GetProperty<string>(); set => SetProperty(value); }
        public string MaterialUser_SceneReview { get => GetProperty<string>(); set => SetProperty(value); }
        public DateTimeOffset? MaterialStatusLastModified { get => GetProperty<DateTimeOffset?>(); set => SetProperty(value); }
        public DateTimeOffset? MaterialDate_SceneReview { get => GetProperty<DateTimeOffset?>(); set => SetProperty(value); }
        public string MaterialStatusContextual { get; set; }
        public string MaterialStatusDescription { get; set; }
        public ContentMaterialModel(Content content)
        {
            this.Id = content.Id;
            this.SerializedProperties = content.SerializedProperties;
        }

        public ContentMaterialModel()
        {
        }

        public string SerializedProperties
        {
            get
            {
                return Properties.ToString();
            }
            protected set
            {
                Properties = JsonConvert.DeserializeObject<JObject>(string.IsNullOrEmpty(value) ? "{}" : value);
            }
        }

        public virtual JObject Properties { get; set; } = new JObject();
        protected virtual T GetProperty<T>(Func<T> defaultValue = null, [CallerMemberName] string name = null)
        {
            var item = Properties[name];
            return item != null ? item.ToObject<T>() : defaultValue != null ? defaultValue() : default;
        }

        protected virtual T GetProperty<T>(Type type, Func<T> defaultValue = null, [CallerMemberName] string name = null)
        {
            var item = Properties[name];
            return item != null ? (T)item.ToObject(type) : defaultValue != null ? defaultValue() : default;
        }

        protected virtual void SetProperty(object value, [CallerMemberName] string name = null)
        {
            Properties[name] = JToken.FromObject(value);
        }
    }
}


