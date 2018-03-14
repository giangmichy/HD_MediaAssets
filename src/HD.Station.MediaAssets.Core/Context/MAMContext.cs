using HD.Station.MediaAssets.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Context
{
    public class MAMContext : DbContext
    {  

        #region Storage  

        public DbSet<AccessZone> Storage_AccessZones { get; set; }

        public DbSet<Storage> Storage_Storages { get; set; }
       
        #endregion       

        #region Media asset
        public DbSet<ContentType> MediaAsset_ContentTypes { get; set; }

        public DbSet<Register> MediaAsset_Registers { get; set; }

        public DbSet<Producer> MediaAsset_Producers { get; set; }

        public DbSet<ProductGroup> MediaAsset_ProductGroups { get; set; }

        public DbSet<Content> MediaAsset_Contents { get; set; }
        #endregion

        public MAMContext(DbContextOptions<MAMContext> options)
            : base(options)
        {

        }

        public MAMContext(string connectionString)
            : this(new DbContextOptionsBuilder<MAMContext>().UseSqlServer(connectionString).Options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
