using HD.Station.Contents;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.Security.Data;
using HD.Workflow.Extensions.Upload;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HD.Station.WebComponents.Upload
{
    public class UploadDirectoryGeneratorByAsset : IUploadDirectoryGenerator
    {
        AssetTypeManager _assetTypeManager;
        IContentsManager _contentManager;
        BinManager _binManager;
        ISecurityGroupStore<Groups, Users, Roles> _groupStore;
        UserManager<Users> _userManager;
        IOptionsMonitor<NameOptions> _nameOptionsMonitor;
        IOptionsSnapshot<AssetOptions> _assetOptions;
        NameOptions _nameOptions => _nameOptionsMonitor.CurrentValue;
        Dictionary<Guid, string> _assetTypeDirectoryTemplates = new Dictionary<Guid, string>
        {
            {Guid.Empty, "@AssetTypePath/@Programme/yyyy_MM/dd"},
        };
        MimeTypeService _mimeTypeService;
        ILogger _logger;
        public UploadDirectoryGeneratorByAsset(BinManager binManager,
            MimeTypeService mimeTypeService,
            IContentsManager contentManager,
            AssetTypeManager assetTypeManager,
            UserManager<Users> userManager,
            IOptionsMonitor<NameOptions> nameOptionsMonitor,
            IOptionsSnapshot<AssetOptions> assetOptions,
            IServiceProvider serviceProvider)
        {
            _mimeTypeService = mimeTypeService;
            _contentManager = contentManager;
            _binManager = binManager;
            _userManager = userManager;
            _assetTypeManager = assetTypeManager;
            _groupStore = serviceProvider.GetService<ISecurityGroupStore<Groups, Users, Roles>>();
            _nameOptionsMonitor = nameOptionsMonitor;
            _assetOptions = assetOptions;
            if (_assetOptions.Value.AssetTypes.Raw != Guid.Empty)
            {
                _assetTypeDirectoryTemplates.Add(_assetOptions.Value.AssetTypes.Raw, "@AssetTypePath/@OrgUnit/@Programme/@Bin");
            }
            _logger = serviceProvider.GetService<ILogger<UploadDirectoryGeneratorByAsset>>();
        }

        public async Task<string> GetDirectoryAsync(UploadingAsset uploadAsset, int length = 200)
        {
            var dir = Path.GetDirectoryName(uploadAsset.ClientFileName);
            var originPath = dir;
            if (uploadAsset.AssetTypeId == _assetOptions.Value.AssetTypes.Raw || uploadAsset.AssetTypeId == _assetOptions.Value.AssetTypes.Proxy)
            {
                var (isMatched, path) = P2Helper.IsMatchDir(uploadAsset.ClientFileName);
                if (isMatched)
                {
                    originPath = path.Trim('/') + "/";
                    if (_logger.IsEnabled(LogLevel.Debug))
                    {
                        _logger.LogDebug($"[RAW] P2 matched originPath {originPath} {uploadAsset.ClientFileName}");
                    }
                }
                else
                {
                    (isMatched, path) = XdcamExHelper.IsMatchDir(uploadAsset.ClientFileName);
                    if (isMatched)
                    {
                        originPath = path.Trim('/') + "/";
                        if (_logger.IsEnabled(LogLevel.Debug))
                        {
                            _logger.LogDebug($"[RAW] XDCam matched originPath {originPath} {uploadAsset.ClientFileName}");
                        }

                    }
                    else
                    {
                        // categoring directory by file type
                        var fileType = uploadAsset.FileType?.ToUpper();

                        if (_logger.IsEnabled(LogLevel.Debug))
                        {
                            _logger.LogDebug($"[RAW] fileType {fileType} {uploadAsset.ClientFileName}");
                        }

                        if (string.IsNullOrEmpty(fileType) || fileType == "UNKNOWN")
                        {
                            fileType = _mimeTypeService.GetDirectoryName(uploadAsset.ClientFileName);
                        }
                        if (!string.IsNullOrEmpty(fileType))
                        {
                            originPath = fileType.ToUpper().Trim('/') + "/"; ;
                            if (_logger.IsEnabled(LogLevel.Debug))
                            {
                                _logger.LogDebug($"[RAW] Default matched originPath {originPath} {uploadAsset.ClientFileName}");
                            }

                        }
                    }
                }
            }
            var (assetTypeState, assetType) = await _assetTypeManager.GetByIdAsync(uploadAsset.AssetTypeId);

            if (assetType != null)
            {
                var assetTypeId = assetType.Id;
                var AssetTypePath = assetType.DefaultPath ?? "";

                var (state, content) = await _contentManager.GetAsync(uploadAsset.ExternalId);
                var Programme = content?.Programme?.Code ?? "UnkownProgramme";
                var Code = content?.Code;

                var Date = DateTimeOffset.Now;

                if (_nameOptions.DateBy == DateOption.BroadcastDate && content?.BroadcastDate != null)
                {
                    Date = (DateTimeOffset)content.BroadcastDate;
                }
                else if (_nameOptions.DateBy == DateOption.CreatedDate && content?.CreatedDate != null)
                {
                    Date = content.CreatedDate;
                }

                var templates = (_nameOptions.DirectoryTemplates?.Count ?? 0) > 0 ? _nameOptions.DirectoryTemplates : _assetTypeDirectoryTemplates;
                var template = templates.ContainsKey(assetTypeId) ? templates[assetTypeId]
                    : templates.ContainsKey(Guid.Empty) ? templates[Guid.Empty] : _assetTypeDirectoryTemplates[Guid.Empty];

                Dictionary<string, string> keyValues = new Dictionary<string, string>();
                keyValues.Add("@OriginalPath", originPath);
                keyValues.Add("@OriginalName", Path.GetFileNameWithoutExtension(uploadAsset.ClientFileName).ToValidFileName());
                keyValues.Add("@AssetTypePath", AssetTypePath);
                keyValues.Add("@Programme", Programme.ToValidFileName().Trim('_'));
                keyValues.Add("@Code", Code?.ToValidFileName() ?? "UnknownCode");
                var OrgUnit = "UnknownOrgUnit";
                if (_groupStore != null && content?.CreatedUser != null)
                {

                    var user = await _userManager.FindByNameAsync(content.CreatedUser);
                    if (user != null)
                    {
                        var (groupState, orgUnit) = await _groupStore.GetMainGroupAsync(user);
                        if (groupState.Succeeded && orgUnit != null)
                            OrgUnit = orgUnit.NormalizedName;
                    }
                }
                keyValues.Add("@OrgUnit", OrgUnit.ToValidFileName());

                keyValues.Add("@Bin", "");
                if (uploadAsset.BinId != Guid.Empty)
                {
                    var (binState, bin) = await _binManager.GetFullPathAsync(uploadAsset.BinId);
                    if (binState.Succeeded && !string.IsNullOrEmpty(bin))
                    {
                        keyValues["@Bin"] = bin;
                    }
                }

                var trim = !template.StartsWith("/");
                var rs = template.Format(Date, keyValues);
                return trim ? rs.TrimStart('/') : rs;
            }

            return (dir);
        }
    }
}
