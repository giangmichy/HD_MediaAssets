using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.MediaAssets;
using HD.Workflow.Data;


namespace HD.Station.Contents
{
    public class ContentOptions
    {
        public JobTemplates JobTemplates { get; set; }
        public Guid[] RTBIds { get; set; } = new Guid[] { };
        public bool IsDisabledDistributionDisplay { get; set; }
        public bool IsEnabledSensitiveSceneDetect { get; set; }

        public AssetTypes AssetTypes { get; set; } = new AssetTypes();
        public ContentTypes ContentTypes { get; set; } = new ContentTypes();

        public WorkflowOptions Workflow { get; set; } = new WorkflowOptions();

        public Guid MetadataId { get; set; }
        public bool UseFulltext { get; set; }
        public bool IsFulltextReversedColumnsSupported { get; set; }

        public UIOptions ContentUIOptions { get; set; } = new UIOptions();
       
        public SecurityOptions SecurityOptions { get; set; } = new SecurityOptions();

        public ContentClone ContentClone { get; set; } = new ContentClone();
        public ProgrammeOptions ProgrammeOptions { get; set; } = new ProgrammeOptions();

        public string DefaultMaterialStatus { get; set; } = "Request";
        public string CodeGeneratorSqlFunction { get; set; } = "FN_GenerateContentCodeByProgramme_v2";
        public bool AllowExportContentToExcel { get; set; }
        public bool AllowChangeWorkflow { get; set; }
        public bool AllowImportExcel { get; set; }
        public bool MetadataProfileSupport { get; set; }
        public bool EnabledDefaultFilterByCensorshipPermission { get; set; }
        public Guid[] ProductionAcceptActivityIds { get; set; } = new Guid[] { };
        public Guid[] ExpectedActivities { get; set; } = new Guid[] { };
        public Guid? DefaultReportTemplateId { get; set; }
        public bool ExportContentToExcelUseReportTemplate { get; set; }
        public bool IngestContentFunction { get; set; } = false;
        public UserLogOptions UserLogOptions { get; set; } = new UserLogOptions();
        public Guid[] ReportRunLogExcludeProgrammeIds { get; set; } = new Guid[] { Guid.Parse("ed3c9d34-bc94-446e-f720-08d9ad855cc7") };
        public Guid ContentRunLogTemplateId { get; set; } = Guid.Parse("24c313b3-5141-4d1c-472d-08dda4dc1888");
        public bool DisabledSelectProgrammeGroupInCreate { get; set; } // select channel -> select programme -> auto select programme group

        public Dictionary<string, Guid> MappingStorageEtere { get; set; }
        public Dictionary<string, Guid> MappingAssetTypeEtere { get; set; }
        public Guid EtereImportActivityId { get; set; } = Guid.Parse("4171543e-f36b-1410-818b-009c3de8f61f");
        public Guid EtereThubmnailActivityId { get; set; } = Guid.Parse("89877f27-55c5-e811-8486-00155d0a2e00");
        public Guid EtereSceneTypeId { get; set; } = Guid.Parse("264F99BF-4EA7-E811-8486-00155D0A2E00");
        public bool EnabledImportXml { get; set; } = false;

        public int ApprovalRequestTimeoutAfter { get; set; } = 0; // day
    }

    public class UIOptions
    {
        public bool UseUploadDropDownButton { get; set; }
        public ViewMode AssetDefaultViewMode { get; set; }
        public bool ContentLogModalView { get; set; } = false;
        public IDictionary<string, ContentColumnModel> ContentColumns { get; set; }
        public IDictionary<string, ContentColumnModel> ContainerColumns { get; set; }
        public IDictionary<string, ContentColumnModel> CollectionColumns { get; set; }
        public string[] MobileButtons { get; set; } = new string[] { "preview-btn" };
        public string[] MobileActivityStateIds { get; set; } = new string[] { };
        public ContentExcelTemplate ContentExcelTemplate { get; set; } = new ContentExcelTemplate();
        public string? KplusChannelDefault { get; set; } = null;
        public Guid[] AssetTypesDisplay { get; set; } = new Guid[] { };
        public bool AutoLoadPreview { get; set; } = false;
        public bool IsMobileEnabledBtn(string btnName) => MobileButtons?.Contains(btnName)??false;
        public string GetBtnClass(string btnName, bool isMobile) => (!isMobile || IsMobileEnabledBtn(btnName)) ? "" : "hidden";
        public bool ChangeWorkflowButton { get; set; } = false;
        public bool HideInActiveAsset { get; set; } = false;
        public bool IsAdvtoolEnabled { get; set; } = false;
        public bool IsMarkCut { get; set; } = false;
        public string? AdvtoolBaseUrl { get; set; }
        public string? JobViewBaseUrl { get; set; }
        public string? MobileCustomPlaceholder { get; set; } = "Search ...";
        public string? MobileCustomColumnName { get; set; } = "Name";
        public bool MobileCustomColumnFilter { get; set; } = false;
        public bool IsEnabledGridComment { get; set; } = false;
        public bool IsEnabledSwapCommentLayout { get; set; } = false;
    }

