using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Logging;

namespace HD.Station.Contents.Manager
{
    public class ProgrammeManager : ManagerBase<Programme, Guid>, IProgrammeManager
    {
        private IProgrammeStore _programmeStore;
        private IProgramChannelStore _programChannelStore;
        private IProgrammeGenreStore _programmeGenreStore;
        private IContentStore _contentStore;
        private ILogger _logger;
        public ProgrammeManager(IServiceProvider serviceProvider,
            IProgrammeStore contentRepository,
            IProgramChannelStore programChannelStore,
            IProgrammeGenreStore programmeGenreStore,
            IContentStore contentStore,
            ILogger<ProgrammeManager> logger
            ) : base(serviceProvider, contentRepository)
        {
            _programmeStore = contentRepository;
            _programChannelStore = programChannelStore;
            _programmeGenreStore = programmeGenreStore;
            _contentStore = contentStore;
            _logger = logger;
        }

        public async Task<IQueryable<Programme>> GetAllAsync()
        {
            return await QueryAsync();
        }
        public async Task<IQueryable<Programme>> GetAuthorizedProgrammesAsync(OperationAuthorizationRequirement operations = null, Guid? groupId = default)
        {
            if (operations == null)
            {
                operations = ContentOperations.List;
            }
            return await GetAuthorizedProgrammesAsync(new OperationAuthorizationRequirement[] { operations }, groupId);
        }
        public async Task<(OperationResult State, Programme Value)> GetAsync(Guid id)
        {
            return await base.GetByIdAsync(id);
        }
        public async Task<(OperationResult State, Programme Value)> CreateAsync(Programme programme)
        {
            return await base.AddAsync(programme);
        }
        public override async Task<OperationResult> UpdateAsync(Programme producer)
        {
            return await base.UpdateAsync(producer);
        }
        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            return await base.DeleteByIdAsync(id);
        }
        public bool CheckProgrammeHasContent(Guid programmeId)
        {
            return _contentStore.Query().Any(a => a.ProgrammeId == programmeId);
        }
        public async Task<List<Guid>> GetProgrammesIdFromActivityKeysAsync(List<string> activityKeys)
        {
            var programmes = await GetAuthorizedProgrammesAsync(activityKeys.Select(s => new OperationAuthorizationRequirement { Name = s }));
            return programmes.Select(p => p.Id).Distinct().ToList();
        }

        public async Task<IQueryable<Programme>> GetAuthorizedProgrammesAsync(IEnumerable<OperationAuthorizationRequirement> requirements, Guid? groupId = default)
        {
            var query = QueryByGroup(groupId).Where(p => !p.Disabled);
            if (ResourceAuthorization != null)
            {
                _logger.LogInformation("[ProgrammeManager] query authorization {0} {1}", UserAccessor.ClaimsPrincipal.Identity.Name, string.Join(",", requirements.Select(r => r.Name)));
                query = await ResourceAuthorization.AuthorizeAsync(UserAccessor.ClaimsPrincipal, query, requirements);
            }
            return query;
        }

        #region Programme Channel
        public List<Programme> GetProgrammesByChannelIdAsync(Guid channelId, Guid? groupId = default)
        {
            var query = _programChannelStore.Query().Where(a => a.ChannelId == channelId);
            if (groupId.HasValue)
            {
                query = query.Where(p => !p.Programme.ProgrammeGroupId.HasValue || p.Programme.ProgrammeGroupId == groupId);
            }
            return query.Select(a => a.Programme).ToList();
        }

        public List<Programme> GetAvailableProgrammeAsync(bool isDisable = false, Guid? groupId = default)
        {
            return QueryByGroup(groupId).Where(programme => programme.Disabled == isDisable).OrderBy(p => p.Name).ToList();
        }

        private IQueryable<Programme> QueryByGroup(Guid? groupId)
        {
            var query = _programmeStore.Query();
            if (groupId.HasValue)
            {
                return query.Where(p => p.ProgrammeGroupId.HasValue && p.ProgrammeGroupId == groupId);
            }
            return query;
        }
        #endregion

        public Task<IEnumerable<Genre>> GetGenresAsync(Guid programmeId)
        {
            return Task.FromResult(_programmeGenreStore.Query()
                .Where(pg => pg.ProgrammeId == programmeId).Select(pg=> pg.Genre).ToArray().AsEnumerable());
        }
    }
}
