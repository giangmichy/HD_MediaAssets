using HD.Data;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.SqlServer;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Workflow.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.Data
{
    public partial class ContentsDbContext : DbContextBase
    {
        IOptionsSnapshot<StoreOptions> _optionsSnapshot;
        IOptions<HumanResourceOptions> _hrOptions;
        public string AssetSchema => _optionsSnapshot.Value?.Schema ?? "MediaAssets";
        public string GroupSchema => _hrOptions.Value.GroupSchema;
        public ContentsDbContext(IServiceProvider serviceProvider, IOptionsSnapshot<StoreOptions> snapshot, DbContextOptions<ContentsDbContext> options, IOptions<HumanResourceOptions> hrOptions) : base(serviceProvider, options)
        {
            _optionsSnapshot = snapshot;
            _hrOptions = hrOptions;
        }
        public virtual DbSet<Channel> Channels { get; set; }
        public virtual DbSet<Content> Contents { get; set; }
        public virtual DbSet<FtsResult> FtsResults { get; set; }
        public virtual DbSet<OTT> OTTs { get; set; }
        public virtual DbSet<ContentEpisode> ContentEpisodes { get; set; }
        public virtual DbSet<ContentType> ContentTypes { get; set; }
        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<Subject> Subjects { get; set; }
        public virtual DbSet<ContentSubject> ContentSubjects { get; set; }
        public virtual DbSet<TargetAudience> TargetAudiences { get; set; }
        public virtual DbSet<Programme> Programmes { get; set; }
        public virtual DbSet<ProgrammeChannel> ProgrammeChannels { get; set; }
        public virtual DbSet<ProgrammeGenre> ProgrammeGenres { get; set; }
        public virtual DbSet<ProgrammeWorkflow> ProgrammeWorkflows { get; set; }
        public virtual DbSet<ContentOrganizationalUnit> ContentOrganizationalUnits { get; set; }
        //public virtual DbSet<ContentProductionAccept> ContentProductionAccepts {get; set;}
        public virtual DbSet<ContentDeleted> ContentDeleteds { get; set; }
        public virtual DbSet<AssetDeleted> AssetDeleteds { get; set; }
        public virtual DbSet<ContentLog> ContentLogs { get; set; }

        public virtual DbSet<ContentApproval> ContentApprovals { get; set; }
        public virtual DbSet<ProgrammeGroup> ProgrammeGroups { get; set; }
        public virtual DbSet<Agency> Agencies { get; set; }
        public virtual DbSet<AccountInfo> AccoutInfos { get; set; }
        public virtual DbSet<ContentChannel> ContentChannels { get; set; }


        protected override void OnModelCreatingImpl(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Channel>(entity =>
            {
                entity.ToTable("Channel", "MediaAssets");

                entity.HasIndex(e => e.Code)
                    .HasDatabaseName("UIX_Channel_Code")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasColumnType("MediaAssets.ContentCodeComponent");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Disabled);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(a => a.Agency)
                .WithMany()
                .HasForeignKey(a => a.AgencyId);

            });

            modelBuilder.Entity<Content>(entity =>
            {
                entity.ToTable("Content", "MediaAssets");
                entity.ToTable(tb => tb.HasTrigger("Content_Deleted"));
                entity.ToTable(tb => tb.HasTrigger("Content_Inserted"));
                entity.ToTable(tb => tb.HasTrigger("Tg_ContentSyncOnAir"));
                entity.ToTable(tb => tb.HasTrigger("Content_Update"));
                //entity.HasIndex(e => e.ProgrammeId)
                //    .HasName("IX_Content_ProgrammeId");

                entity.HasIndex(e => e.Status)
                    .HasDatabaseName("IX_Content_Status");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Archived);

                entity.Property(e => e.Code).HasMaxLength(256)
                    .HasColumnType("MediaAssets.ContentCode");

                entity.Property(e => e.Description).HasColumnType("LongDescription");

                entity.Property(e => e.SerializedProperties)
                    .HasColumnType("nvarchar(MAX)")
                    .HasDefaultValueSql("{}");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

                entity.Property(e => e.Status).HasColumnType("MediaAssets.MediaStatus");

                entity.HasOne(d => d.ContentType)
                    .WithMany(p => p.Contents)
                    .HasForeignKey(d => d.ContentTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Content_ContentType");

                entity.HasOne(d => d.Programme)
                    .WithMany(p => p.Content)
                    .HasForeignKey(d => d.ProgrammeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Content_Programme");

                entity.HasOne(c => c.OTT)
                .WithOne()
                .HasForeignKey<OTT>(e => e.Id);

                entity.HasOne(c => c.Episode)
                .WithOne(e => e.Content)
                .HasForeignKey<ContentEpisode>(e => e.Id);

                entity.HasMany(c => c.ContentChannels)
                .WithOne()
                .HasForeignKey(c => c.ContentId);
            });
            modelBuilder
              .Entity<FtsResult>()
              .HasNoKey()
              .ToView(null);
            //OTT 
            modelBuilder.Entity<OTT>(entity =>
            {
                entity.ToTable("OTT", "MediaAssets");

                entity.ToTable(tb => tb.HasTrigger("Tg_OTT_Update"));


                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.StartDate)
                    .HasColumnType("datetimeoffset");

                entity.Property(e => e.EndDate)
                    .HasColumnType("datetimeoffset");

                entity.Property(e => e.RunsCount)
                    .IsRequired()
                    .HasColumnType("int");

                entity.Property(e => e.Enabled)
                    .IsRequired();

            });
            //ContentEpisode
            modelBuilder.Entity<ContentEpisode>(entity =>
            {
                entity.ToTable("ContentEpisode", "MediaAssets");

                entity.ToTable(tb => tb.HasTrigger("Tg_ContentEpisodeSyncVod"));
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.ContentSeriesId)
                    //.IsRequired()
                    .HasColumnType("uniqueidentifier");

                entity.Property(e => e.EpisodeNumber)
                    .IsRequired()
                    .HasColumnType("int");

                entity.Property(e => e.RunsCount)
                    .IsRequired()
                    .HasColumnType("int");

                entity.Property(e => e.TitleEN)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.TitleVI)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.SubtitleEN)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.SubtitleVI)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.SummaryEN)
                    .HasColumnType("ShortDescription");
                entity.Property(e => e.SummaryVI)
                    .HasColumnType("ShortDescription");
                entity.Property(e => e.ShortSummaryEN)
                    .HasColumnType("ShortDescription");
                entity.Property(e => e.ShortSummaryVI)
                    .HasColumnType("ShortDescription");
                entity.Property(e => e.Director)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.Cast)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.ScriptWriter)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.Camera)
                    .HasColumnType("nvarchar(256)");
                entity.Property(e => e.YearProduction)
                    .HasColumnType("int");

                entity.Property(e => e.SerializedProperties)
                    .HasColumnType("nvarchar(MAX)")
                    .HasDefaultValueSql("{}");

            });
            modelBuilder.Entity<ContentType>(entity =>
            {
                entity.ToTable("ContentType", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");
            });
            modelBuilder.Entity<ContentGenre>(entity =>
            {
                entity.ToTable("ContentGenre", "MediaAssets");

                entity.HasIndex(e => e.ContentId)
                    .HasDatabaseName("IX_ContentGenre_ContentId");

                entity.HasIndex(e => e.GenreId)
                    .HasDatabaseName("IX_ContentGenre_GenreId");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<ContentSubject>(entity =>
            {
                entity.ToTable("ContentSubject", "MediaAssets");

                entity.HasIndex(e => e.ContentId)
                    .HasDatabaseName("IX_ContentSubject_ContentId");

                entity.HasIndex(e => e.SubjectId)
                    .HasDatabaseName("IX_ContentSubject_SubjectId");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                //remove include Content in ContentSubject store
                //entity.HasOne(d => d.Content)
                //    .WithMany(p => p.ContentSubjects)
                //    .HasForeignKey(d => d.ContentId)
                //    .OnDelete(DeleteBehavior.Cascade)
                //    .HasConstraintName("FK_ContentSubject_Content");

                //entity.HasOne(d => d.Subject)
                //    .WithMany(p => p.ContentSubjects)
                //    .HasForeignKey(d => d.SubjectId)
                //    .OnDelete(DeleteBehavior.Restrict)
                //    .HasConstraintName("FK_ContentSubject_Subject");
            });

            //modelBuilder.Entity<ContentTargetAudienceEntity>(entity => {
            //    entity.ToTable("ContentTargetAudience", "MediaAssets");

            //    entity.HasIndex(e => e.ContentId)
            //        .HasName("IX_ContentTargetAudience_ContentId");

            //    entity.HasIndex(e => e.TargetAudienceId)
            //        .HasName("IX_ContentTargetAudience_TargetAudienceId");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            //    entity.HasOne(d => d.Content)
            //        .WithMany(p => p.ContentTargetAudience)
            //        .HasForeignKey(d => d.ContentId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_ContentTargetAudience_Content");

            //    entity.HasOne(d => d.TargetAudience)
            //        .WithMany(p => p.ContentTargetAudience)
            //        .HasForeignKey(d => d.TargetAudienceId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_ContentTargetAudience_TargetAudience");
            //});

            modelBuilder.Entity<ContentHasTags>(entity =>
            {
                entity.ToTable("ContentHasTags", "MediaAssets");
                entity.HasKey(e => new { e.ContentId, e.TagId });
                entity.Property(e => e.ContentId).IsRequired();
                entity.Property(e => e.TagId).IsRequired();
                entity.HasOne(e => e.Content).WithMany()
                      .HasForeignKey(e => e.ContentId);
                entity.HasOne(e => e.HashTag).WithMany()
                      .HasForeignKey(e => e.TagId);
            });
            modelBuilder.Entity<ContentHasTags>(entity =>
            {
                entity.ToTable(nameof(ContentHasTags), "MediaAssets");
                //entity.ToTable(tb => tb.HasTrigger("Tg_AssetDurationChanged"));
                entity.HasKey(at => new { at.ContentId, at.TagId });
                entity.HasOne(at => at.Content)
                .WithMany(t => t.ContentHasTags)
                .HasForeignKey(t => t.ContentId);
            });

            modelBuilder.Entity<HashTag>(entity =>
            {
                entity.ToTable(nameof(HashTag), "MediaAssets");
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.ToTable("Genre", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Disabled);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

            });

            modelBuilder.Entity<Programme>(entity =>
            {
                entity.ToTable("Programme", "MediaAssets");

                entity.ToTable(tb => tb.HasTrigger("Tg_ProgrammeSyncOnAir"));

                entity.HasIndex(e => e.Code)
                    .HasDatabaseName("UIX_Programme_Code")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasColumnType("MediaAssets.ContentCodeComponent");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Disabled);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();
                //entity.OwnsOne(o => o.Audit, ai => {
                //    ai.Property<Guid>("ProgrammeId").HasColumnName("Id").HasDefaultValueSql("newsequentialid()");
                //    ai.Property(p => p.CreatedDate).HasColumnName("CreatedDate");
                //    ai.Property(p => p.ModifiedDate).HasColumnName("ModifiedDate");
                //});

            });

            modelBuilder.Entity<ProgrammeChannel>(entity =>
            {
                entity.ToTable("ProgrammeChannel", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.HasOne(d => d.Channel)
                    .WithMany(p => p.ProgrammeChannels)
                    .HasForeignKey(d => d.ChannelId)
                    .HasConstraintName("FK_ProgrammeChannel_Channel");

                entity.HasOne(d => d.Programme)
                    .WithMany(p => p.ProgrammeChannels)
                    .HasForeignKey(d => d.ProgrammeId)
                    .HasConstraintName("FK_ProgrammeChannel_Programme");
            });
            modelBuilder.Entity<ProgrammeGenre>(entity =>
            {
                entity.ToTable("ProgrammeGenre", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.HasOne(d => d.Genre)
                    .WithMany(p => p.ProgrammeGenres)
                    .HasForeignKey(d => d.GenreId)
                    .HasConstraintName("FK_ProgrammeGenre_Genre");

                entity.HasOne(d => d.Programme)
                    .WithMany(p => p.ProgrammeGenres)
                    .HasForeignKey(d => d.ProgrammeId)
                    .HasConstraintName("FK_ProgrammeGenre_Programme");
            });

            modelBuilder.Entity<ProgrammeWorkflow>(entity =>
            {
                entity.ToTable("ProgrammeWorkflow", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.HasOne(d => d.Programme)
                    .WithMany(p => p.ProgrammeWorkflows)
                    .HasForeignKey(d => d.ProgrammeId)
                    .HasConstraintName("FK_ProgrammeWorkflow_Programme");
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subject", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Disabled);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();
            });

            modelBuilder.Entity<TargetAudience>(entity =>
            {
                entity.ToTable("TargetAudience", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Disabled);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();
            });

            //modelBuilder.Entity<ContentProductionAccept>()
            //    .HasOne(ca => ca.Content)
            //    .WithOne(c => c.ContentProductionAccept)
            //    .HasPrincipalKey<Content>(c => c.Id)
            //    .HasForeignKey<ContentProductionAccept>(ca => ca.Id);

            modelBuilder.Entity<ApprovalLevel>(entity =>
            {

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<ApprovalType>(entity =>
            {

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<ApprovalState>(entity =>
            {

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<Request>(entity =>
            {

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<ContentApproval>(entity =>
            {
                entity.ToTable(tb => tb.HasTrigger("Tg_ContentApprovalUpdated"));
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<ContentApprovalState>(entity =>
            {

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });

            modelBuilder.Entity<Asset>(entity =>
            {
                entity.ToTable(nameof(Asset), AssetSchema);
                entity.ToTable(tb => tb.HasTrigger("Tg_AssetInsert"));
                entity.ToTable(tb => tb.HasTrigger("Tg_AssetStatusChanged"));

                entity.HasOne(d => d.AssetType);

                entity.HasOne(d => d.MediaAsset)
                    .WithOne(p => p.Asset)
                    .HasForeignKey<MediaAsset>(d => d.AssetId).HasPrincipalKey<Asset>(a => a.Id);

                entity.HasOne(d => d.MimeTypeNavigation);
            });
            modelBuilder.Entity<ContentActiveAsset>(entity =>
            {
                entity.ToTable(nameof(ContentActiveAsset), AssetSchema);
                entity.ToTable(tb => tb.HasTrigger("Tg_AssetActivated"));
            });

            modelBuilder.Entity<ContentOrganizationalUnit>(entity =>
            {
                entity.ToTable(nameof(ContentOrganizationalUnit), AssetSchema);
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");
                //entity.HasOne(d => d.Content)
                //.WithMany(p => p.ContentOrganizationalUnits)
                //.HasForeignKey(d => d.ContentId)
                //.OnDelete(DeleteBehavior.Cascade)
                ;
            });

            modelBuilder.Entity<MediaAssetTags>(entity =>
            {
                entity.ToTable(nameof(MediaAssetTags), AssetSchema);
                entity.HasKey(at => new { at.AssetId, at.TagId });
            });

            modelBuilder.Entity<MimeType>(entity =>
            {
                entity.HasKey(e => e.InternetMediaType)
                    .HasName("PK_MimeType");
                entity.ToTable("MimeType", AssetSchema);
            });

            modelBuilder.Entity<Activity>();
            modelBuilder.Entity<ActivityRunningModel>();
            modelBuilder.Entity<ActivityRunningState>();
            modelBuilder.Entity<Groups>(entity =>
            {
                entity.ToTable(tb => tb.HasTrigger("Tg_Groups_Insert"));
                entity.ToTable(tb => tb.HasTrigger("Tg_Groups_Update"));
                entity.ToTable(nameof(Groups), GroupSchema);
            });


            //log
            modelBuilder.Entity<AssetDownload>(entity =>
            {
                entity.ToTable(nameof(AssetDownload), AssetSchema);
            });

            modelBuilder.Entity<ContentRunLogs>(entity =>
            {
                entity.ToTable(nameof(ContentRunLogs), AssetSchema);
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");
            });
            modelBuilder.Entity<ContentDeleted>(entity =>
            {
                entity.ToTable(nameof(ContentDeleted), AssetSchema);
            });
            modelBuilder.Entity<AssetDeleted>(entity =>
            {
                entity.ToTable(nameof(AssetDeleted), AssetSchema);
            });

            modelBuilder.Entity<ContentLog>(entity =>
            {
                entity.ToTable(nameof(ContentLog), AssetSchema);
            });

            modelBuilder.Entity<ProgrammeGroup>(entity =>
            {
                entity.ToTable(nameof(ProgrammeGroup), AssetSchema);
                entity.ToTable(tb => tb.HasTrigger("Tg_ProgrammeGroupSyncVod_Delete"));
            });
            modelBuilder.Entity<Agency>(entity =>
            {
                entity.ToTable(nameof(Agency), AssetSchema);
            });
            modelBuilder.Entity<AccountInfo>(entity =>
            {
                entity.ToTable(nameof(AccountInfo), AssetSchema);
            });
            modelBuilder.Entity<ContentChannel>(entity =>
            {
                entity.ToTable(nameof(ContentChannel), AssetSchema);
            });

            modelBuilder.HasDbFunction(() => ContentDbFunctions.JsonValue(default(string), default(string)));
            modelBuilder.HasDbFunction(() => ContentDbFunctions.IsJson(default(string)));
            modelBuilder
                .HasDbFunction(typeof(ContentDbFunctions).GetMethod(nameof(ContentDbFunctions.JsonDeepFilter)))
                .HasName("FN_Content_JsonDeepFilter")
                .HasSchema("MediaAssets")
                ;
        }


    }
}
