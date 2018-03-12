using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using HD.TVAD.ApplicationCore.Entities;
using HD.TVAD.ApplicationCore.Entities.MediaAsset;
using HD.TVAD.ApplicationCore.Entities.Security;
using HD.TVAD.ApplicationCore.Entities.Storage;
using HD.TVAD.ApplicationCore.Entities.UI;

namespace HD.TVAD.Infrastructure.Data
{
    public partial class HDAdDbContext : DbContext, IDataContext
	{		
		public virtual DbSet<ApplicationCore.Entities.MediaAsset.AccessZone> AccessZones { get; set; }        
		public virtual DbSet<Areas> Areas { get; set; }        
        public virtual DbSet<AssetDocumentFile> AssetDocumentFiles { get; set; }
        public virtual DbSet<AssetDocumentLink> AssetDocumentLinks { get; set; }
        public virtual DbSet<ContentDocument> ContentDocuments { get; set; }
        public virtual DbSet<AssetLocator> AssetLocator { get; set; }        
        public virtual DbSet<AssetType> AssetType { get; set; }
        public virtual DbSet<ContentType> AssetTypes { get; set; }
        public virtual DbSet<Content> Assets { get; set; }
        public virtual DbSet<Asset> Asset { get; set; }        
        public virtual DbSet<Database> Databases { get; set; }        
        public virtual DbSet<DocumentType> DocumentTypes { get; set; }
        public virtual DbSet<FileContent> FileContents { get; set; }
        public virtual DbSet<FileDetailLocation> FileDetailLocations { get; set; }
        public virtual DbSet<FileDetail> FileDetails { get; set; }
        public virtual DbSet<FileInStorage> FileInStorages { get; set; }
        public virtual DbSet<FileType> FileTypes { get; set; }
        public virtual DbSet<File> Files { get; set; }
        public virtual DbSet<Group_Permission> GroupPermissions { get; set; }
        public virtual DbSet<Group_User> GroupUsers { get; set; }
		public virtual DbSet<Group> Groups { get; set; }
        public virtual DbSet<LocationAccessZone> LocationAccessZones { get; set; }
        public virtual DbSet<LocationAccessZoneUri> LocationAccessZoneUris { get; set; }
        public virtual DbSet<Location> Locations { get; set; }
        public virtual DbSet<MediaAsset> MediaAssets { get; set; }
        public virtual DbSet<MimeType> MimeTypes { get; set; }
        public virtual DbSet<Menu_Permission> Menu_Permissions { get; set; }
        public virtual DbSet<Menu> Menus { get; set; }
        public virtual DbSet<Origin> Origins { get; set; }
        public virtual DbSet<PermissionRequest> PermissionRequests { get; set; }
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<Producer> Producers { get; set; }
        public virtual DbSet<ProductGroupDocumentRequest> ProductGroupDocumentRequests { get; set; }
        public virtual DbSet<ProductGroup> ProductGroups { get; set; }
        public virtual DbSet<Register> Registers { get; set; }
        public virtual DbSet<SceneFile> SceneFiles { get; set; }
        public virtual DbSet<ApplicationCore.Entities.Scene> Scenes { get; set; }
        public virtual DbSet<ApplicationCore.Entities.MediaAsset.Scene> Scene { get; set; }
        public virtual DbSet<ApplicationCore.Entities.Storage.Storage> Storages { get; set; }
        public virtual DbSet<ApplicationCore.Entities.MediaAsset.Storage> Storage { get; set; }
        public virtual DbSet<StorageLocation> StorageLocation { get; set; }
        public virtual DbSet<StorageLocationAccess> StorageLocationAccess { get; set; }
        public virtual DbSet<StorageLocationAccessZone> StorageLocationAccessZone { get; set; }
        public virtual DbSet<StorageLocationAccessType> StorageLocationAccessType { get; set; }
        public virtual DbSet<User_Permission> UserPermissions { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<ApplicationCore.Entities.Version> Versions { get; set; }

        public virtual DbSet<FileExtension> FileExtensions { get; set; }

        public virtual DbSet<FileTypeExtension> FileTypeExtensions { get; set; }


        public HDAdDbContext(DbContextOptions<HDAdDbContext> options)
			: base(options)
		{

		}
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            #warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
        //    optionsBuilder.UseSqlServer(@"Data Source=hdstation.ddns.net,1433;Initial Catalog=HDAdv2017;Persist Security Info=True;User ID=sa;Password=Hd123456!DB;MultipleActiveResultSets=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Asset>(entity =>
            {
                entity.ToTable("Asset", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.FileName).HasColumnType("FileName");

                entity.Property(e => e.MimeType).HasColumnType("Name");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.OriginFileName).HasColumnType("FileName");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(d => d.AssetType)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.AssetTypeId)
                    .HasConstraintName("FK_Asset_AssetType");

