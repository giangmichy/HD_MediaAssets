using HD.MediaAssets.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using HD.MediaAssets.ApplicationCore.Entities;
using Microsoft.Extensions.Options;

namespace HD.MediaAssets.Web.ContentMetadata.Services
{
    public class Business
    {
        private ConfigClass _options;
        private string _connectionString { get; set; }
        public Business(IOptions<ConfigClass> options)
        {
            _options = options.Value;
            _connectionString = _options.ConnString;
        }
        #region Get
        //GET ALL
        public List<ContentMetadataInfo> GetAllMetadataInfo()
        {
            var result = new List<ContentMetadataInfo>(); 
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataInfo";
                    result = db.Query<ContentMetadataInfo>(sqlStr).ToList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public List<ContentMetadataValue> GetAllMetadataValue()
        {
            var result = new List<ContentMetadataValue>(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataValue";
                    result = db.Query<ContentMetadataValue>(sqlStr).ToList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public List<ApplicationCore.Entities.ContentMetadata> GetAllMetadata()
        {
            var result = new List<ApplicationCore.Entities.ContentMetadata>(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadata";
                    result = db.Query<ApplicationCore.Entities.ContentMetadata>(sqlStr).ToList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public List<ContentMetadataType> GetAllMetadataType()
        {
            var result = new List<ContentMetadataType>(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataType";
                    result = db.Query<ContentMetadataType>(sqlStr).ToList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }

        //GET BY ID
        public ContentMetadataInfo GetMetadataInfo(Guid Id)
        {
            var result = new ContentMetadataInfo(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataInfo where Id = @id";
                    result = db.Query<ContentMetadataInfo>(sqlStr, new { id = Id }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public ContentMetadataValue GetMetadataValue(Guid Id)
        {
            var result = new ContentMetadataValue(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataValue where Id = @id";
                    result = db.Query<ContentMetadataValue>(sqlStr, new { id = Id }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public ApplicationCore.Entities.ContentMetadata GetMetadata(Guid Id)
        {
            var result = new ApplicationCore.Entities.ContentMetadata(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadata where Id = @id";
                    result = db.Query<ApplicationCore.Entities.ContentMetadata>(sqlStr, new { id = Id }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        public ContentMetadataType GetMetadataType(Guid Id)
        {
            var result = new ContentMetadataType(); ;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "select * from MediaAssets.ContentMetadataType where Id = @id";
                    result = db.Query<ContentMetadataType>(sqlStr, new { id = Id }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return result;
        }
        #endregion

        #region Create
        public bool CreateContent(){
            return false;
        }
        public bool CreateContentMetadataInfo(ContentMetadataInfoViewModel viewModel)
        {
            var result = false;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "insert into MediaAssets.ContentMetadataInfo (Name, Label, Description, ContentMetadataTypeId, DefaultValue, " +
                        "Mask, Pattern, Disabled, ValueOptionSql, SetValueSql, IsContentField) values (@name, @label, @description, " +
                        "@contentMetadataTypeId, @defaultValue, @mask, @pattern, @disable, @valueOptionSql, @setValueSql, @isContentField)";
                    db.Execute(sqlStr, new
                    {
                        name = viewModel.Name,
                        label = viewModel.Label,
                        description = viewModel.Description,
                        contentMetadataTypeId = viewModel.ContentMetadataTypeId,
                        defaultValue = viewModel.DefaultValue,
                        mask = viewModel.TagAttributes,
                        pattern = viewModel.EnumType,
                        disabled = viewModel.Disabled,
                        valueOptionSql = viewModel.SqlValueOption,
                        setValueSql = viewModel.SqlValueSet,
                        isContentField = viewModel.IsContentField
                    });
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                    throw ex;
                }
            }
            return result;
        }
        public bool CreateContentMetadataValue(ContentMetadataValueViewModel viewModel)
        {
            var result = false;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "insert into MediaAssets.ContentMetadataValue (Label, Value, Description, ContentMetadataInfoId, ParentId) " +
                        "values (@label, @value, @description, @contentMetadataInfoId, @parentId)";
                    db.Execute(sqlStr, new
                    {
                        label = viewModel.Label,
                        value = viewModel.Value,
                        description = viewModel.Description,
                        contentMetadataInfoId = viewModel.ContentMetadataInfoId,
                        parentId = viewModel.ParentId
                    });
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                    throw ex;
                }
            }
            return result;
        }
        #endregion

        #region Update
        public bool UpdateContentMetadataInfo(ContentMetadataInfoViewModel viewModel)
        {
            var result = false;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "update MediaAssets.ContentMetadataInfo set Name =@name, Label=@label, Description=@description, " +
                        "ContentMetadataTypeId=@contentMetadataTypeId, DefaultValue=@defaultValue, " +
                        "Mask=@mask, Pattern=@pattern, Disabled=@disable, ValueOptionSql=@valueOptionSql, SetValueSql=@setValueSql, " +
                        "IsContentField=@isContentField where Id = @id";
                    db.Execute(sqlStr, new
                    {
                        name = viewModel.Name,
                        label = viewModel.Label,
                        description = viewModel.Description,
                        contentMetadataTypeId = viewModel.ContentMetadataTypeId,
                        defaultValue = viewModel.DefaultValue,
                        mask = viewModel.TagAttributes,
                        pattern = viewModel.EnumType,
                        disabled = viewModel.Disabled,
                        valueOptionSql = viewModel.SqlValueOption,
                        setValueSql = viewModel.SqlValueSet,
                        isContentField = viewModel.IsContentField,
                        id = viewModel.Id
                    });
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                    throw ex;
                }
            }
            return result;
        }
        public bool UpdateContentMetadataValue(ContentMetadataValueViewModel viewModel)
        {
            var result = false;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "update MediaAssets.ContentMetadataValue set Label=@label, Value=@value, Description=@description, " +
                        "ContentMetadataInfoId=@contentMetadataInfoId, ParentId=@parentId where Id = @id";
                    db.Execute(sqlStr, new
                    {
                        label = viewModel.Label,
                        value = viewModel.Value,
                        description = viewModel.Description,
                        contentMetadataInfoId = viewModel.ContentMetadataInfoId,
                        parentId = viewModel.ParentId,
                        id = viewModel.Id
                    });
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                    throw ex;
                }
            }
            return result;
        }
        #endregion

        #region Delete
        public bool DeleteContentMetadataInfo(ContentMetadataInfoViewModel viewModel)
        {
            var result = false;
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var sqlStr = "delete from MediaAssets.ContentMetadataInfo Id = @id";
                    db.Execute(sqlStr, new
                    {
                        id = viewModel.Id
                    });
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                    throw ex;
                }
            }
            return result;
        }
        #endregion
    }
}
