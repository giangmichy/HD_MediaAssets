define(['module/manager', 'kendo.all.min'], function (manager) {

    var contentDetail = {
        configs: {
            contentId: "",
            contentTypeId: "35A26283-44B2-E711-8446-00155D0A2E00",
            contentName: "",
            confirmDelete: ""
        },
        init: function (configs) {
            var _this = contentDetail;
            $.extend(_this.configs, configs);
            _this.bindEvent();
        },
        bindEvent() {
            $("#upload-btn-group a[data-uploadtype]").on("click", contentDetail.openUpload);
            $("#upload-btn").off().on('click', contentDetail.upload);
            $("#ingest-btn").off().on('click', contentDetail.ingest);
            //$("#preview-btn").off().on('click', contentDetail.previewAndApprove);
            $("#delete-btn").off().on('click', contentDetail.delete);
            $("#create-btn").off().on('click', contentDetail.create);
            $("#edit-btn").off().on('click', contentDetail.edit);
            $("#clone-btn").off().on('click', contentDetail.clone);
            $("#viewWorkflow-btn").off().on('click', contentDetail.viewWorkflow);
            $("#viewdoc-btn").off().on('click', contentDetail.viewDocs);
            $("#binasset-btn").off().on('click', contentDetail.manageFiles);
            $("#ingest-content-btn").off().on('click', contentDetail.ingestContent);
            $("#import-excel-btn").off().on('click', contentDetail.importExcel);
        },
        openUpload: function (event) {
            event.preventDefault();
            var name = this.dataset["name"];
            var assettype = this.dataset["assettype"];
            var isoverwrite = this.dataset["isoverwrite"] == "true";
            if (name.indexOf("upload") >= 0) {
                contentDetail.upload(assettype);
            } else {
                contentDetail.ingest(assettype);
            }
        },
        upload: function (assetTypeId) {
            var _this = contentDetail;
            var hdstationWebComponentsUploadWindow;
            function InitUpload(id) {
                function Monitor(condition, callback, timeout, timedoutCallback) {
                    var start = new Date();
                    var monitor = setInterval(function () {
                        if (condition()) {
                            clearInterval(monitor);
                            callback();
                        } else if (new Date() - start > timeout) {
                            clearInterval(monitor);
                            if (typeof timedoutCallback === "function") timedoutCallback();
                        }
                    }, 50);
                }
                hdstationWebComponentsUploadWindow = window.open("", "hdstationWebComponentsUploadWindow", "location=0,width=900,height=610");
                if (hdstationWebComponentsUploadWindow === null) {
                    alert('@Localizer["Cannot open the upload manager window"]');
                    return;
                }
                if (hdstationWebComponentsUploadWindow.document.location.origin !== "null") {
                    if (typeof hdstationWebComponentsUploadWindow.OpenInit === "function") {
                        hdstationWebComponentsUploadWindow.OpenInit(id, assetTypeId);
                    }
                } else {
                    hdstationWebComponentsUploadWindow = window.open(contentDetail.configs.basePath + "MediaAssets/Upload/Upload", "hdstationWebComponentsUploadWindow");
                    $(hdstationWebComponentsUploadWindow).ready(function (event) {
                        Monitor(
                            function () {
                                return typeof hdstationWebComponentsUploadWindow.OpenInit === "function";
                            },
                            function () { hdstationWebComponentsUploadWindow.OpenInit(id, assetTypeId); },
                            15000,
                            function () { alert('Error occurred when open upload') }
                        );
                    }, true);
                    console.log("open upload");
                }

            }
            InitUpload(_this.configs.contentId);
        },
        ingest: function (assetTypeId) {
            var _this = contentDetail;
            var hdstationWebComponentsUploadWindow;
            function InitIngest(id) {
                function Monitor(condition, callback, timeout, timedoutCallback) {
                    var start = new Date();
                    var monitor = setInterval(function () {
                        if (condition()) {
                            clearInterval(monitor);
                            callback();
                        } else if (new Date() - start > timeout) {
                            clearInterval(monitor);
                            if (typeof timedoutCallback === "function") timedoutCallback();
                        }
                    }, 50);
                }
                hdstationWebComponentsUploadWindow = window.open("", "hdstationWebComponentsUploadWindow", "location=0,width=1200,height=620");
                if (hdstationWebComponentsUploadWindow === null) {
                    alert('Cannot open the ingest manager window');
                    return;
                }
                if (hdstationWebComponentsUploadWindow.document.location.origin !== "null") {
                    if (typeof hdstationWebComponentsUploadWindow.OpenInitIngest === "function") {
                        hdstationWebComponentsUploadWindow.OpenInitIngest(id, assetTypeId);
                    }
                } else {
                    hdstationWebComponentsUploadWindow = window.open(contentDetail.configs.basePath + "MediaAssets/Upload/Upload", "hdstationWebComponentsUploadWindow");
                    $(hdstationWebComponentsUploadWindow).ready(function (event) {
                        Monitor(
                            function () {
                                return typeof hdstationWebComponentsUploadWindow.OpenInitIngest === "function";
                            },
                            function () { hdstationWebComponentsUploadWindow.OpenInitIngest(id, assetTypeId); },
                            15000,
                            function () { alert('Error occurred when open ingest') }
                        );
                    }, true);
                    console.log("open ingest");
                }

            }
            InitIngest(_this.configs.contentId);
        },
        viewWorkflow: function () {
            var _this = contentDetail;
            $("#viewWfModal").html("");
            $("#viewWfModal").load(contentDetail.configs.basePath + "workflow/api/" + _this.configs.contentId + "/state?layout=_");
            var height = window.innerHeight;
            $("#viewWfModal").height(height - 200);
            $("#viewWorkflowWindow .modal-header .modal-title").html(contentDetail.configs.viewWorkflowWindowName);
        },
        //previewAndApprove: function () {
        //    var _this = contentDetail;
        //    $('#previewWindow').data("id", _this.configs.contentId);
        //    $('#previewWindow').modal("show");
        //},
        viewDocs: function () {
            var _this = contentDetail;
            $("#viewDocModal").load("MAM/Content/ViewDoc?contentId=" + _this.configs.contentId);
            var height = window.innerHeight;
            $("#viewDocModal").height(height - 200);
        },
        manageFiles: function () {
            var _this = contentDetail;
            var url = "MediaAssets/Assets/Index?contentId=" + _this.configs.contentId;
            window.open(url);
        },
        delete: function () {
            var _this = contentDetail;
            $.ajax(
                {
                    type: 'GET',
                    url: contentDetail.configs.basePath + 'MAM/Content/Delete/' + _this.configs.contentId,
                    //data: { id: contentDetail.configs.contentId },
                    success: function (response) {
                        console.log("get delete form ok");
                        $("#deleteModal .modal-content").html(response);
                        $("#deleteModal").modal("show");
                    },
                    error: function (data) {
                        alert("Can't delete this content! " + data.message);
                        console.log(data);
                    }
                });
        },
        create: function () {
            $("#detail-partial").load(contentDetail.configs.basePath + "MAM/Content/Create?lastContentId=" + contentDetail.configs.contentId + "&contentTypeId=" + contentDetail.configs.contentTypeId, function () {
                $("#detail-partial").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
            });
        },
        clone: function () {
            var _this = contentDetail;
            $().html("");
            $("#contentCloneModal").load(contentDetail.configs.basePath + "MAM/Content/CloneContent?contentId=" + _this.configs.contentId);
            var height = window.innerHeight;
            $("#contentCloneModal").height(height - 200);
            $("#cloneContentWindow").modal("show");
        },
        edit: function () {
            $("#channelFilter").attr("disabled", "");
            $("#detail-partial").load(contentDetail.configs.basePath + "MAM/Content/Edit/" + contentDetail.configs.contentId, function () {
                $("#detail-partial").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
            })
        },
        ingestContent: function () {
            $("#ingestContentModal").load(contentDetail.configs.basePath + "MAM/Content/IngestContent");
            var height = window.innerHeight;
            $("#ingestContentModal").height(height - 200);
            $("#ingestContentWindow").modal("show");
        },
        importExcel: function () {
            var _this = contentDetail;
            $().html("");
            $("#importExcelModal").load(contentDetail.configs.basePath + "MAM/Content/ImportEtere");
            var height = window.innerHeight;
            $("#importExcelModal").height(height - 200);
            $("#importExcelWindow").modal("show");
        }
    }
    return {
        init: contentDetail.init,
    }
});
