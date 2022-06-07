using HD.Station.MediaAssets;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Workflow.Extensions.Upload
{
	public class MimeTypeService
	{
		private readonly Dictionary<string, string> _dirByMimeType = new Dictionary<string, string>
		{
			{"application/msword", "DOC"}, // .doc
            {"application/vnd.ms-excel", "DOC" }, // .xls
            {"application/vnd.ms-powerpoint", "DOC" }, // .ppt
            {"application/vnd.oasis.opendocument.text", "DOC" }, // .odt
            {"application/vnd.openxmlformats-officedocument.presentationml.presentation", "DOC" }, // .pptx
            {"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "DOC"}, // .xlsx
            {"application/vnd.openxmlformats-officedocument.wordprocessingml.document", "DOC" }, // .docx
            {"application/xml", "XML"},
			{"application/pdf", "DOC" },
			{"application/mxf", "VIDEO" },
			{"text/xml", "XML"}
		};

		private readonly Dictionary<string, string> _dictMimeTypes = new Dictionary<string, string>
		{
			{".mxf", "application/mxf" },
		};
		FileExtensionContentTypeProvider _contentTypeProvider = new FileExtensionContentTypeProvider();
		public MimeTypeService()
		{
			foreach (var kvp in _dictMimeTypes)
			{
				if (!_contentTypeProvider.Mappings.ContainsKey(kvp.Key))
				{
					_contentTypeProvider.Mappings.Add(kvp.Key, kvp.Value);
				}
			}
		}

		public string GetDirectoryName(string fileName)
		{
			if (_contentTypeProvider.TryGetContentType(fileName, out var contentType))
			{
				if (_dirByMimeType.ContainsKey(contentType))
				{
					return _dirByMimeType[contentType];
				}
				if (contentType.StartsWith("audio", StringComparison.OrdinalIgnoreCase)) return "AUDIO";
				if (contentType.StartsWith("video", StringComparison.OrdinalIgnoreCase)) return "VIDEO";
				if (contentType.StartsWith("image", StringComparison.OrdinalIgnoreCase)) return "IMAGE";

			}
			return "";
		}

		public FileType GetFileType(string fileName)
		{
			var dir = GetDirectoryName(fileName);
			if(Enum.TryParse<FileType>(dir, out var type))
			{
				return type;
			}

			return FileType.Unknown;
		}
	}
}