    public class ContentClone
    {
        public bool Enabled { get; set; }
        public string Prefix { get; set; }
        public Guid[] AssetTypeIds { get; set; }
        public string[] RemoveProperties { get; set; }
    }

    public class UserLogOptions
    {
        public Guid TemplateId { get; set; } = Guid.Parse("381edffd-c4e6-4f73-45ef-08dd60487ef2");
        public Guid BroadCastActivityId { get; set; }
        public Guid[] UploadActivityIds { get; set; } = new Guid[] { Guid.Parse("c23a669b-cfcd-e711-8460-00155d0a2e00") };
        public List<FilterCensor> FilterCensors { get; set; } = new List<FilterCensor>(); // intvalue min 4
    }

    public class FilterCensor
    {
        public int IntValue { get; set; }
        public Guid ActivityId { get; set; }
        public string Name { get; set; }
    }

    public class JobTemplates
    {
        public Guid[] ContentDeleteTemplateIds { get; set; }
        public Guid[] ContentContextMenuTemplateIds { get; set; }
        public Guid[] ContentArchiveTemplateIds { get; set; }
        public Guid[] ProgrammeArchiveTemplateIds { get; set; }
        public Guid? VODTemplateId { get; set; }
        public Guid? AVODTemplateId { get; set; }
        public Guid? CutFileCloneTemplateId { get; set; } = Guid.Parse("77d95aee-fb2a-f011-8593-0c42a12723cb");
    }

    public class AssetTypes : MediaAssets.AssetTypes
    {
        public Guid Docs { get; set; }
    }
    public class ContentTypes
    {
        public IDictionary<string, ContentTypeValueOption> DicValue { get; set; }
    }
    public class ContentTypeValueOption
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
    }
    public class WorkflowOptions
    {
        public Guid[] NewsCensorProviders { get; set; } = new Guid[] { };
        public Guid[] MediaCensorProviders { get; set; } = new Guid[] { };
        public Guid[] UploadProviders { get; set; } = new Guid[] { };
        public Activity[] UploadActivities { get; set; } = new Activity[] { };
        public string MediaCensorProvidersJoined => string.Join(",", MediaCensorProviders ?? new Guid[] { });
        public string UploadProvidersJoined => string.Join(",", MediaCensorProviders ?? new Guid[] { });
        public bool FilterGroup {  get; set; } = false;
    }

    public class SecurityOptions
    {
        public bool BypassContentWithoutOUId { get; set; } = true;
        public bool AllowDuplicateProgrammeName { get; set; } = false;
        public bool AllowDuplicateProgrammeCode { get; set; } = false;
        public string CheckDuplicateContentName { get; set; }
        public List<string> CheckDuplicateEditContentNameExclude { get; set; } = new List<string>();
        public int? CheckDuplicateContentNameDayAgo { get; set; }
        public bool CheckDuplicateWithRemovedContent { get; set; } = true;
    }

    public class ContentCreateOptions
    {
        public bool KeepCode { get; set; }
        public bool KeepCreateDate { get; set; }
        public bool RequestMaterial { get; set; }
    }

    public class ContentExcelTemplate
    {
        public ContentExcelComponentModel ParentOrganization { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel Organization { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel TimeAndUser { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel Filter { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel Pagination { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel ReportName { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel TableData { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel TableHeader { get; set; } = new ContentExcelComponentModel();
        public ContentExcelComponentModel Footer { get; set; } = new ContentExcelComponentModel();
        public string FileName { get; set; }
        public int[] PageSizes { get; set; }
    }
    public class ContentExcelComponentModel
    {
        public bool Show { get; set; }
        public string Text { get; set; }
        public int Height { get; set; } = 17;
        public int FontSize { get; set; } = 14;
        public string FontName { get; set; } = "Times New Roman";
        public string Background { get; set; }
        public string Color { get; set; }
        public bool Bold { get; set; }
        public bool Underline { get; set; }
        public bool Italic { get; set; }
        public string VerticalAlign { get; set; }
        public string TextAlign { get; set; }
    }
    public class ProgrammeOptions
    {
        public Guid[]? ProgrammePlanId { get; set; }
    }   
}
