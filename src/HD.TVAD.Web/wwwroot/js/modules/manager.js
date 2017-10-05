define(['jquery', 'jquery.validate.unobtrusive', 'bootstrap', 'kendo.core.min', 'kendo.aspnetmvc.min', 'kendo.grid.min', 'kendo.treelist.min', 'kendo.notification.min'], function () {

    //	$.validator.setDefaults({ ignore: [] }); // Enable validation for hidden fields

    $.ajaxSetup({
        timeout: 10000,
        error: function (event, request, settings) {
            //debugger;
            switch (event.status) {
                case 401: // unauthorize
                    alert("Session timeout, please login again!");
                    var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
                    location.replace(returnUrl);
                    break;
                case 500: // inner server error
                    alert("Internal Server Error");
                    break;
                case 404: // Not Found
                    alert("Not Found");
                    break;
                case 403: // unauthenticaion
                    alert("Not have perrmission");
                    break;
            }
        }
    });

    $('#modal').on('shown.bs.modal', function () {
        $('#Name').focus();
    });
    $('#modal').on('shown.bs.modal', function () {
        $('#Length').focus();
    });
    $('#modal').on('shown.bs.modal', function () {
        $('#Rate').focus();
    });
    notification = $("#notification").kendoNotification({
        width: "12em",
        //templates: [{
        //	type: "time",
        //		template: "<div style='padding: .6em 1em'>Time is: <span class='timeWrap'>#: time #</span></div>"
        //	}]
    }).data("kendoNotification");

    var settings;
    var manager = {
        configs: {},
        init: function (configs) {
            $.extend(manager.configs, configs);

        },
        common: {
            submitForm: {
                configs: {
                    formId: '',
                    responseCallback: function (response) {
                        console.log(response);
                        if (typeof response === 'object') {
                            if (response.result === "OK") {
                                $("#modal").modal("hide");
                                notification.show(response.message);
                                setTimeout(function () {
                                    if ($(".k-grid").data('kendoGrid')) {
                                        $(".k-grid").data('kendoGrid').dataSource.read();
                                    }
                                    else {
                                        $(".k-treelist").data('kendoTreeList').dataSource.read();
                                    }
                                }, 300);
                            }
                            else {
                                alert(response.message);
                            }
                        }
                        else {
                            alert(response);
                        }
                    }
                },
                init: function (configs) {
                    var _this = manager.common.submitForm;
                    $.extend(_this.configs, configs);
                    _this.parseValidate(_this.configs.formId);
                    _this.bindEvents(_this.configs.formId);
                },
                bindEvents: function (formId) {
                    $('#' + formId).off().on('submit', this.submit);
                },
                parseValidate: function (formId) {
                    var form = $("#" + formId);
                    form.removeData('validator');
                    form.removeData('unobtrusiveValidation');
                    $.validator.unobtrusive.parse(form);
                },
                submit: function (e) {
                    //	e.preventDefault;
                    var form = $(this);

                    if (form.valid()) {
                        $.ajax({
                            url: $(this).attr("action"),
                            type: $(this).attr('method'),
                            data: $(this).serialize(),
                            success: manager.common.submitForm.configs.responseCallback,
                            statusCode: {
                                404: function () {
                                    alert("page not found");
                                },
                                401: function () {
                                    //	alert("Session timeout, please login again!");
                                    //	var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
                                    //	location.replace(returnUrl);
                                }
                            }
                        });
                    }
                    else {
                        //	alert("Try again please!");
                    }
                    return false;
                },
            },
            makeGrid: {
                configs: {
                    url: {
                        area: "Manager",
                        controller: "Home",
                        getAll: "GetAll",
                        delete: "Delete",
                        create: "Create",
                        edit: "Edit",
                        id: "",
                    },
                    function: {
                        onChange: function () {

                        },
                        detailInit: function (e) {
                            //debugger;
                        },
                        customOnBound: function (e) {

                        },
                    },
                    DOMid: {
                        grid: 'grid',
                        editTemplate: 'edit-template'
                    },
                    DOMclass: {
                        entity: "",
                        delete: ".delete",
                        create: ".create",
                        edit: ".edit",
                    },
                    model: {
                        id: 'id',
                        fields: {

                        }

                    },
                    data: {},
                    columns: [],
                },
                init: function (configs) {
                    console.log("This in makeGrid.init: ", this);
                    var _this = manager.common.makeGrid;
                    $.extend(_this.configs.url, configs.url);
                    $.extend(_this.configs.columns, configs.columns);
                    $.extend(_this.configs.DOMid, configs.DOMid);
                    $.extend(_this.configs.DOMclass, configs.DOMclass);
                    $.extend(_this.configs.function, configs.function);
                    $.extend(_this.configs.data, configs.data);
                    $.extend(_this.configs.model, configs.model);
                    _this.initGrid();
                    _this.bindCreateButtonClick();
                    _this.configs.function.detailInit = function () { }; // clear after init 
                    _this.configs.function.onChange = function () { };
                },
                initGrid: function () {
                    var _this = this;
                    var url = _this.configs.url;
                    var DOMid = _this.configs.DOMid;
                    var DOMclass = manager.common.makeGrid.configs.DOMclass;                    
                    $("#" + DOMid.grid).kendoGrid({
                        dataSource: {
                            transport: {
                                read: {
                                    url: url.area + '/' + url.controller + '/' + url.getAll,
                                    dataType: "JSON",
                                    type: "GET",
                                    data: _this.configs.data
                                }
                            },
                            schema: {
                                model: _this.configs.model,
                                data: "data",
                                total: "total"
                            },
                            serverPaging: true,
                            serverFiltering: true,
                            type: "aspnetmvc-ajax",
                            error: function (e) {
                                switch (e.xhr.status) {
                                    case 401: // unauthorize
                                        alert("Session timeout, please login again!");
                                        var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
                                        location.replace(returnUrl);
                                        break;
                                    case 500: // inner server error
                                        alert("Internal Server Error");
                                        break;
                                    case 404: // Not Found
                                        alert("Not Found");
                                        break;
                                    case 403: // unauthenticaion
                                        alert("Not have perrmission");
                                        break;
                                }
                            }
                        },
                        detailInit: _this.configs.function.detailInit,
                        columns: _this.configs.columns,
                        dataBound: _this.onGirdBound,
                        change: _this.configs.function.onChange,
                        selectable: 'single',

                        pageable: {
                            pageSize: 10
                        },
                        sortable: true,
                        resizable: true,
                        //		filterable: true,
                        link: {
                            create: url.area + '/' + url.controller + '/' + url.create + '/' + url.id,
                            delete: url.area + '/' + url.controller + '/' + url.delete,
                            edit: url.area + '/' + url.controller + '/' + url.edit,
                            entity: DOMclass.entity,
                        },
                        noRecords: {
                            template: "No data available"
                        },

                    });

                    _this.configs.columns = [];
                },
                onGirdBound: function () {


                    var grid = this;
                    if (grid.dataSource.at(0)) {
                        var uid = grid.dataSource.at(0).uid;
                        grid.select("tr[data-uid='" + uid + "']");
                    }
                    console.log(grid.dataSource.data());

                    $("button.delete" + grid.options.link.entity).bind("click", function (e) {
                        if ($(this).hasClass("disabled")) {
                            return false;
                        }
                        $("#modal .modal-content").load(grid.options.link.delete + '/' + this.dataset.id, function (response, status, xhr) {
                            if (status === 'success') {
                                $("#modal .modal-content").html(response);
                                $("#modal").modal("show");
                            }
                        });
                    });

                    $("button.edit" + grid.options.link.entity).bind("click", function (e) {
                        if ($(this).hasClass("disabled")) {
                            return false;
                        }
                        $.get(grid.options.link.edit + '/' + this.dataset.id, function (response, status, xhr) {
                            if (status === 'success') {
                                $("#modal .modal-content").html(response);
                                $("#modal").modal("show");
                            }
                        });
                    });

                    $("#context-menu").kendoContextMenu({
                        target: "tr",
                        //	alignToAnchor: true
                        select: function (e) {
                            var trUid = e.target.dataset.uid;
                            var dataItem = grid.dataSource.getByUid(trUid);
                            var action = e.item.dataset.action;
                            switch (action) {
                                case "edit":
                                    $.get(grid.options.link.edit + '/' + dataItem.id, function (response, status, xhr) {
                                        if (status === 'success') {
                                            $("#modal .modal-content").html(response);
                                            $("#modal").modal("show");
                                        }
                                    });
                                    break;
                                case "delete":
                                    $("#modal .modal-content").load(grid.options.link.delete + '/' + dataItem.id, function (response, status, xhr) {
                                        if (status === 'success') {
                                            $("#modal .modal-content").html(response);
                                            $("#modal").modal("show");
                                        }
                                    });
                                    break;

                            }
                            // handle event
                        }
                    });

                    var _this = manager.common.makeGrid;

                    $('.dropdown-toggle').dropdown();

                    _this.configs.function.customOnBound(grid);
                    _this.configs.function.customOnBound = function () { }; // reset

                },
                bindCreateButtonClick: function () {

                    var url = manager.common.makeGrid.configs.url;
                    var DOMclass = manager.common.makeGrid.configs.DOMclass;
                    var link = url.area + '/' + url.controller + '/' + url.create + '/' + url.id;
                    var domSelect = "button" + DOMclass.create + DOMclass.entity;

                    $(domSelect).attr('data-link', link).bind("click", function () {

                        $("#modal .modal-content").load(this.dataset.link, function () {

                            $("#modal").modal("show");
                        });
                    });

                },
            },
            makeTreeList: {
                configs: {
                    url: {
                        area: "Manager",
                        controller: "Home",
                        getAll: "GetAll",
                        delete: "Delete",
                        create: "Create",
                        edit: "Edit",
                    },
                    DOMid: {
                        grid: 'tree-list',
                        editTemplate: 'edit-template'
                    },
                    DOMclass: {
                        delete: "delete",
                        create: "create",
                        edit: "edit",
                    },
                    columns: [],
                    model: {
                        id: 'id',
                        fields: {

                        }

                    },
                },
                init: function (configs) {
                    console.log("This in makeGrid.init: ", this);
                    var _this = manager.common.makeTreeList;
                    $.extend(_this.configs.url, configs.url);
                    $.extend(_this.configs.columns, configs.columns);
                    $.extend(_this.configs.DOMid, configs.DOMid);
                    $.extend(_this.configs.model, configs.model);
                    _this.initTree();
                    _this.bindCreateButtonClick();
                },
                initTree: function () {
                    var _this = this;
                    var url = _this.configs.url;
                    var DOMid = _this.configs.DOMid
                    $("#" + DOMid.grid).kendoTreeList({
                        dataSource: {
                            transport: {
                                read: {
                                    url: url.area + '/' + url.controller + '/' + url.getAll,
                                    dataType: "JSON",
                                    type: "GET"
                                }
                            },
                            schema: {
                                model: _this.configs.model,
                                data: "data",
                                total: "total"
                            },
                            serverPaging: true,
                            serverFiltering: true,
                            type: "aspnetmvc-ajax",
                            error: function (e) {
                                switch (e.xhr.status) {
                                    case 401: // unauthorize
                                        alert("Session timeout, please login again!");
                                        var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
                                        location.replace(returnUrl);
                                        break;
                                    case 500: // inner server error
                                        alert("Internal Server Error");
                                        break;
                                    case 404: // Not Found
                                        alert("Not Found");
                                        break;
                                    case 403: // unauthenticaion
                                        alert("Not have perrmission");
                                        break;
                                }
                            }
                        },
                        columns: _this.configs.columns,
                        dataBound: _this.onGirdBound,
                        selectable: 'single',

                        pageable: {
                            pageSize: 2
                        },
                        sortable: true,
                        resizable: true,

                    });
                },
                onGirdBound: function onGirdBlockBound() {

                    var url = manager.common.makeTreeList.configs.url;

                    $("button.delete").bind("click", function () {
                        $("#modal .modal-content").load(url.area + '/' + url.controller + '/' + url.delete + '/' + this.dataset.id, function (response, status, xhr) {

                            if (status === 'success') {
                                $("#modal .modal-content").html(response);
                                $("#modal").modal("show");
                            }
                        });
                    });

                    $("button.edit").bind("click", function () {
                        $.get(url.area + '/' + url.controller + '/' + url.edit + '/' + this.dataset.id, function (response, status, xhr) {
                            if (status === 'success') {
                                $("#modal .modal-content").html(response);
                                $("#modal").modal("show");
                            }
                        });
                    });

                },
                bindCreateButtonClick: function () {

                    var url = manager.common.makeTreeList.configs.url;

                    $("button.create").bind("click", function () {
                        $("#modal .modal-content").load(url.area + '/' + url.controller + '/' + url.create + '/', function () {

                            $("#modal").modal("show");
                        });
                    });

                },
            }
        }
    };
    return {
        common: manager.common
    }
});
