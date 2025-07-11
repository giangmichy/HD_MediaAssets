using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Stores;
using HD.Workflow;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Contents.ViewServices {
    public class ProgrammeViewService {
        private IWorkflowDiagramStore _workflowDiagramStore;
        private IProgrammeWorkflowStore _programmeWorkflowStore;
        private IChannelStore _channelStore;
        private IProgramChannelStore _programChannelStore;
        private IGenreStore _genreStore;
        private IProgrammeGenreStore _programmeGenreStore;
        private IProgrammeGroupManager _programmeGroupManager;

        public ProgrammeViewService(IWorkflowDiagramStore contentRepository,
            IProgrammeWorkflowStore programmeWorkflowStore,
            IChannelStore channelStore,
            IProgramChannelStore programChannelStore,
            IGenreStore genreStore,
            IProgrammeGenreStore programmeGenreStore,
            IProgrammeGroupManager programmeGroupManager
            ) {
            _programmeWorkflowStore = programmeWorkflowStore;
            _workflowDiagramStore = contentRepository;
            _channelStore = channelStore;
            _programChannelStore = programChannelStore;
            _programmeGenreStore = programmeGenreStore;
            _genreStore = genreStore;
            _programmeGroupManager = programmeGroupManager;
        }
        public IEnumerable<SelectListItem> GetSelectWorkflowItems() {
            try {
                var wfSelectItems = _workflowDiagramStore.Query()
                    .Where(a => a.Disabled == false)
                    .OrderBy(c => c.Name)
                    .Select(a => new SelectListItem() {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }).ToList();

                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }
        public async Task<IEnumerable<SelectListItem>> GetEditWorkflowItemsAsync(Guid programmeId) {
            try {
                var wfIds = _programmeWorkflowStore.Query()
                    .Where(c => c.ProgrammeId == programmeId)
                    .Select(a => a.WorkflowDiagramId).ToList();
                var wfSelectItems = new List<SelectListItem>();
                if (wfIds.Count > 0) {
                    foreach (var temp in wfIds) {
                        var wf = await _workflowDiagramStore.GetByIdAsync(temp);
                        if (wf!=null && !wf.Disabled) {
                            wfSelectItems.Add(new SelectListItem {
                                Value = wf.Id.ToString(),
                                Text = wf.Name
                            });
                        }
                    }
                }
                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }
        public async Task<Guid?> GetDefaultWorkflowIdAsync(Guid programmeId)
        {
            try
            {
                var wfId = _programmeWorkflowStore.Query()
                    .Where(c => c.ProgrammeId == programmeId)
                    .Where(c => c.IsDefault)
                    .Select(a => a.WorkflowDiagramId).FirstOrDefault();
               
                return wfId;

            }
            catch (Exception)
            {

                throw;
            }
        }
        public IEnumerable<SelectListItem> GetSelectChannelItems() {
            try {
                var wfSelectItems = _channelStore.Query()
                    .Where(a => a.Disabled == false)
                    .OrderBy(c => c.Name)
                    .Select(a => new SelectListItem() {
                        Value = a.Id.ToString().ToLower(),
                        Text = a.Name
                    }).ToList();

                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }
        public async Task<IEnumerable<SelectListItem>> GetEditChannelItemsAsync(Guid programmeId) {
            try {
                var wfIds = _programChannelStore.Query()
                    .Where(c => c.ProgrammeId == programmeId)
                    .Select(a => a.ChannelId).ToList();
                var wfSelectItems = new List<SelectListItem>();
                if (wfIds.Count > 0) {
                    foreach (var temp in wfIds) {
                        var wf = await _channelStore.GetByIdAsync(temp);
                        if (wf!=null && !wf.Disabled) {
                            wfSelectItems.Add(new SelectListItem {
                                Value = wf.Id.ToString(),
                                Text = wf.Name
                            });
                        }
                    }
                }
                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }
        public IEnumerable<SelectListItem> GetSelectGenreItems() {
            try {
                var wfSelectItems = _genreStore.Query()
                    .Where(a => a.Disabled == false)
                    .OrderBy(c => c.Name)
                    .Select(a => new SelectListItem() {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }).ToList();

                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }
        public async Task<IEnumerable<SelectListItem>> GetEditGenreItemsAsync(Guid programmeId) {
            try {
                var wfIds = _programmeGenreStore.Query()
                    .Where(c => c.ProgrammeId == programmeId)
                    .Select(a => a.GenreId).ToList();
                var wfSelectItems = new List<SelectListItem>();
                if (wfIds.Count > 0) {
                    foreach (var temp in wfIds) {
                        var wf = await _genreStore.GetByIdAsync(temp);
                        if (wf!=null && !wf.Disabled) {
                            wfSelectItems.Add(new SelectListItem {
                                Value = wf.Id.ToString(),
                                Text = wf.Name
                            });
                        }
                    }
                }
                return wfSelectItems;

            }
            catch (Exception) {

                throw;
            }
        }

        public async Task<IEnumerable<SelectListItem>> GetSelectProgrammeGroupItemsAsync()
        {
            try
            {
                var items = (await _programmeGroupManager.QueryAsync())
                    .OrderByDescending(c => c.CreatedDate)
                    .Select(a => new SelectListItem()
                    {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }).ToList();

                return items;

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
