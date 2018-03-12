using HD.TVAD.Entities.Entities.MediaAsset;
using HD.TVAD.Entities.Entities.Security;
using HD.TVAD.Entities.Entities.Storage;
using HD.TVAD.Entities.Entities.UI;
using HD.TVAD.Entities.Entities.Workflow;
using Microsoft.EntityFrameworkCore;

namespace HD.TVAD.Entities.Context
{
    public class TVAdContext : DbContext
    {
        #region Security
        public DbSet<Group> Security_Groups { get; set; }

        public DbSet<User> Security_Users { get; set; }

        public DbSet<Group_User> Security_Group_Users { get; set; }

        public DbSet<Permission> Security_Permissions { get; set; }

        public DbSet<Group_Permission> Security_Group_Permissions { get; set; }

        public DbSet<User_Permission> Security_User_Permissions { get; set; }

        public DbSet<Permission_Request> Security_Permission_Requests { get; set; }

        public DbSet<PermissionType> Security_PermissionTypes { get; set; }

        public DbSet<PermissionTypeValue> Security_PermissionTypeValues { get; set; }
        #endregion

        #region UI
        public DbSet<Menu> UI_Menus { get; set; }

        public DbSet<Menu_Permission> UI_Menu_Permissions { get; set; }
        #endregion

        #region Storage

        public DbSet<FileExtension> Storage_FileExtensions { get; set; }

        public DbSet<FileType> Storage_FileTypes { get; set; }

        public DbSet<FileTypeExtension> Storage_FileTypeExtensions { get; set; }

        public DbSet<AccessZone> Storage_AccessZones { get; set; }

        public DbSet<Storage> Storage_Storages { get; set; }

        public DbSet<UriType> Storage_UriTypes { get; set; }

        public DbSet<Location> Storage_Locations { get; set; }

        public DbSet<LocationAccessZone> Storage_LocationAccessZones { get; set; }


        public DbSet<LocationAccessZoneUri> Storage_LocationAccessZoneUris { get; set; }
        #endregion
    
        #region Workflow
        public DbSet<Diagram> Workflow_Diagrams { get; set; }

        public DbSet<DiagramVersion> Workflow_DiagramVersions { get; set; }

        public DbSet<Workflow> Workflow_Workflows { get; set; }

        public DbSet<ActivityProvider> Workflow_ActivityProviders { get; set; }

        public DbSet<Activity> Workflow_Activities { get; set; }

        public DbSet<ActivityRunningState> Workflow_ActivityRunningStates { get; set; }

        public DbSet<ActivityRunning> Workflow_ActivityRunnings { get; set; }
        #endregion

        #region Media asset
        public DbSet<ContentType> MediaAsset_ContentTypes { get; set; }

        public DbSet<Register> MediaAsset_Registers { get; set; }

        public DbSet<Producer> MediaAsset_Producers { get; set; }

        public DbSet<ProductGroup> MediaAsset_ProductGroups { get; set; }

        public DbSet<Content> MediaAsset_Contents { get; set; }
        #endregion

        public TVAdContext(DbContextOptions<TVAdContext> options)
            : base(options)
        {

        }

        public TVAdContext(string connectionString)
            : this(new DbContextOptionsBuilder<TVAdContext>().UseSqlServer(connectionString).Options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Security
            modelBuilder.Entity<Group_User>().HasKey(gu => new { gu.GroupId, gu.UserId });

            modelBuilder.Entity<Group_Permission>().HasKey(gp => new { gp.GroupId, gp.PermissionId });

            modelBuilder.Entity<User_Permission>().HasKey(up => new { up.UserId, up.PermissionId });

            modelBuilder.Entity<Permission_Request>(b =>
            {
                b.HasKey(pr => new { pr.ParentId, pr.ChildrenId });

                b.HasOne(pr => pr.Parent)
                    .WithMany(p => p.PermissionsRequestMe)
                    .HasForeignKey(pr => pr.ParentId);

                b.HasOne(pr => pr.Children)
                    .WithMany(p => p.PermissionsMeRequest)
                    .HasForeignKey(pr => pr.ChildrenId);
            });
            #endregion

            #region UI
            modelBuilder.Entity<Menu_Permission>().HasKey(mp => new { mp.MenuId, mp.PermissionId });
            #endregion
           
            #region Workflow
            modelBuilder.Entity<Diagram>()
                .HasOne(d => d.CurrentVersion)
                .WithMany(v => v.Diagrams)
                .HasForeignKey(d => d.WorkflowDiagramVersionId);

            modelBuilder.Entity<DiagramVersion>()
                .HasOne(v => v.Diagram)
                .WithMany(d => d.Versions)
                .HasForeignKey(v => v.WorkflowDiagramId);

            modelBuilder.Entity<ActivityRunning>()
                .HasOne(r => r.CurrentState)
                .WithMany(s => s.IsCurrentOfActivityRunnings)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(a => a.ActivityRunningStateId);

            modelBuilder.Entity<ActivityRunningState>()
                .HasOne(s => s.ActivityRunning)
                .WithMany(r => r.States)
                .HasPrincipalKey(r => r.Id)
                .HasForeignKey(s => s.ActivityRunningId);
            #endregion            

            base.OnModelCreating(modelBuilder);
        }
    }
}
