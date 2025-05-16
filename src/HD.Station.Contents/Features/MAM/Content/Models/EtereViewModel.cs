using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace HD.Station.Contents.Models
{
    // Lớp đại diện cho Edl (Scene)
    public class Edl
    {
        public long Markin { get; set; }
        public long Markout { get; set; }
        public string Description { get; set; }
    }

    public class MediaFile
    {
         public long MetaFileId { get; set; }
        public string FileName { get; set; }
        public string DeviceName { get; set; }
        public string CodecName { get; set; }
        public int CodecId { get; set; }
        public int DeviceId { get; set; }
    }

    // Lớp đại diện cho Content (Asset)
    public class ContentEtere
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NewType { get; set; }
        public long MarkIn { get; set; }
        public long MarkOut { get; set; }
        public long Duration { get; set; }

        [XmlArray("Edls")]
        [XmlArrayItem("Edl")]
        public List<Edl> Scenes { get; set; }

        [XmlArray("MediaFiles")]
        [XmlArrayItem("MediaFile")]
        public List<MediaFile> Assets { get; set; }
    }

    // Lớp đại diện cho HDExport
    [XmlRoot("HDExport")]
    public class HDExport
    {
        [XmlArray("Assets")]
        [XmlArrayItem("Asset")]
        public List<ContentEtere> Contents { get; set; }
    }
}
