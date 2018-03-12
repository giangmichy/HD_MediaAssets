define(['jquery', 'kendo.all.min', 'kendo.aspnetmvc.min'], function ($) {
	var makeGrid = function () {
		var _this = this;
		this.configs = {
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
		};
		this.init = function (configs) {
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.initGrid(_this.configs);
			_this.bindCreateButtonClick(_this.configs);
		};
	};
	makeGrid.prototype = {
		initGrid: function (configs) {
			var url = configs.url;
			var DOMid = configs.DOMid;
			var DOMclass = configs.DOMclass;
			$("#" + DOMid.grid).kendoGrid({
				dataSource: {
					transport: {
						read: {
							url: url.area + '/' + url.controller + '/' + url.getAll,
							dataType: "JSON",
							type: "GET",
							data: configs.data
						}
					},
					schema: {
						model: configs.model,
						data: "Data",
						total: "Total"
					},
					serverGrouping: true,
					serverPaging: true,
					serverSorting: configs.settings.serverSorting,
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
					group: configs.group,
					sort: configs.sort
				},
				detailInit: configs.function.detailInit,
				columns: configs.columns,
				dataBound: onGirdBound,
				change: configs.function.onChange,
				selectable: 'single',

				pageable: {
					pageSize: configs.settings.pageSize,
					pageSizes: [10, 20, 50, 100, 1000, 10000],
					refresh: true
				},
				sortable: true,
				resizable: true,
				groupable: configs.settings.groupable,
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
					selectFirstRow: configs.settings.selectFirstRow,
					dataItemId: configs.settings.dataItemId,
				},
				noRecords: {
					template: _localizer["No data available"]
				},

			});
			function onGirdBound() {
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
				//	customOnBound(grid);
			};
		},
		bindCreateButtonClick: function (configs) {
			var url = configs.url;
			var DOMclass = configs.DOMclass;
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
	}
	var module = new makeGrid();
	return {
		init: module.init, // export one instance
		make: makeGrid // use new construct
	}
});
