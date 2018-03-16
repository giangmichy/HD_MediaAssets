using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using HD.Data;
namespace HD.Station.Content.Data
{
    public partial class MediaAssetsDbContext : DbContextBase
    {
        public MediaAssetsDbContext(IServiceProvider serviceProvider, DbContextOptions<MediaAssetsDbContext> options) : base(serviceProvider, ChangeOptionsType<DbContextBase>(options))
        {
        }
        public virtual DbSet<ContentType> ContentType { get; set; }
        public virtual DbSet<Content> Content { get; set; }
        public virtual DbSet<Producer> Producer { get; set; }
        public virtual DbSet<ProductGroup> ProductGroup { get; set; }
        public virtual DbSet<Register> Register { get; set; }
        public virtual DbSet<AccessZone> AcessZone { get; set; }
        public virtual DbSet<Asset> Asset { get; set; }
        public virtual DbSet<AssetLocator> AssetLocator { get; set; }
        public virtual DbSet<AssetType> AssetType { get; set; }
        public virtual DbSet<MediaAsset> MediaAsset { get; set; }
        public virtual DbSet<MimeType> MimeType { get; set; }
        public virtual DbSet<Scene> Scene { get; set; }
        public virtual DbSet<SceneComment> SceneComment { get; set; }
        //public virtual DbSet<Storage> Storage { get; set; }
        //public virtual DbSet<StorageLocation> StorageLocation { get; set; }
        //public virtual DbSet<StorageLocationAccess> StorageLocationAccess { get; set; }
        //public virtual DbSet<StorageLocationAccessZone> StorageLocationAccessZone { get; set; }

        protected override void OnModelCreatingImpl(ModelBuilder modelBuilder)
        {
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
            modelBuilder.Entity<AccessZone>(entity =>
            {
                entity.ToTable("AcessZone", "MediaAssets");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");
            });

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
                entity.Property(e => e.UploadedDate).HasDefaultValueSql("getdate()");
                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(d => d.AssetType)
                    .WithMany(p => p.Asset)
                    .HasForeignKey(d => d.AssetTypeId)
                    .HasConstraintName("FK_Asset_AssetType");

                entity.HasOne(d => d.MediaAsset)
                    .WithMany(p => p.Asset)
                    .HasForeignKey(d => d.MediaAssetId)
                    .HasConstraintName("FK_Asset_MediaAsset");

                entity.HasOne(d => d.MimeTypeNavigation)
                    .WithMany(p => p.Asset)
                    .HasForeignKey(d => d.MimeType)
                    .HasConstraintName("FK_Asset_MineType");
            });

