//using HD.MediaAssets.ApplicationCore.Entities;
//using HD.MediaAssets.Web.Models;
//using HD.MediaAssets.Web.Services;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace HD.MediaAssets.Web.Features.Manage.Asset.Services
//{
//    public class FileBussiness
//    {
//        private IStorageService _storageService;
//        private ILocationService _locationService;
//        private ILocationAccessZoneService _locationAccessZoneService;
//        private readonly IHostingEnvironment _hostingEnvironment;
//        private IFileService _fileService;
//        private IFileDetailService _fileDetailService;
//        private IOriginService _originService;
//        private ISceneService _sceneService;
//        public FileBussiness(IStorageService storageService, ILocationService locationService, ILocationAccessZoneService locationAccessZoneService,
//            IHostingEnvironment hostingEnvironment, IFileService fileService, IFileDetailService fileDetailService, IOriginService originService, ISceneService sceneService)
//        {
//            _storageService = storageService;
//            _locationService = locationService;
//            _locationAccessZoneService = locationAccessZoneService;
//            _hostingEnvironment = hostingEnvironment;
//            _fileService = fileService;
//            _fileDetailService = fileDetailService;
//            _originService = originService;
//            _sceneService = sceneService;
//        }
//        public List<string> GetVirtualDirectory(int fileTypeId)
//        {
//            var hostName = System.Net.Dns.GetHostName();
//            var hostPath = _hostingEnvironment.WebRootPath;
//            var dataModel = _storageService.GetByName(hostName).FirstOrDefault();
//            var lstVirtualPath = new List<string>();
//            foreach (var location in dataModel.Locations)
//            {
//                if (location.FileTypeId == fileTypeId)
//                {
//                    var lstLocationAccessZone = _locationService.Get(location.Id).FirstOrDefaultAsync().Result.LocationAccessZones.ToList();
//                    foreach (var locationAccessZone in lstLocationAccessZone)
//                    {
//                        var lstLocationAccessZoneUri = _locationAccessZoneService.Get(locationAccessZone.Id).FirstOrDefaultAsync().Result.LocationAccessZoneUri.ToList();
//                        foreach (var locationAccessZoneUri in lstLocationAccessZoneUri)
//                            if (locationAccessZoneUri.UriTypeId == 1)
//                                lstVirtualPath.Add(hostPath + "/Videos" + locationAccessZoneUri.Value);
//                    }
//                }
//            }
//            return lstVirtualPath;
//        }
//        public List<Guid> GetLocationId(int fileTypeId)
//        {
//            var lstLocationId = new List<Guid>();
//            var hostName = System.Net.Dns.GetHostName();
//            var dataModel = _storageService.GetByName(hostName).FirstOrDefault();
//            foreach (var location in dataModel.Locations)
//            {
//                if (location.FileTypeId == fileTypeId)
//                {
//                    lstLocationId.Add(location.Id);
//                }
//            }
//            return lstLocationId;
//        }
//        public async Task<int> CreateFileInfo(FileUploadViewModel viewModel)
//        {
//            int result = 0;
//            //Neu la text
//            if (viewModel.TextContent != null && viewModel.TextContent != "")
//            {
//                var fileModel = new ApplicationCore.Entities.File()
//                {
//                    FileTypeId = (int)viewModel.FileTypeId,
//                    FileContents = new FileContent()
//                    {
//                        Content = viewModel.TextContent
//                    }
//                };
//                try
//                {
//                    result = await _fileService.Create(fileModel);
//                }
//                catch (Exception ex)
//                {
//                    throw ex;
//                }
//            }
//            //Neu la file khac
//            else
//            {
//                int i = 0;
//                var lstFileDetail = new List<FileDetail>();
//                foreach (var formFile in viewModel.Files)
//                {
//                    var lstFileDetailLocations = new List<FileDetailLocation>();
//                    foreach (var locationId in GetLocationId((int)viewModel.FileTypeId))
//                    {
//                        lstFileDetailLocations.Add(new FileDetailLocation()
//                        {
//                            LocationId = locationId,
//                            FileName = formFile.FileName
//                        });
//                    }
//                    lstFileDetail.Add(new FileDetail()
//                    {
//                        Index = i,
//                        FileDetailLocations = lstFileDetailLocations
//                    });
//                    i++;
//                }
//                var lstVersion = new List<ApplicationCore.Entities.Version>
//            {
//                new ApplicationCore.Entities.Version
//                {
//                    AssetId = viewModel.AssetId,
//                    Versions= (int)viewModel.Version
//                }
//            };
//                var lstScene = new List<Scene>
//            {
//                new Scene
//                {
//                    Versions = lstVersion
//                }
//            };
//                var lstOrigin = new List<Origin>
//                { new Origin
//                {
//                    Scenes = lstScene
//                }
//                };
//                var fileModel = new ApplicationCore.Entities.File()
//                {
//                    FileTypeId = (int)viewModel.FileTypeId,
//                    FileInStorages = new FileInStorage()
//                    {
//                        FileDetails = lstFileDetail
//                    },
//                    Origins = lstOrigin
//                };
//                try
//                {
//                    result = await _fileService.Create(fileModel);
//                    result = -1;
//                }
//                catch (Exception ex)
//                {
//                    throw ex;
//                }
//            }
//            return result;
//        }
//        public async Task<JsonResponse> Upload(FileUploadViewModel viewModel)
//        {
//            var lstFilePath = GetVirtualDirectory((int)viewModel.FileTypeId);
//            if (viewModel.TextContent.Length > 0)
//            {

