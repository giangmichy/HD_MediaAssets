define(['jquery', 'kendo.all.min', 'kendo.aspnetmvc.min'], function () {
    var MAM = {
        configs: {
            columns: [],
            settings: {
                selectFirstRow: true,
                dataItemId: "",
            },
            filterData: function () {
                return {};
            },
            filterVal: 0,
            createdDate: null,
            broadcastDate: null,
            startDate: null,
            endDate: null,
            startBroadcastDate: null,
            endBroadcastDate: null
        },
        init: function (configs) {
            //console.log(this);
            var _this = MAM;
            $.extend(_this.configs, configs)
            $.extend(_this.configs.settings, configs.settings);
            _this.initGrid();
            _this.bindEvents();
        },
        initGrid: function () {
            var _this = MAM;
            var grid = $("#asset-grid").kendoGrid({
                dataSource: {
                    transport: {
                        read: {
                            url: "MAM/Content/GetAllAssetForGrid",
                            dataType: "JSON",
                            type: "POST",
                            data: _this.configs.filterData// { filterText: _this.configs.filterText, filterVal: _this.configs.filterVal, createdDate: _this.configs.createdDate, broadcastDate: _this.configs.broadcastDate, startDate: _this.configs.startDate, endDate: _this.configs.endDate, startBroadcastDate: _this.configs.startBroadcastDate, endBroadcastDate: _this.configs.endBroadcastDate }
                        }
                    },
                    schema: {
                        model: {
                            id: 'Id',
                            fields: {
                                Code: { type: "string" },
                                Duration: { type: "number" },
                                Archived: { type: "bool" },
                                CreatedDate: { type: "date" },
                                BroadcastDate: { type: "date" }
                            }
                        },
                        data: "Data",
                        total: "Total"
                    },
                    serverPaging: true,
                    serverFiltering: true,
                    serverSorting: true,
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
                    },
                    sort: [
                        {
                            field: "CreatedDate", dir: "desc"
                        }]
                },
                columns: _this.configs.columns,
                //selectable: window.mobileAndTabletCheck() ? "single, row" : "multiple, row",
                dataBound: _this.onGridBound,
                dataBinding: function (e) {
                    var _this = MAM;
                    if (typeof (_this.configs.gridBinding) == "function") {
                        _this.configs.gridBinding(e);
                    }
                },
                change: _this.onGridChange,
                sortable: {
                    mode: "multiple",
                    allowUnsort: true,
                    showIndexes: true
                },
                resizable: true,
                filterable: {
                    mode: "row"
                },

                mobile: "true",
                columnMenu: true,
                pageable: {
                    pageSize: 20,
                    refresh: true,
                    pageSizes: [10, 15, 20, 25, 30, 50],
                    buttonCount: 5
                },
                settings: {
                    selectFirstRow: _this.configs.settings.selectFirstRow,
                    dataItemId: _this.configs.settings.dataItemId,
                },
            }).data("kendoGrid");
            $("#asset-grid").on("change", "#selectAllContent", function (e) {
                if ($(this).is(":checked")) {
                    $("tr", grid.content).addClass("k-state-selected");
                    grid.select("tr.k-state-selected");
                } else {
                    $("#asset-grid tr").removeClass("k-state-selected");
                    $('tr').find('[type=checkbox]').prop('checked', false);
                    
                }
            });
        },
        onGridBound: function (e) {
            var grid = this;

            var dataItems = grid.dataSource.data();
            console.log("onGridBound: ", dataItems, grid.options.settings.dataItemId);

            document.loadDetails = true;
            grid.options.settings.lastBound = new Date();
            document.nonBlockUI = false;
            if (grid.options.settings.dataItemId != '') {
                var item = grid.dataSource.get(grid.options.settings.dataItemId);
                console.log("item", item);
                if (item) {
                    document.loadDetails = grid.options.settings.loadDetails || false;
                    grid.select("tr[data-uid='" + item.uid + "']");
                    console.log("Check 0");
                    LoadContentDetails(grid.options.settings.dataItemId,null);
                }
            }
            else
                if ((grid.dataSource.at(0) && grid.options.settings.selectFirstRow) || dataItems.length == 1) {
                    var uid = grid.dataSource.at(0).uid;
                    grid.select("tr[data-uid='" + uid + "']");
                }

            //grid.options.settings.dataItemId = ''; // clear
            var _this = MAM;
            if (typeof (_this.configs.gridBound) == "function") {
                _this.configs.gridBound(e);
            }
        },
        onGridChange: function (arg) {
            var grid = arg.sender;
            var _this = MAM;
            $('tr', grid.lockedTable).find('.selectable [type=checkbox]').prop('checked', false);
            $('tr.k-state-selected', grid.lockedTable).find('.selectable [type=checkbox]').prop('checked', true);

            $("#asset-grid tbody [draggable]").removeAttr("draggable");
            $("#asset-grid tbody tr.k-state-selected").attr("draggable", "true");

            
            console.log("onGridChange", this, document.loadDetails);
            var select = this.select();
            var selectedData = [];
            var selectedId = [];
            for (var i = 0; i < select.length; i++) {
                var selected = grid.dataItem(select[i]);
                if (selectedId.indexOf(selected.Id) == -1) {
                    selectedId.push(selected.Id);
                    selectedData.push(selected);
                }
            }
            if (document.loadDetails && selectedData.length == 1) {
                var selected = selectedData[0];
                LoadContentDetails(selected.id, selected.ContentTypeId);
            } else if (document.loadDetails) {
                if (new RegExp('[/]{0,1}MAM/Content/Index/[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}', 'i').test(document.URL.toLowerCase())) {                    
                    LoadContentDetails(null,null);
                }
            }
            document.loadDetails = true;
            if (select.length > 0) {
                var selectid = grid.dataItem(select[0]);
                grid.options.settings.dataItemId = selectid.Id;
            }
            if (typeof (_this.configs.gridChange) == "function") {
                _this.configs.gridChange(arg);
            }
        },
        bindEvents: function () {
            var grid = $("#asset-grid").data("kendoGrid");

            $("#asset-grid").on('click', 'tbody tr', function (e) {
                console.log("click", e);
                var row = $(this).closest("tr");
                var idx = row.index();
                if (e.ctrlKey || e.metaKey) {
                } else {
                    $(".k-state-selected", "#asset-grid").removeClass("k-state-selected");
                }
                grid.select(`tr:eq(${idx})`);

            });

            $(grid.lockedTable).on("click", ".selectable", function (e) {
                e.stopPropagation();
            });
            $(grid.lockedTable).on("change", ".selectable .checkbox", function (e) {
                e.stopPropagation();
                var row = $(e.target).closest("tr");

                if (row.hasClass("k-state-selected")) {
                    var itemToRemove = grid.dataItem(row);
                    console.log("unchecked", itemToRemove);
                    var selected = grid.select();
                    selected = $.grep(selected, function (x) {
                        var currentItem = grid.dataItem(x);
                        return itemToRemove.id != currentItem.id
                    })

                    $(".k-state-selected", "#asset-grid").removeClass("k-state-selected");

                    grid.select(selected);
                } else {
                    var idx = $(e.target).closest("tr").index();
                    console.log("checked", idx);

                    grid.select(`tr:eq(${idx})`);
                }
            });

        },
        filterData: function (data) {
            var grid = $("#asset-grid").data("kendoGrid");
            var dataSource = grid.dataSource;
            dataSource.read(data);
        },
        getSelectedItem: function () {
            var grid = $("#asset-grid").data("kendoGrid");
            var selectedItem = grid.dataItem(grid.select());
            return selectedItem;
        },
        getSelectedItems: function () {
            var grid = $("#asset-grid").data("kendoGrid");
            var selected = grid.select();

            var items = [];
            var itemIds = [];
            if (selected.length > 0) {
                var data = grid.dataSource.view();
                for (var i = 0; i < selected.length; i++) {
                    var item = data[$(selected[i]).index()];
                    if (item && itemIds.indexOf(item.Id) == -1) {
                        items.push(item);
                        itemIds.push(item.Id);
                    }
                }
            }

            return items;
        }
    };

    function LoadContentDetails(id, contentTypeId) {

        console.log("ContentType id");
        console.log(contentTypeId);
        $("#channelFilter").removeAttr("disabled");
        var url = "MAM/Content/" + (id ? "Index/" + id : "Index");

        if (!(new RegExp(url, 'i').test(document.URL.toLowerCase()))) {
            if ($("#detail-partial").is(":hidden")) {
                $("#detail-partial").show();
                $("#asset-grid").data("kendoGrid").resize();
            }
            $("#detail-partial").load("MAM/Content/" + "Detail/" + id + "?ContentTypeId=" + contentTypeId, function () {
                $("#detail-partial").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
                if (window.mobileCheck()) {
                    $('#rootDiv').parent().animate({ scrollTop: 0 }, 200);
                }
            });
            var _this = MAM;
            var stateObj = { id: id };
            var str = "";
            for (var key in _this.configs.routeArgs) {
                if (str != "") {
                    str += "&";
                }
                str += key + "=" + encodeURIComponent(_this.configs.routeArgs[key]);
            }
            url += "?" + str;

            history.pushState(stateObj, "Content Management", url);
        }
    }
    return {
        init: MAM.init,
        filter: MAM.filterData,
        getSelectedItem: MAM.getSelectedItem
    };
});