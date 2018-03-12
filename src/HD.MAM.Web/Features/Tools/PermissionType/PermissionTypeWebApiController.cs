using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using HD.TVAD.Entities.Entities.Security;
using HD.TVAD.Entities.Repositories;
using HD.TVAD.Web.Features.Tools.PermissionType.Models;
using HD.TVAD.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Features.Tools.PermissionType
{
    [Area("Tools")]
    [Route("api/tools/[controller]/[action]")]
    public class PermissionTypeWebApiController : Controller
    {
        private readonly IRepository<HD.TVAD.Entities.Entities.Security.PermissionType> _permisionTypeRepository;
        private readonly IRepository<PermissionTypeValue> _permissionTypeValueRepository;
        private readonly IStringLocalizer<PermissionTypeWebApiController> _localizer;

        public PermissionTypeWebApiController(IRepository<HD.TVAD.Entities.Entities.Security.PermissionType> permisionTypeRepository,
            IRepository<PermissionTypeValue> permissionTypeValueRepository,
            IStringLocalizer<PermissionTypeWebApiController> localizer)
        {
            _permisionTypeRepository = permisionTypeRepository;
            _permissionTypeValueRepository = permissionTypeValueRepository;
            _localizer = localizer;
        }

        [HttpGet]
        public object Get(DataSourceLoadOptions loadOptions)
        {
            var query = _permisionTypeRepository.Datas
                .Select(p => new PermissionTypeModel
                {
                    id = p.Id,
                    name = p.Name,
                    displayName = p.DisplayName,
                    selectCommand = p.SelectCommand,
                    displayOrder = p.DisplayOrder,
                    needTranslate = p.NeedTranslate
                });

            return DataSourceLoader.Load(query, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Post(string values)
        {
            try
            {
                var model = new PermissionTypeModel();
                JsonConvert.PopulateObject(values, model);

                if (!TryValidateModel(model))
                    return BadRequest(ModelState.GetFullErrorMessage());

                if (_permisionTypeRepository.Datas.Any(t => t.Name == model.name))
                    throw new Exception(string.Format(_localizer["Permission type {0} has exists"].Value, model.name));

                var newType = new HD.TVAD.Entities.Entities.Security.PermissionType
                {
                    Name = model.name,
                    DisplayName = model.displayName,
                    SelectCommand = model.selectCommand,
                    DisplayOrder = model.displayOrder,
                    NeedTranslate = model.needTranslate
                };

                await _permisionTypeRepository.InsertAsync(newType);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put(Guid key, string values)
        {
            try
            {
                var pType = _permisionTypeRepository.Datas.Find(key);
                var model = new PermissionTypeModel
                {
                    id = pType.Id,
                    name = pType.Name,
                    displayName = pType.DisplayName,
                    selectCommand = pType.SelectCommand,
                    displayOrder = pType.DisplayOrder,
                    needTranslate = pType.NeedTranslate
                };
                JsonConvert.PopulateObject(values, model);

                if (!TryValidateModel(model))
                    return BadRequest(ModelState.GetFullErrorMessage());

                if (_permisionTypeRepository.Datas.Any(t => t.Id != key && t.Name == model.name))
                    throw new Exception(string.Format(_localizer["Permission type {0} has exists"].Value, model.name));

                pType.Name = model.name;
                pType.DisplayName = model.displayName;
                pType.SelectCommand = model.selectCommand;
                pType.DisplayOrder = model.displayOrder;
                pType.NeedTranslate = model.needTranslate;

                await _permisionTypeRepository.UpdateAsync(pType);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid key)
        {
            try
            {
                var pType = _permisionTypeRepository.Datas.Find(key);

                await _permisionTypeRepository.DeleteAsync(pType);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public object GetPermissionTypeValues(Guid? typeId, DataSourceLoadOptions loadOptions)
        {
            try
            {
                var query = _permissionTypeValueRepository.Datas
                    .Where(t => t.TypeId == typeId)
                    .Select(v => new PermissionTypeValueModel
                    {
                        id = v.Id,
                        typeId = v.TypeId,
                        parentId = v.ParentId,
                        name = v.Name,
                        displayName = v.DisplayName,
                        index = v.Index
                    });
                return DataSourceLoader.Load(query, loadOptions);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public object GetPermissionValueParentCanSet(Guid typeId, Guid? valueId, DataSourceLoadOptions loaderOption)
        {
            var query = _permissionTypeValueRepository.Datas
                .Where(m => m.TypeId == typeId && (valueId == null || (m.Id != valueId && m.ParentId != valueId)))
                .Select(m => new PermissionTypeValueModel()
                {
                    id = m.Id,
                    parentId = m.ParentId,
                    name = m.Name,
                    displayName = m.DisplayName,
                    index = m.Index,
                    typeId = typeId
                });
            return DataSourceLoader.Load(query, loaderOption);
        }

        [HttpPost]
        public async Task<IActionResult> PostValue(string values)
        {
            try
            {
                var model = new PermissionTypeValueModel();
                JsonConvert.PopulateObject(values, model);

                if (!TryValidateModel(model))
                    return BadRequest(ModelState.GetFullErrorMessage());

                if (_permissionTypeValueRepository.Datas.Any(v => v.TypeId == model.typeId && v.ParentId == model.parentId && v.Name == model.name))
                    throw new Exception(string.Format(_localizer["Permission value {0} has exists"].Value, model.name));

                var newValue = new HD.TVAD.Entities.Entities.Security.PermissionTypeValue
                {
                    TypeId = model.typeId,
                    ParentId = model.parentId,
                    Name = model.name,
                    DisplayName = model.displayName,
                    Index = model.index
                };

                await _permissionTypeValueRepository.InsertAsync(newValue);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> PutValue(Guid key, string values)
        {
            try
            {
                var pValue = _permissionTypeValueRepository.Datas.Find(key);
                var model = new PermissionTypeValueModel
                {
                    id = pValue.Id,
                    typeId = pValue.TypeId,
                    parentId = pValue.ParentId,
                    name = pValue.Name,
                    displayName = pValue.DisplayName,
                    index = pValue.Index
                };
                JsonConvert.PopulateObject(values, model);

                if (!TryValidateModel(model))
                    return BadRequest(ModelState.GetFullErrorMessage());

                if (_permissionTypeValueRepository.Datas.Any(v => v.Id != key && v.TypeId == model.typeId && v.ParentId == model.parentId && v.Name == model.name))
                    throw new Exception(string.Format(_localizer["Permission value {0} has exists"].Value, model.name));

                pValue.ParentId = model.parentId;
                pValue.Name = model.name;
                pValue.DisplayName = model.displayName;
                pValue.Index = model.index;

                await _permissionTypeValueRepository.UpdateAsync(pValue);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        void GetValueChildrens(Guid valueId, List<PermissionTypeValue> lstValues)
        {
            var childrens = _permissionTypeValueRepository.Datas.Where(v => v.ParentId == valueId).ToList();
            if(childrens.Count > 0)
            {
                lstValues.AddRange(childrens);
                childrens.ForEach(c => GetValueChildrens(c.Id, lstValues));
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteValue(Guid key)
        {
            try
            {
                var pValue = _permissionTypeValueRepository.Datas.Find(key);

                List<PermissionTypeValue> lstRemove = new List<PermissionTypeValue>();
                GetValueChildrens(pValue.Id, lstRemove);
                lstRemove.Add(pValue);

                await _permissionTypeValueRepository.DeleteAsync(lstRemove);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
