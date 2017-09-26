define(['jquery', 'kendo.core.min', 'kendo.grid.min'], function () {
    var MAM = {
        configs: {},
        init: function (configs) {
            console.log(this);
            var _this = MAM;
            _this.initGrid();
            _this.bindEvents();
        },
        initGrid: function () {
            var _this = this;
            $("#grid").kendoGrid({
                dataSource: {
                    transport: {
                        read: {
                            url: "Manager/Asset/GetAllAsset",
                            dataType: "JSON",
                            type: "GET"
                        }
                    },
                    schema: {
                        model: {
                            id: 'Id',
                            fields: {
                                Code: { type: "string" },
                                ProductName: { type: "string" },
                                ProductModel: { type: "string" },
                                BlockDuration: { type: "number" },
                                CreateTime: { type: "datetime" },
                                TypeName: { type: "string" },
                                RegisterName: { type: "string" },
                                ProducerName: { type: "string" },
                                AreaName: { type: "string" },
                                ProductGroupName: { type: "string" },
                                Approve: { type: "bool" },
                                ApproveEndDate: { type: "datetime" },
                                LastProductModel: { type: "string" }                                
                            }
                        },
                        data: "Data",
                        total: "Total"
                    }
                },
                columns: [
                    { field: "Code", title: "Mã băng" },
                    { field: "ProductName", title: "Tên sản phẩm" },
                    { field: "ProductModel", title: "Mẫu sản phẩm" },
                    { field: "BlockDuration", title: "Thời lượng" },
                    { field: "CreateTime", title: "Thời gian tạo" },
                    { field: "TypeName", title: "Thể loại" },
                    { field: "RegisterName", title: "Đơn vị gửi" },
                    { field: "ProducerName", title: "Nhà sản xuất" },
                    { field: "AreaName", title: "Khu vực" },
                    { field: "ProductGroupName", title: "Nhóm sản phẩm" },
                    { field: "Approve", title: "KQ Duyệt" },
                    { field: "ApproveEndDate", title: "Thời hạn duyệt" },
                    { field: "LastProductModelName", title: "Mẫu quảng cáo cũ" },
                    {
                        field: "",
                        title: "Chỉnh sửa",
                        template: kendo.template($("#edit-template").html()),
                        width: "120px"
                    }
                ],
                selectable: "single",
                dataBound: _this.onGirdBound,
                change: _this.onGirdChange,

                pageable: {
                    pageSize: 3
                }

            });

        },
        onGirdBound: function () {

            $("button[role='edit']").bind("click", function () {
                $("#modal .modal-content").load("Manager/Asset/" + this.dataset.id + "/Edit", function () {

                    $("#modal").modal("show");
                });
            });
            $("button[role='delete']").bind("click", function () {
                $("#modal .modal-content").load("Manager/Asset/" + this.dataset.id + "/Delete", function () {

                    $("#modal").modal("show");
                });
            });

            //var grid = this;
            //console.log(grid.dataSource.at(0));
            //var uId = grid.dataSource.at(0).uid;
            //grid.select("tr[data-uid='" + uId + "']");
        },
        onGirdChange: function (arg) {
            var grid = arg.sender;
            var selected = grid.dataItem(this.select());
            $("#tape").load("Manager/Asset/" + "LoadAsset/" + selected.id, function (response) {
                //debugger;
            });
        },
        bindEvents: function () {

            $("#btn-add").bind("click", function () {
                $("#modal .modal-content").load("Manager/Asset/Create", function () {

                    $("#modal").modal("show");
                });
            });


        }
    };
    return {
        init: MAM.init
    };
});