                entity.HasOne(d => d.MediaAsset)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.MediaAssetId)
                    .HasConstraintName("FK_Asset_MediaAsset");

                entity.HasOne(d => d.MimeTypeObj)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.MimeType)
                    .HasConstraintName("FK_Asset_MineType");
            });
            modelBuilder.Entity<AssetLocator>(entity =>
            {
                entity.ToTable("AssetLocator", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.ContainerMimeType)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Path)
                    .IsRequired()
                    .HasColumnType("FileName");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.AssetLocators)
                    .HasForeignKey(d => d.AssetId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_Asset");

                entity.HasOne(d => d.MimeType)
                    .WithMany(p => p.AssetLocators)
                    .HasForeignKey(d => d.ContainerMimeType)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_MineType");

                entity.HasOne(d => d.StorageLocation)
                    .WithMany(p => p.AssetLocators)
                    .HasForeignKey(d => d.StorageLocationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_StorageLocation");
            });
            
            modelBuilder.Entity<ApplicationCore.Entities.MediaAsset.AccessZone>(entity =>
            {
                entity.ToTable("AccessZone", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()"); ;

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);
            });           

            modelBuilder.Entity<Areas>(entity =>
            {
                entity.ToTable("Areas", "Asset");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Index).HasDefaultValueSql("99");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);
            });


            modelBuilder.Entity<AssetDocumentFile>(entity =>
            {
                entity.ToTable("AssetDocumentFiles", "Storage");

                entity.HasIndex(e => new { e.DocumentId, e.Name })
                    .HasName("IX_AssetDocumentFiles")
                    .IsUnique();

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.HasOne(d => d.Document)
                    .WithMany(p => p.AssetDocumentFiles)
                    .HasForeignKey(d => d.DocumentId)
                    .HasConstraintName("FK_AssetDocumentFiles_AssetDocuments");

                entity.HasOne(d => d.File)
                    .WithMany(p => p.AssetDocumentFiles)
                    .HasForeignKey(d => d.FileId)
                    .HasConstraintName("FK_AssetDocumentFiles_Files");
            });

            modelBuilder.Entity<AssetDocumentLink>(entity =>
            {
                entity.HasKey(e => new { e.OriginDocumentId, e.DocumentId })
                    .HasName("PK_AssetDocumentLinks");

                entity.ToTable("AssetDocumentLinks", "Document");

                entity.HasOne(d => d.Document)
                    .WithMany(p => p.AssetDocumentLinksDocument)
                    .HasForeignKey(d => d.DocumentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetDocumentLinks_AssetDocuments1");

                entity.HasOne(d => d.OriginDocument)
                    .WithMany(p => p.AssetDocumentLinksOriginDocument)
                    .HasForeignKey(d => d.OriginDocumentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetDocumentLinks_AssetDocuments");
            });

            modelBuilder.Entity<ContentDocument>(entity =>
            {
                entity.ToTable("ContentDocuments", "Document");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.HasOne(d => d.Content)
                    .WithMany(p => p.AssetDocuments)
                    .HasForeignKey(d => d.ContentId)
                    .HasConstraintName("FK_AssetDocuments_Assets");

                entity.HasOne(d => d.Type)
                    .WithMany(p => p.AssetDocuments)
                    .HasForeignKey(d => d.TypeId)
                    .HasConstraintName("FK_AssetDocuments_Types");
                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.ContentDocuments)
                    .HasForeignKey(d => d.AssetId)
                    .HasConstraintName("FK_ContentDocuments_Asset");
            });

            modelBuilder.Entity<AssetType>(entity =>
            {
                entity.ToTable("AssetType", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.DefaultPath).HasColumnType("FileName");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Editable)
                    .HasColumnType("Flag")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Revision)
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();
            });
            modelBuilder.Entity<ContentType>(entity =>
            {
                entity.ToTable("ContentTypes", "Asset");

                entity.HasIndex(e => e.Name)
                    .HasName("IX_Types")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Index).HasDefaultValueSql("99");

                entity.Property(e => e.IsBroadcast).HasDefaultValueSql("1");

                entity.Property(e => e.IsIndexing).HasDefaultValueSql("1");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);
                entity.HasOne(d => d.FileType)
                    .WithMany(p => p.AssetTypes)
                    .HasForeignKey(d => d.FileTypeId)
                    .HasConstraintName("FK_AssetTypes_FileTypes");
            });

            modelBuilder.Entity<Content>(entity =>
            {
                entity.ToTable("Content", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.ApproveEndDate).HasColumnType("date");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("getdate()");

                entity.Property(e => e.ProductName).IsRequired();
                
                entity.HasOne(d => d.LastProductModelNavigation)
                    .WithMany(p => p.InverseLastProductModelNavigation)
                    .HasForeignKey(d => d.LastProductModel)
                    .HasConstraintName("FK_Assets_Assets");

                entity.HasOne(d => d.Producer)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.ProducerId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_Assets_Producers");

                entity.HasOne(d => d.ProductGroup)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.ProductGroupId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_Assets_ProductGroups");

                entity.HasOne(d => d.Register)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.RegisterId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_Assets_Registers");

                entity.HasOne(d => d.Type)
                    .WithMany(p => p.Assets)
                    .HasForeignKey(d => d.TypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Assets_Types");                
            });            

            modelBuilder.Entity<Database>(entity =>
            {
                entity.ToTable("Databases", "System");

                entity.HasIndex(e => e.Name)
                    .HasName("IX_Databases")
                    .IsUnique();

                entity.HasIndex(e => e.StartDate)
                    .HasName("IX_Databases_1")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.StartDate)
                    .HasColumnType("date")
                    .HasDefaultValueSql("getdate()");
            });
           
            modelBuilder.Entity<DocumentType>(entity =>
            {
                entity.ToTable("DocumentTypes", "Document");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_Types_Types");
            });

            modelBuilder.Entity<FileContent>(entity =>
            {
                entity.ToTable("FileContents", "Storage");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Content).IsRequired();

                entity.HasOne(d => d.IdNavigation)
                    .WithOne(p => p.FileContents)
                    .HasForeignKey<FileContent>(d => d.Id)
                    .HasConstraintName("FK_FileContents_Files");
            });

            modelBuilder.Entity<FileDetailLocation>(entity =>
            {
                entity.ToTable("FileDetailLocations", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.FileName).IsRequired();

                entity.HasOne(d => d.FileDetail)
                    .WithMany(p => p.FileDetailLocations)
                    .HasForeignKey(d => d.FileDetailId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_FileDetailLocations_FileDetails");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.FileDetailLocations)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_FileDetailLocations_Locations");
            });

            modelBuilder.Entity<FileDetail>(entity =>
            {
                entity.ToTable("FileDetails", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.HasOne(d => d.File)
                    .WithMany(p => p.FileDetails)
                    .HasForeignKey(d => d.FileId)
                    .HasConstraintName("FK_FileDetails_FileInStorages");
            });

            modelBuilder.Entity<FileInStorage>(entity =>
            {
                entity.ToTable("FileInStorages", "Storage");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.HasOne(d => d.IdNavigation)
                    .WithOne(p => p.FileInStorages)
                    .HasForeignKey<FileInStorage>(d => d.Id)
                    .HasConstraintName("FK_FileInStorages_Files");
            });

            modelBuilder.Entity<FileType>(entity =>
            {
                entity.ToTable("FileTypes", "Storage");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);
            });

            modelBuilder.Entity<File>(entity =>
            {
                entity.ToTable("Files", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("getdate()");

                entity.HasOne(d => d.FileType)
                    .WithMany(p => p.Files)
                    .HasForeignKey(d => d.FileTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Files_FileTypes");
            });

            modelBuilder.Entity<Group_Permission>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.PermissionId })
                    .HasName("PK_Group_Permissions");

                //entity.ToTable("Group_Permissions", "Security");

                //entity.HasOne(d => d.Group)
                //    .WithMany(p => p.GroupPermissions)
                //    .HasForeignKey(d => d.GroupId)
                //    .HasConstraintName("FK_Group_Permissions_Groups");

                //entity.HasOne(d => d.Permission)
                //    .WithMany(p => p.GroupPermissions)
                //    .HasForeignKey(d => d.PermissionId)
                //    .HasConstraintName("FK_Group_Permissions_Permissions");
            });

            modelBuilder.Entity<Group_User>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.UserId })
                    .HasName("PK_UserGroup_Users");

                //entity.ToTable("Group_Users", "Security");

                //entity.HasOne(d => d.Group)
                //    .WithMany(p => p.GroupUsers)
                //    .HasForeignKey(d => d.GroupId)
                //    .HasConstraintName("FK_Group_Users_Groups");

                //entity.HasOne(d => d.User)
                //    .WithMany(p => p.GroupUsers)
                //    .HasForeignKey(d => d.UserId)
                //    .HasConstraintName("FK_Group_Users_Users");
            });

            //modelBuilder.Entity<Group>(entity =>
            //{
            //    entity.ToTable("Groups", "Security");

            //    entity.HasIndex(e => e.Name)
            //        .HasName("GroupNameIndex");

            //    entity.HasIndex(e => new { e.Name, e.ParentId })
            //        .HasName("Group_ParentAndGroupNameUnique")
            //        .IsUnique();

            //    entity.Property(e => e.Id).HasDefaultValueSql("newid()");

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasMaxLength(256);

            //    entity.Property(e => e.ParentId).IsRequired();

            //    entity.HasOne(d => d.Parent)
            //        .WithMany(p => p.Childrens)
            //        .HasForeignKey(d => d.ParentId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_Groups_Groups");
            //});

            modelBuilder.Entity<LocationAccessZone>(entity =>
            {
                entity.ToTable("LocationAccessZones", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.HasOne(d => d.AccessZone)
                    .WithMany(p => p.LocationAccessZones)
                    .HasForeignKey(d => d.AccessZoneId)
                    .HasConstraintName("FK_LocationAccessZones_AccessZones");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.LocationAccessZones)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_LocationAccessZones_Locations");
            });
            modelBuilder.Entity<LocationAccessZoneUri>(entity =>
            {
                entity.ToTable("LocationAccessZoneUris", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.HasOne(d => d.LocationAccessZone)
                    .WithMany(p => p.LocationAccessZoneUri)
                    .HasForeignKey(d => d.LocationAccessZoneId)
                    .HasConstraintName("FK_LocationAccessZoneUris_AccessZones");

                entity.HasOne(d => d.UriType)
                    .WithMany(p => p.LocationAccessZoneUri)
                    .HasForeignKey(d => d.UriTypeId)
                    .HasConstraintName("FK_LocationAccessZoneUris_Locations");
            });
            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Locations", "Storage");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.CanUpload).HasDefaultValueSql("0");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.HasOne(d => d.FileType)
                    .WithMany(p => p.Locations)
                    .HasForeignKey(d => d.FileTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Locations_FileTypes");

                entity.HasOne(d => d.Storage)
                    .WithMany(p => p.Locations)
                    .HasForeignKey(d => d.StorageId)
                    .HasConstraintName("FK_Locations_Storages");
            });
            modelBuilder.Entity<MediaAsset>(entity =>
            {
                entity.ToTable("MediaAsset", "MediaAssets");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.ContainerFormat).HasMaxLength(256);

                entity.Property(e => e.Framerate_Demoniator).HasColumnName("Framerate_Demoniator");

                entity.Property(e => e.Framerate_Numerator).HasColumnName("Framerate_Numerator");
            });
            modelBuilder.Entity<MimeType>(entity =>
            {
                entity.HasKey(e => e.InternetMediaType)
                    .HasName("PK_MineType");

                entity.ToTable("MimeType", "MediaAssets");

                entity.Property(e => e.InternetMediaType).HasColumnType("Name");

                entity.Property(e => e.FileExtension).HasMaxLength(256);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Reference).HasColumnType("URI");
            });
            //modelBuilder.Entity<MenuPermission>(entity =>
            //{
            //    entity.HasKey(e => new { e.MenuId, e.PermissionId })
            //        .HasName("PK_Menu_RolePermissions");

            //    entity.ToTable("Menu_Permissions", "UI");

            //    entity.HasOne(d => d.Menu)
            //        .WithMany(p => p.MenuPermissions)
            //        .HasForeignKey(d => d.MenuId)
            //        .HasConstraintName("FK_Menu_Permissions_Menus");

            //    entity.HasOne(d => d.Permission)
            //        .WithMany(p => p.MenuPermissions)
            //        .HasForeignKey(d => d.PermissionId)
            //        .HasConstraintName("FK_Menu_Permissions_Permissions");
            //});

            //modelBuilder.Entity<Menu>(entity =>
            //{
            //    entity.ToTable("Menus", "UI");

            //    entity.HasIndex(e => e.Index)
            //        .HasName("MenuIndexIndex");

            //    entity.HasIndex(e => new { e.ParentId, e.Name })
            //        .HasName("MenuParent_NameIndex")
            //        .IsUnique();

            //    entity.Property(e => e.Id).HasDefaultValueSql("newid()");

            //    entity.Property(e => e.GroupIndex).HasDefaultValueSql("0");

            //    entity.Property(e => e.Index).HasDefaultValueSql("0");

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasMaxLength(50);

            //    entity.Property(e => e.ParentId).IsRequired();

            //    entity.HasOne(d => d.Parent)
            //        .WithMany(p => p.Childrens)
            //        .HasForeignKey(d => d.ParentId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_Menus_Menus");
            //});

            modelBuilder.Entity<Origin>(entity =>
            {
                entity.ToTable("Origins", "Media");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("getdate()");

                entity.HasOne(d => d.File)
                    .WithMany(p => p.Origins)
                    .HasForeignKey(d => d.FileId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Origins_Files");
            });

            modelBuilder.Entity<PermissionRequest>(entity =>
            {
                entity.HasKey(e => new { e.ParentId, e.ChildrenId })
                    .HasName("PK_Permission_ParentChildrens");

                //entity.ToTable("Permission_Requests", "Security");

                entity.HasOne(d => d.Children)
                    .WithMany(p => p.PermissionsMeRequest)
                    .HasForeignKey(d => d.ChildrenId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Permission_ParentChildrens_Permissions1");

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.PermissionsRequestMe)
                    .HasForeignKey(d => d.ParentId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Permission_ParentChildrens_Permissions");
            });

            //modelBuilder.Entity<Permission>(entity =>
            //{
            //    entity.ToTable("Permissions", "Security");

            //    entity.HasIndex(e => e.ParentId)
            //        .HasName("IX_Permissions_1");

            //    entity.HasIndex(e => e.Type)
            //        .HasName("IX_Permissions");

            //    entity.HasIndex(e => e.Value)
            //        .HasName("IX_Permissions_2");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newid()");

            //    entity.Property(e => e.Index).HasDefaultValueSql("-1");

            //    entity.Property(e => e.Type)
            //        .IsRequired()
            //        .HasMaxLength(256);

            //    entity.Property(e => e.Value)
            //        .IsRequired()
            //        .HasMaxLength(256);

            //    entity.HasOne(d => d.Parent)
            //        .WithMany(p => p.Childrens)
            //        .HasForeignKey(d => d.ParentId)
            //        .HasConstraintName("FK_Permissions_Permissions");
            //});
            
            modelBuilder.Entity<Producer>(entity =>
            {
                entity.ToTable("Producers", "Asset");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_Producers_Producers");
            });

            modelBuilder.Entity<ProductGroupDocumentRequest>(entity =>
            {
                entity.HasKey(e => new { e.ProductGroupId, e.DocumentTypeId })
                    .HasName("PK_ProductGroupDocumentRequests_1");

                entity.ToTable("ProductGroupDocumentRequests", "Document");

                entity.HasOne(d => d.DocumentType)
                    .WithMany(p => p.ProductGroupDocumentRequests)
                    .HasForeignKey(d => d.DocumentTypeId)
                    .HasConstraintName("FK_ProductGroupDocumentRequests_Types");

                entity.HasOne(d => d.ProductGroup)
                    .WithMany(p => p.ProductGroupDocumentRequests)
                    .HasForeignKey(d => d.ProductGroupId)
                    .HasConstraintName("FK_ProductGroupDocumentRequests_ProductGroups");
            });

            modelBuilder.Entity<ProductGroup>(entity =>
            {
                entity.ToTable("ProductGroups", "Asset");

                entity.HasIndex(e => e.Code)
                    .HasName("IX_ProductGroups")
                    .IsUnique();

                entity.HasIndex(e => new { e.ParentId, e.Name })
                    .HasName("IX_ProductGroups_1")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.ParentId).IsRequired();

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ProductGroups_ProductGroups");
            });

           
            modelBuilder.Entity<Register>(entity =>
            {
                entity.ToTable("Registers", "Asset");

                entity.HasIndex(e => e.Name)
                    .HasName("IX_Registers_1")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Code).HasMaxLength(10);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(256);
            });
            
            modelBuilder.Entity<SceneFile>(entity =>
            {
                entity.ToTable("SceneFiles", "Media");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.HasOne(d => d.File)
                    .WithMany(p => p.SceneFiles)
                    .HasForeignKey(d => d.FileId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_BroadcastFiles_Files");

                entity.HasOne(d => d.Scene)
                    .WithMany(p => p.SceneFiles)
                    .HasForeignKey(d => d.SceneId)
                    .HasConstraintName("FK_BroadcastFiles_Broadcasts");
            });

            modelBuilder.Entity<ApplicationCore.Entities.Scene>(entity =>
            {
                entity.ToTable("Scenes", "Media");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.StartFrame).HasDefaultValueSql("0");

                entity.HasOne(d => d.Origin)
                    .WithMany(p => p.Scenes)
                    .HasForeignKey(d => d.OriginId)
                    .HasConstraintName("FK_Broadcasts_Origins");
            });
            modelBuilder.Entity<ApplicationCore.Entities.MediaAsset.Scene>(entity =>
            {
                entity.ToTable("Scene", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.LastEdited).HasDefaultValueSql("getdate()");

                entity.Property(e => e.Text)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.Scenes)
                    .HasForeignKey(d => d.AssetId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Scene_Asset");
            });
            
            //modelBuilder.Entity<Storage>(entity =>
            //{
            //    entity.ToTable("Storages", "Storage");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newid()");

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasMaxLength(256);
            //});
            modelBuilder.Entity<ApplicationCore.Entities.MediaAsset.Storage>(entity =>
            {
                entity.ToTable("Storage", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");
            });

            modelBuilder.Entity<StorageLocation>(entity =>
            {
                entity.ToTable("StorageLocation", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Path).HasColumnType("URI");

                entity.Property(e => e.StorageType).HasColumnType("StorageType");

                entity.Property(e => e.StorageTypeDescription)
                    .HasMaxLength(32)
                    .HasComputedColumnSql("[MediaAssets].[FN_GetStorageTypeDescription]([StorageType])")
                    .ValueGeneratedOnAddOrUpdate();

                entity.Property(e => e.UncPath).HasColumnType("URI");

                entity.HasOne(d => d.AssetType)
                    .WithMany(p => p.StorageLocations)
                    .HasForeignKey(d => d.AssetTypeId)
                    .HasConstraintName("FK_StorageLocation_AssetType");

                entity.HasOne(d => d.Storage)
                    .WithMany(p => p.StorageLocations)
                    .HasForeignKey(d => d.StorageId)
                    .HasConstraintName("FK_StorageLocation_Storage");
            });

            modelBuilder.Entity<StorageLocationAccess>(entity =>
            {
                entity.ToTable("StorageLocationAccess", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Host).HasMaxLength(50);

                entity.Property(e => e.Identity)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");

                entity.Property(e => e.Password).HasMaxLength(50);

                entity.Property(e => e.Path).HasMaxLength(500);

                entity.Property(e => e.Readable).HasDefaultValueSql("1");

                entity.Property(e => e.Writeable).HasDefaultValueSql("1");

                entity.HasOne(d => d.StorageLocation)
                    .WithMany(p => p.StorageLocationAccesses)
                    .HasForeignKey(d => d.StorageLocationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_StorageLocationAccess_StorageLocation");
                entity.HasOne(d => d.StorageLocationAccessType)
                    .WithMany(p => p.StorageLocationAccesses)
                    .HasForeignKey(d => d.StorageLocationAccessTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_StorageLocationAccess_StorageLocationAccessType");
            });
            modelBuilder.Entity<StorageLocationAccessType>(entity =>
            {
                entity.ToTable("StorageLocationAccessType", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });
            modelBuilder.Entity<StorageLocationAccessZone>(entity =>
            {
                entity.ToTable("StorageLocationAccessZone", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.HasOne(d => d.AccessZone)
                    .WithMany(p => p.StorageLocationAccessZones)
                    .HasForeignKey(d => d.AccessZoneId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_StorageLocationAccessZone_AcessZone");

                entity.HasOne(d => d.StorageLocationAccess)
                    .WithMany(p => p.StorageLocationAccessZones)
                    .HasForeignKey(d => d.StorageLocationAccessId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_StorageLocationAccessZone_StorageLocationAccess");
            });            

            modelBuilder.Entity<User_Permission>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.PermissionId })
                    .HasName("PK_User_Permissions");

                //entity.ToTable("User_Permissions", "Security");

                //entity.HasOne(d => d.Permission)
                //    .WithMany(p => p.UserPermissions)
                //    .HasForeignKey(d => d.PermissionId)
                //    .HasConstraintName("FK_User_Permissions_Permissions");

                //entity.HasOne(d => d.User)
                //    .WithMany(p => p.UserPermissions)
                //    .HasForeignKey(d => d.UserId)
                //    .HasConstraintName("FK_User_Permissions_Users");
            });

            //modelBuilder.Entity<User>(entity =>
            //{
            //    entity.ToTable("Users", "Security");

            //    entity.HasIndex(e => e.Name)
            //        .HasName("User_UserNameIndex")
            //        .IsUnique();

            //    entity.Property(e => e.Id).HasDefaultValueSql("newid()");

            //    entity.Property(e => e.Active).HasDefaultValueSql("0");

            //    entity.Property(e => e.Email).HasMaxLength(256);

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasMaxLength(256);

            //    entity.Property(e => e.PasswordHash).IsRequired();

            //    entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            //});

            modelBuilder.Entity<ApplicationCore.Entities.Version>(entity =>
            {
                entity.ToTable("Versions", "Media");

                entity.HasIndex(e => new { e.AssetId, e.Active })
                    .HasName("IX_Versions_Active")
                    .IsUnique();

                entity.HasIndex(e => new { e.AssetId, e.Versions })
                    .HasName("IX_Versions")
                    .IsUnique();

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.Active).HasDefaultValueSql("0");

                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("getdate()");

                entity.Property(e => e.Versions).HasDefaultValueSql("0");

                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.Versions)
                    .HasForeignKey(d => d.AssetId)
                    .HasConstraintName("FK_Versions_Assets");

                entity.HasOne(d => d.Scene)
                    .WithMany(p => p.Versions)
                    .HasForeignKey(d => d.SceneId)
                    .HasConstraintName("FK_Versions_Broadcasts");
            });			
		}

    }
}