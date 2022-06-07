using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using HD.Station.MediaAssets;
using System.Threading.Tasks;
using HD.Station.Contents;
using Microsoft.Extensions.Options;

namespace HD.Station.WebComponents.Upload
{
    public class UploadNameGeneratorByAsset : IUploadNameGenerator
    {
        string copyNumberPattern = @"\((?<cn>[0-9]+)\)[\s]*\.[\S]+$";
        AssetTypeManager _assetTypeManager { get; set; }
        IContentsManager _contentProvider { get; set; }
        IOptionsMonitor<NameOptions> _nameOptionsMonitor;
        NameOptions _nameOptions => _nameOptionsMonitor.CurrentValue;
        IOptionsSnapshot<AssetOptions> _assetOptions;
        Dictionary<Guid, string> _assetTypeFileNameTemplates = new Dictionary<Guid, string>
            {
                {Guid.Empty, "@Content_@AssetTypeName@Part@Ext"}
            };
        public UploadNameGeneratorByAsset(IAssetStore assetStore, IContentsManager contentProvider,
            IOptionsMonitor<NameOptions> nameOptionsMonitor,
            IOptionsSnapshot<AssetOptions> assetOptions,
            AssetTypeManager assetTypeManager)
        {
            _contentProvider = contentProvider;
            _assetTypeManager = assetTypeManager;
            _nameOptionsMonitor = nameOptionsMonitor;
            _assetOptions = assetOptions;
            if (_assetOptions.Value.AssetTypes.Raw != Guid.Empty)
            {
                _assetTypeFileNameTemplates.Add(_assetOptions.Value.AssetTypes.Raw, "@OriginalPath@OriginalName@Part@Ext");
            }
        }
        public async Task<string> GetAssetNameAsync(UploadingAsset uploadAsset, UploadSection section = null, int length = 200)
        {
            var fileName = _nameOptions.AssetNameBy == AssetNameBy.ClientFileName?
				uploadAsset.ClientFileName
				: await GetFilenameAsync(uploadAsset, section, length);
            return Path.GetFileNameWithoutExtension(fileName);
        }

        public async Task<string> GetDeDuplicatedFileNameAsync(UploadSection section, Func<string, bool> checkExists, int length = 200)
        {
            int triedCount = 0;
            await Task.Yield();
            var name = section.fileName; //  Path.GetFileName(section.fileName);

            while (checkExists.Invoke(name))
            {
                if(triedCount > 100)
                {
                    name = Path.GetFileNameWithoutExtension(name) + DateTime.Now.Ticks+"."+Path.GetExtension(name);
                    Debug("GetDeDuplicatedFileName", "triedCount > 100 "+name);
                }
                else
                {
                    name = GetNameAscendedCopyNumber(name, length);
                    Debug("GetDeDuplicatedFileName", "triedCount <= 100 " + name);
                }
            }
            return (name);
        }

        string GetNameAscendedCopyNumber(string name, int length)
        {
            var nameRegex = new Regex(copyNumberPattern, RegexOptions.IgnoreCase);
            Match match = nameRegex.Match(name);
            var directory = Path.GetDirectoryName(name);
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name);
            var extension = Path.GetExtension(name);

            int copyNumber = 0;

            if (match.Success)
            {
                var copyNumberString = match.Groups["cn"].Value;
                int.TryParse(copyNumberString, out copyNumber);
                fileNameWithoutExtension = fileNameWithoutExtension.Substring(0, fileNameWithoutExtension.LastIndexOf("("+copyNumber+")"));
            }
            copyNumber++;
            

            // calc length
            var additionNameLength = extension.Length + copyNumber.ToString().Length + 2;
            if (fileNameWithoutExtension.Length + additionNameLength > length)
            {
                var strLen = length - additionNameLength;
                strLen = strLen > 0 ? strLen : 0;
                fileNameWithoutExtension = fileNameWithoutExtension.Substring(0, strLen);
                Debug("GetNameAscendedCopyNumber", "SubString name");
            }
            directory = directory!=null && directory!=""? directory+"/":"";
            return $"{directory}{fileNameWithoutExtension}({copyNumber}){extension}";
        }

