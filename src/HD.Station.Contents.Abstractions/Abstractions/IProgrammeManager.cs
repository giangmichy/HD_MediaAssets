using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace HD.Station.Contents {
    public interface IProgrammeManager:IManager<Programme, Guid> {
        /// <summary>
        /// Lấy tất cả các programme mà user có quyền read
        /// </summary>
        /// <returns></returns>
        Task<IQueryable<Programme>> GetAllAsync();
        /// <summary>
        /// Get programmes with specific operation
        /// </summary>
        /// <param name="operations">etc: Operations.Read, Create...</param>
        /// <returns></returns>
        Task<IQueryable<Programme>> GetAuthorizedProgrammesAsync(OperationAuthorizationRequirement operations, Guid? groupId = default);
        Task<IQueryable<Programme>> GetAuthorizedProgrammesAsync(IEnumerable<OperationAuthorizationRequirement> requirements, Guid? groupId = default);
        Task<(OperationResult State, Programme Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, Programme Value)> CreateAsync(Programme producer);
        Task<OperationResult> DeleteAsync(Guid id);
        List<Programme> GetProgrammesByChannelIdAsync(Guid channelId, Guid? groupId = default);
        List<Programme> GetAvailableProgrammeAsync(bool isDisable = false, Guid? groupId = default);
        Task<List<Guid>> GetProgrammesIdFromActivityKeysAsync(List<string> activityKeys);
        bool CheckProgrammeHasContent(Guid programmeId);

        Task<IEnumerable<Genre>> GetGenresAsync(Guid programmeId);

    }
}