            modelBuilder.Entity<AssetLocator>(entity =>
            {
                entity.ToTable("AssetLocator", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.ContainerMimeType);

                entity.Property(e => e.Path)
                    .IsRequired()
                    .HasColumnType("FileName");

                entity.Property(e => e.Revision)
                    .IsRequired()
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate();
                entity.Property(e => e.UploadedDate).HasDefaultValueSql("getdate()");
                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.AssetLocator)
                    .HasForeignKey(d => d.AssetId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_Asset");

                entity.HasOne(d => d.ContainerMimeTypeNavigation)
                    .WithMany(p => p.AssetLocator)
                    .HasForeignKey(d => d.ContainerMimeType)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_MineType");

                entity.HasOne(d => d.StorageLocation)
                    .WithMany(p => p.AssetLocator)
                    .HasForeignKey(d => d.StorageLocationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AssetLocator_StorageLocation");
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



            modelBuilder.Entity<MediaAsset>(entity =>
            {
                entity.ToTable("MediaAsset", "MediaAssets");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.ContainerFormat).HasMaxLength(256);

                entity.Property(e => e.FramerateDemoniator).HasColumnName("Framerate_Demoniator");

                entity.Property(e => e.FramerateNumerator).HasColumnName("Framerate_Numerator");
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

            modelBuilder.Entity<Scene>(entity =>
            {
                entity.ToTable("Scene", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.LastEdited).HasDefaultValueSql("getdate()");

                entity.Property(e => e.Text)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.Asset)
                    .WithMany(p => p.Scene)
                    .HasForeignKey(d => d.AssetId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Scene_Asset");
            });

            modelBuilder.Entity<SceneComment>(entity =>
            {
                entity.ToTable("SceneComment", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newid()");

                entity.Property(e => e.LastEdited).HasDefaultValueSql("getdate()");

                entity.Property(e => e.Text)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.Scene)
                    .WithMany(p => p.SceneComment)
                    .HasForeignKey(d => d.SceneId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SceneComment_Scene");
            });

            modelBuilder.Entity<Storage>(entity =>
            {
                entity.ToTable("Storage", "MediaAssets");

                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Description).HasColumnType("ShortDescription");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("Name");
            });

            //modelBuilder.Entity<StorageLocation>(entity =>
            //{
            //    entity.ToTable("StorageLocation", "MediaAssets");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            //    entity.Property(e => e.Description).HasColumnType("ShortDescription");

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasColumnType("Name");

            //    entity.Property(e => e.Path).HasColumnType("URI");

            //    entity.Property(e => e.StorageType).HasColumnType("StorageType");

            //    entity.Property(e => e.StorageTypeDescription)
            //        .HasMaxLength(32)
            //        .HasComputedColumnSql("[MediaAssets].[FN_GetStorageTypeDescription]([StorageType])")
            //        .ValueGeneratedOnAddOrUpdate();

            //    entity.Property(e => e.UncPath).HasColumnType("URI");

            //    entity.HasOne(d => d.AssetType)
            //        .WithMany(p => p.StorageLocation)
            //        .HasForeignKey(d => d.AssetTypeId)
            //        .HasConstraintName("FK_StorageLocation_AssetType");

            //    entity.HasOne(d => d.Storage)
            //        .WithMany(p => p.StorageLocation)
            //        .HasForeignKey(d => d.StorageId)
            //        .HasConstraintName("FK_StorageLocation_Storage");
            //});

            //modelBuilder.Entity<StorageLocationAccess>(entity =>
            //{
            //    entity.ToTable("StorageLocationAccess", "MediaAssets");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            //    entity.Property(e => e.Description).HasColumnType("ShortDescription");

            //    entity.Property(e => e.Host).HasMaxLength(50);

            //    entity.Property(e => e.Identity)
            //        .IsRequired()
            //        .HasMaxLength(50);

            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasColumnType("Name");

            //    entity.Property(e => e.Password).HasMaxLength(50);

            //    entity.Property(e => e.Path).HasMaxLength(500);

            //    entity.Property(e => e.Readable).HasDefaultValueSql("1");

            //    entity.Property(e => e.Writeable).HasDefaultValueSql("1");


            //    entity.HasOne(d => d.StorageLocation)
            //        .WithMany(p => p.StorageLocationAccess)
            //        .HasForeignKey(d => d.StorageLocationId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_StorageLocationAccess_StorageLocation");
            //});


            //modelBuilder.Entity<StorageLocationAccessZone>(entity =>
            //{
            //    entity.ToTable("StorageLocationAccessZone", "MediaAssets");

            //    entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            //    entity.HasOne(d => d.AccessZone)
            //        .WithMany(p => p.StorageLocationAccessZone)
            //        .HasForeignKey(d => d.AccessZoneId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_StorageLocationAccessZone_AcessZone");

            //    entity.HasOne(d => d.StorageLocationAccess)
            //        .WithMany(p => p.StorageLocationAccessZone)
            //        .HasForeignKey(d => d.StorageLocationAccessId)
            //        .OnDelete(DeleteBehavior.Restrict)
            //        .HasConstraintName("FK_StorageLocationAccessZone_StorageLocationAccess");
            //});

            modelBuilder.Entity<AssetFilterProfile>(entity =>
            {
                entity.ToTable("AssetFilterProfile", "MediaAssets");
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");
                entity.Property(e => e.LastEdited).HasDefaultValueSql("getdate()");
            });

            modelBuilder.Entity<ContentActiveAsset>(entity =>
            {
                entity.ToTable("ContentActiveAsset", "MediaAssets");
                entity.Property(e => e.Id).HasDefaultValueSql("newsequentialid()");

            });
        }

    }
}