        public async Task<string> GetFilenameAsync(UploadingAsset uploadAsset, UploadSection section = null, int length = 200)
        {
            var partNumber = -1;
            var originPath = "";

            var (assetTypeState, assetType) = await _assetTypeManager.GetByIdAsync(uploadAsset.AssetTypeId);
            var assetTypeId = assetType?.Id??Guid.Empty;
            var assetTypeName = assetType?.Name;

            //if (assetTypeId == _assetOptions.Value.AssetTypes.Raw || assetTypeId == _assetOptions.Value.AssetTypes.Proxy) {
            //    var parentDir = new FileInfo(uploadAsset.ClientFileName).Directory?.Name;
            //    if (parentDir != null && P2Helper.DIR_NAMEs.Contains(parentDir.ToUpper()))
            //    {
            //        originPath = parentDir+"/";
            //    }
            //}

            if (section != null)
            {
                partNumber = section.index;
            }

            var partString = (partNumber >= 0 ? "_" + partNumber.ToString("D3") : ""); // len= 0 or 4

            var (state, content) = await _contentProvider.GetAsync(uploadAsset.ExternalId);
            var Programme = content?.Programme?.Code ?? "UnkownProgramme";
            var Code = content?.Code;
            var Content = content?.Name;

            var templates = (_nameOptions.NameTemplates?.Count ?? 0) > 0 ? _nameOptions.NameTemplates : _assetTypeFileNameTemplates;
            var template = templates.ContainsKey(assetTypeId) ? templates[assetTypeId] : templates.ContainsKey(Guid.Empty) ? templates[Guid.Empty] : _assetTypeFileNameTemplates[Guid.Empty];

            var Date = DateTimeOffset.Now;

            if (_nameOptions.DateBy == DateOption.BroadcastDate && content?.BroadcastDate != null)
            {
                Date = (DateTimeOffset)content.BroadcastDate;
            }
            else if (_nameOptions.DateBy == DateOption.CreatedDate && content?.CreatedDate != null)
            {
                Date = content.CreatedDate;
            }


            Dictionary<string, string> keyValues = new Dictionary<string, string>();
            keyValues.Add("@OriginalPath", originPath);
            keyValues.Add("@OriginalName", Path.GetFileNameWithoutExtension(uploadAsset.ClientFileName).ToValidFileName());
            keyValues.Add("@Ext", Path.GetExtension(uploadAsset.ClientFileName));
            keyValues.Add("@Part", partString);
            keyValues.Add("@AssetTypeName", assetTypeName?.ToValidFileName() ?? "");
            keyValues.Add("@Programme", Programme.ToValidFileName());
            keyValues.Add("@Code", Code?.ToValidFileName() ?? "UnknownCode");
            keyValues.Add("@Content", Content?.ToValidFileName() ?? Path.GetFileNameWithoutExtension(uploadAsset.ClientFileName));

            var fileName = template.Format(Date, keyValues);
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var additionNameLength = extension.Length;
            if (fileNameWithoutExtension.Length + additionNameLength > length)
            {
                var strLen = length - additionNameLength;
                strLen = strLen > 0 ? strLen : 0;
                fileNameWithoutExtension = fileNameWithoutExtension.Substring(0, strLen);
                var path = Path.GetDirectoryName(fileName);
                fileName = string.IsNullOrEmpty(path) ? $"{fileNameWithoutExtension}{extension}"
                    :$"{Path.GetDirectoryName(fileName)}/{fileNameWithoutExtension}{extension}";
            }
            return fileName;
        }

        void Debug(string context, string message)
        {
            Console.WriteLine(context + ": " + message);
        }
    }
}
