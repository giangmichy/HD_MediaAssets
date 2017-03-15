using HD.Station.Security;
using HD.Station.Business;
using HD.Station.Data;
using HD.Station.Data.MediaAssets;
using HD.Station.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Services
{
    // TODO: Check user permission and add audit code
    // TODO: consider handler error better
    [Service]
    public class ContentBusiness : BusinessBase<Content, Guid>
    {
        public IDataContext Db;
        public ContentBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
            Db = DataContext;
        }
        public  async Task<Content> GetByIdIncludeAsync(Guid id)
        {
            return await DataContext.Query<Content>()
                .Include(a => a.Programme)
                .Include(a => a.ContentGenre)
                .Include(a => a.ContentSubject)
                .Include(a => a.ContentTargetAudience)
                .FirstOrDefaultAsync(base.CreatePredicate(id));
        }

        public IQueryable<Content> GetContents(ClaimsPrincipal user, bool includeArchived = false)
        {
            var query = DataContext.Query<Content>()
                .Include(a => a.Programme)
                .Include(a => a.ContentGenre)
                .Include(a => a.ContentSubject)
                .Include(a => a.ContentTargetAudience);
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }
        public List<ContentGenre> GetContentGenrebyContentId(Guid id)
        {
            var content_genre = (from cg in DataContext.Query<ContentGenre>()
                                 where cg.ContentId == id
                                 select cg).ToList();
            return content_genre;
        }

        public List<ContentSubject> GetContentSubjectbyContentId(Guid id)
        {
            var content_subject = (from cs in DataContext.Query<ContentSubject>()
                                   where cs.ContentId == id
                                   select cs).ToList();
            return content_subject;
        }
        public List<ContentTargetAudience> GetContentTargetAudiencebyContentId(Guid id)
        {
            var content_targetaudience = (from ta in DataContext.Query<ContentTargetAudience>()
                                          where ta.ContentId == id
                                          select ta).ToList();
            return content_targetaudience;
        }

        public IEnumerable<ContentJoin> GetContentsJoin(ClaimsPrincipal user, bool includeArchived , 
            string nameSearch, string descriptionSearch, string programmeNameId, string genreId, string subjectId, string targetAudienceId)
        {
            Guid? programmeNameGuid =null;
            Guid? GenreGuid = null;
            Guid? SubjectGuid = null;
            Guid? TargetAudienceGuid = null;
            if (programmeNameId!=null)
                programmeNameGuid= new Guid(programmeNameId);
            if(genreId!=null)
             GenreGuid = new Guid(genreId);
            if (subjectId != null) 
                 SubjectGuid = new Guid(subjectId);
            if (targetAudienceId != null)
                TargetAudienceGuid = new Guid(targetAudienceId);
            var result = (from content in DataContext.Query<Content>().Include(i => i.ContentGenre).Include(i => i.ContentSubject).Include(i => i.ContentTargetAudience)
                          .Where(w => (string.IsNullOrWhiteSpace(nameSearch) || w.Name.Equals(nameSearch))
                          && (string.IsNullOrWhiteSpace(descriptionSearch) || w.Description.Equals(descriptionSearch))
                          && (programmeNameGuid==null || w.ProgrammeId.Equals(programmeNameGuid))
                          && (GenreGuid==null|| w.ContentGenre.Select(g => g.GenreId== GenreGuid).Count()>0)
                          && (SubjectGuid == null || w.ContentSubject.Select(g => g.SubjectId == SubjectGuid).Count() > 0)
                          &&( TargetAudienceGuid == null || w.ContentTargetAudience.Select(g => g.TargetAudienceId == TargetAudienceGuid).Count()>0)
                          )


                          select new ContentJoin()
                          {
                              Id = content.Id,
                              Name = content.Name,
                              Description = content.Description,
                              Code = content.Code,
                              Duration = content.Duration,
                              Status = content.Status,
                              Archived = content.Archived,
                              Revision = content.Revision,
                              ProgrammeName = content.Programme.Name
                             
                          });

            return result;
        }
        public IQueryable<Programme> GetProgrammes()
        {
            var query = DataContext.Query<Programme>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }

        public IQueryable<Genre> GetGenres()
        {
            var query = DataContext.Query<Genre>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }

        public IQueryable<Subject> GetSubjects()
        {
            var query = DataContext.Query<Subject>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }
        public IQueryable<TargetAudience> GetTargetAudiences()
        {
            var query = DataContext.Query<TargetAudience>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }
    }
  

public class ContentJoin
    {
        public ContentJoin()
        {
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public long? Duration { get; set; }
        public int Status { get; set; }
        public bool Archived { get; set; }
        public byte[] Revision { get; set; }
        public string ProgrammeName { get; set; }
        public string Genre { get; set; }

    }
}