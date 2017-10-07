define(['jquery', 'kendo.core.min', 'kendo.grid.min', 'kendo.aspnetmvc.min'], function () {
    var MAM = {
        configs: {
            columns: [],
        },
        init: function (configs) {
            console.log(this);
            var _this = MAM;
            $.extend(_this.configs, configs)
            _this.initGrid();
            _this.bindEvents();
        },
        initGrid: function () {
            var _this = MAM;
            $("#asset-grid").kendoGrid({
                dataSource: {
                    transport: {
                        read: {
                            url: "Content/Asset/GetAllAssetForGrid",
                            dataType: "JSON",
                            type: "GET"
                        }
                    },
                    schema: {
                        model: {
                            id: 'id',
                            fields: {
                                blockDuration: { type: "number" },
                                createTime: { type: "date" },
                                approve: { type: "bool" },
                                approveEndDate: { type: "date" },
                            }
                        },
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
                selectable: "single",
                dataBound: _this.onGirdBound,
                change: _this.onGirdChange,
                sortable: true,
                pageable: {
                    pageSize: 10
                }

            });

        },
        onGirdBound: function () {
            var grid = this;
            console.log(grid.dataSource.data());
            if (grid.dataSource.at(0)) {
                var uid = grid.dataSource.at(0).uid;
                grid.select("tr[data-uid='" + uid + "']");
            }
        },
        onGirdChange: function (arg) {
            var grid = arg.sender;
            var selected = grid.dataItem(this.select());
            $("#detail-partial").load("Content/Asset/" + "Detail/" + selected.id);
        },
        bindEvents: function () {

        }
    };
    return {
        init: MAM.init
    };
});