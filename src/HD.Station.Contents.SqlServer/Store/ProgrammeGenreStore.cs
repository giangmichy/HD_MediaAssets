using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    [Service(ServiceType = typeof(IProgrammeGenreStore))]
    public class ProgrammeGenreStore : StoreBase<ProgrammeGenre, Guid>, IProgrammeGenreStore {
        public ProgrammeGenreStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }
        public override IQueryable<ProgrammeGenre> Query() {
            return base.Query().Include(a => a.Programme).Include(a => a.Genre);
        }
        public async override Task<ProgrammeGenre> GetByIdAsync(Guid id) {
            return await Query().Include(a => a.Programme).Include(a => a.Genre).Where(a => a.Id == id).FirstOrDefaultAsync();

        }

        public async Task<OperationResult> AddRangeAsync(ProgrammeGenre[] programmeGenres)
        {
            if (programmeGenres!=null && programmeGenres.Length>0)
            {
                foreach (var item in programmeGenres)
                {
                    DbContext.Add(item);
                }
                await DbContext.SaveChangesAsync();
            }
            return OperationResult.Success;
        }

        public async Task<OperationResult> UpdateRangeAsync(Guid programmeId, Guid[] programmeGenreIds)
        {
            if (programmeId!=null)
            {
                var currentGenreIds = DbContext.Set<ProgrammeGenre>().Where(a => a.ProgrammeId == programmeId).AsNoTracking().Select(a => a.GenreId);
                var deleteGenreIds = currentGenreIds;
                var newGenreIds = new List<Guid>();
                if (programmeGenreIds != null && programmeGenreIds.Length > 0)
                {
                    deleteGenreIds = currentGenreIds.Where(a => !programmeGenreIds.Contains(a));
                    newGenreIds = programmeGenreIds.Where(a => !currentGenreIds.Contains(a)).ToList();
                }
                if (deleteGenreIds.Count() > 0)
                {
                    foreach (var item in deleteGenreIds)
                    {
                        var programmeGenre = DbContext.Set<ProgrammeGenre>().FirstOrDefault(a => a.ProgrammeId == programmeId && a.GenreId == item);
                        if (programmeGenre != null)
                        {
                            DbContext.Set<ProgrammeGenre>().Remove(programmeGenre);
                        }
                    }
                }
                if (newGenreIds.Count() > 0)
                {
                    foreach (var item in newGenreIds)
                    {
                        DbContext.Set<ProgrammeGenre>().AddRange(new ProgrammeGenre { ProgrammeId = programmeId, GenreId = item });
                    }
                }
                await DbContext.SaveChangesAsync();
            }
            return OperationResult.Success;
        }
    }
}
