define(['jquery', 'kendo.all.min'], function () {
	
	var makeTreeList = {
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
				id: 'Id',
				parentId: 'ParentId',
				fields: {
					ParentId: { field: "ParentId", nullable: true }
				}

			},
			settings: {
				selectFirstRow: true,
				dataItemId: "",
			},
			sort: [],
			function: {
				onChange: function () {

				},
				detailInit: null,
				customOnBound: function (e) {

				},
			},
		},
		init: function (configs) {
			console.log("This in makeGrid.init: ", this);
			var _this = makeTreeList;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.initTree();
			_this.bindCreateButtonClick();
			_this.configs.function.onChange = function () { }; // clean affter init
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
						data: "Data",
						total: "Total"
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
					},
					sort: _this.configs.sort
				},
				columns: _this.configs.columns,
				dataBound: _this.onBound,
				change: _this.configs.function.onChange,
				selectable: 'single',
				pageable: {
					pageSize: 2
				},
				sortable: true,
				resizable: true,
				settings: {
					selectFirstRow: _this.configs.settings.selectFirstRow,
					dataItemId: _this.configs.settings.dataItemId,
				},

			});
		},
		onBound: function () {
			var treeList = this;
			var rows = $("tr.k-treelist-group", treeList.tbody);
			$.each(rows, function (idx, row) {
				treeList.expand(row);
			});

			var tree = this;
			var dataItems = tree.dataSource.data();
			console.log("dataItems: ", dataItems);

			if (tree.options.settings.dataItemId != '') {
				for (i = 0; i < dataItems.length; i++) {
					var dataItem = dataItems[i];
					if (dataItem.id == tree.options.settings.dataItemId) {
						tree.select($("tr[data-uid='" + dataItem.uid + "']"));
						break;
					}
				}
			}
			else
				if (tree.dataSource.at(0) && tree.options.settings.selectFirstRow || dataItems.length == 1) {
					var uid = tree.dataSource.at(0).uid;
					tree.select($("tr[data-uid='" + uid + "']"));
				}

			tree.options.settings.dataItemId = ''; // reset

			var url = makeTreeList.configs.url;

			$("button.delete").bind("click", function () {
				if ($(this).hasClass("disabled")) {
					return false;
				}
				$("#modal .modal-content").load(url.area + '/' + url.controller + '/' + url.delete + '/' + this.dataset.id, function (response, status, xhr) {

					if (status == 'success') {
						$("#modal .modal-content").html(response);
						$("#modal").modal("show");
					}
				});
			});

			$("button.edit").bind("click", function () {
				if ($(this).hasClass("disabled")) {
					return false;
				}
				$.get(url.area + '/' + url.controller + '/' + url.edit + '/' + this.dataset.id, function (response, status, xhr) {
					if (status == 'success') {
						$("#modal .modal-content").html(response);
						$("#modal").modal("show");
					}
				});
			});


		},
		bindCreateButtonClick: function () {

			var url = makeTreeList.configs.url;

			$("button.create").bind("click", function () {
				$("#modal .modal-content").load(url.area + '/' + url.controller + '/' + url.create + '/', function () {

					$("#modal").modal("show");
				});
			});

		},
	};
	return {
		init: makeTreeList.init
	}
});