//            }
//            else
//            {
//                long size = viewModel.Files.Sum(f => f.Length);

//                // full path to file in temp location            
//                foreach (var filePath in lstFilePath)
//                {
//                    try
//                    {
//                        string savePath = filePath;
//                        foreach (var formFile in viewModel.Files)
//                        {
//                            if (formFile.Length > 0)
//                            {
//                                var fullPath = Path.Combine(filePath, formFile.FileName);
//                                using (var stream = new FileStream(fullPath, FileMode.Create))
//                                {
//                                    await formFile.CopyToAsync(stream);
//                                }
//                            }
//                        }
//                        return new JsonResponse("OK", "Upload Success " + viewModel.Files.Count + " file(s), size: " + size + ", in " + savePath);
//                    }
//                    catch
//                    {
//                        continue;
//                    }
//                }
//            }
//            return new JsonResponse("ERROR", "Upload files Fail!");
//        }
//        public async Task<int> CreateMedia(Guid assetId)
//        {
//            var result = 0;
//            var lstVersion = new List<ApplicationCore.Entities.Version>
//            {
//                new ApplicationCore.Entities.Version
//                {
//                    AssetId = assetId
//                }
//            };
//            var lstScene = new List<Scene>
//            {
//                new Scene
//                {
//                    Versions = lstVersion
//                }
//            };
//            var dataModel = new Origin()
//            {
//                Scenes = lstScene
//            };

//            try
//            {
//                result = await _originService.Create(dataModel);
//            }
//            catch (Exception)
//            {
//                result = 0;
//                throw;
//            }
//            return result;
//        }
//        public List<string> GetVirtualDirectoryForPreviewing(Guid FileId)
//        {
//            var fileModel = _fileService.Get(FileId).FirstOrDefault();
//            var result = GetVirtualDirectory(fileModel.FileTypeId);
//            return result;
//        }
//        public async Task<List<Guid>> GetFileIdFromSceneId(Guid SceneId)
//        {
//            var lstScene = await _sceneService.Get(SceneId).ToListAsync();
//            var lstFileId = lstScene.Select(a => a.SceneFiles.Select(p => p.FileId).ToList()).FirstOrDefault();
//            return lstFileId;
//        }
//    }
//}
