define(['jquery', 'kendo.all.min', 'kendo.aspnetmvc.min'], function ($) {
	var makeGrid = {
		configs: {
			url: {
				area: "Manager",
				controller: "Home",
				getAll: "GetAll",
				delete: "Delete",
				create: "Create",
				edit: "Edit",
				viewEvidence: "ViewEvidence",
				id: ""
			},
			function: {
				onChange: function () {

				},
				detailInit: null,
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
				viewEvidence: ".viewEvidence"
			},
			model: {
				id: 'Id',
				fields: {
				}
			},
			data: {},
			columns: [],
			group: [],
			sort: [],
			settings: {
				selectFirstRow: true,
				pageSize: 10,
				groupable: false,
				dataItemId: "",
				serverSorting: true,
			}
		},
		init: function (configs) {
			var _this = makeGrid;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.initGrid();
			_this.bindCreateButtonClick();
			_this.configs.function.detailInit = function () { }; // clear after init 
			_this.configs.function.onChange = function () { };
			_this.configs.settings.groupable = false;
		},
		initGrid: function () {
			var _this = this;
			var url = _this.configs.url;
			var DOMid = _this.configs.DOMid;
			var DOMclass = _this.configs.DOMclass;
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
						data: "Data",
						total: "Total"
					},
					serverGrouping: true,
					serverPaging: true,
					serverSorting: _this.configs.settings.serverSorting,
					serverFiltering: true,
					type: "aspnetmvc-ajax",
					error: function (e) {
						switch (e.xhr.status) {
							case 401: // unauthorize
								alert(_localizer["Session timeout, please login again!"]);
								var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
								location.replace(returnUrl);
								break;
							case 500: // inner server error
								alert(_localizer["Internal Server Error"]);
								break;
							case 404: // Not Found
								alert(_localizer["Not Found"]);
								break;
							case 403: // unauthenticaion
								alert(_localizer["Not have perrmission"]);
								break;
						}
					},
					group: _this.configs.group,
					sort: _this.configs.sort
				},
				detailInit: _this.configs.function.detailInit,
				columns: _this.configs.columns,
				dataBound: _this.onGirdBound,
				change: _this.configs.function.onChange,
				selectable: 'single',

				pageable: {
					pageSize:  _this.configs.settings.pageSize,
					pageSizes: [10, 20, 50, 100, 1000, 10000],
					refresh: true
				},
				sortable: true,
				resizable: true,
				groupable: _this.configs.settings.groupable,
				//		filterable: true,
				//	navigatable: true,
				link: {
					create: url.area + '/' + url.controller + '/' + url.create + '/' + url.id,
					delete: url.area + '/' + url.controller + '/' + url.delete,
					edit: url.area + '/' + url.controller + '/' + url.edit,
					viewEvidence: url.area + '/' + url.controller + '/' + url.viewEvidence,
					entity: DOMclass.entity,
				},
				settings: {
					selectFirstRow: _this.configs.settings.selectFirstRow,
					dataItemId: _this.configs.settings.dataItemId,
				},
				noRecords: {
					template: _localizer["No data available"]
				},

			});

			_this.configs.columns = [];
		},
		onGirdBound: function () {
			var _this = makeGrid;
			var grid = this;
			var dataItems = grid.dataSource.data();
			console.log("dataItems: ", dataItems);
			if (grid.options.settings.dataItemId != '') {
				for (i = 0; i < dataItems.length; i++) {
					var dataItem = dataItems[i];
					if (dataItem.id == grid.options.settings.dataItemId) {
						grid.select("tr[data-uid='" + dataItem.uid + "']");
						break;
					}
				}
			}
			else
				if (grid.dataSource.at(0) && grid.options.settings.selectFirstRow || dataItems.length == 1) {
					var uid = grid.dataSource.at(0).uid;
					grid.select("tr[data-uid='" + uid + "']");
				}

			$("button.delete" + grid.options.link.entity).bind("click", function (e) {
				if ($(this).hasClass("disabled")) {
					return false;
				}
				$("#modal .modal-content").load(grid.options.link.delete + '/' + this.dataset.id, function (response, status, xhr) {
					if (status == 'success') {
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
					if (status == 'success') {
						$("#modal .modal-content").html(response);
						$("#modal").modal("show");
					}
				});
			});
			_this.configs.function.customOnBound(grid);
			//     _this.configs.function.customOnBound = function () { }; // reset
			_this.configs.data = {}; // reset
			grid.options.settings.dataItemId = ''; // reset
		},
		bindCreateButtonClick: function () {
			var _this = this;
			var url = _this.configs.url;
			var DOMclass = _this.configs.DOMclass;
			var link = url.area + '/' + url.controller + '/' + url.create + '/' + url.id;
			var domSelect = "button" + DOMclass.create + DOMclass.entity;

			$(domSelect).attr('data-link', link).bind("click", function () {
				if ($(this).hasClass("disabled")) {
					return false;
				}
				$("#modal .modal-content").load(this.dataset.link, function () {

					$("#modal").modal("show");
				});
			});

		},
	};
	return {
		init: makeGrid.init
	}
});
