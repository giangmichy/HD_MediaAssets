define(['module/manager', 'kendo.tooltip.min'], function (manager) {

	var timeband = {
		configs: {
			columns: [],
		},
		init: function (configs) {

			var _this = timeband;
			$.extend(timeband.configs, configs);
			_this.initGrid();
			_this.bindEvent();

		},
		initGrid: function () {
			var _this = timeband;
			$("#grid-time-band").kendoGrid({
				dataSource: {
					transport: {
						read: {
							url: "Manager/TimeBand/GetAllTimeBand",
							dataType: "JSON",
							type: "GET"
						}
					},
					schema: {
						model: {
							id: 'id',
							fields: {
								startTimeOfDay: { type: "date" }
							}
						},
						data: "data",
						total: "total",
					},
					error: function (e) {
						//TODO: handle the errors
						alert(e.xhr.responseText);
					},
					group: { field: "channelName" },
					serverSorting: true,
					serverFiltering: true,
					type: "aspnetmvc-ajax",
				},
				columns: timeband.configs.columns,
				selectable: "single",
				groupable: true,
				sortable: true,
				dataBound: _this.onBound,
				change: _this.onChange,

				});

		},
		onBound: function () {

			console.log(this.dataSource.data());

			$("button.edit.timeband").bind("click", function () {
				$("#modal .modal-content").load("Manager/TimeBand" + "/Edit/" + this.dataset.id, function () {

					$("#modal").modal("show");
				});
			});
			$("button.delete.timeband").bind("click", function () {
				$("#modal .modal-content").load("Manager/TimeBand" + "/Delete/" + this.dataset.id, function () {

					$("#modal").modal("show");
				});
			});
			$("button.detail.timeband").bind("click", function () {

				location.replace(location.href + "/Detail/" + this.dataset.id);
			});

			var grid = this;
			if (grid.dataSource.at(0))
			{
				var uid = grid.dataSource.at(0).uid;
				grid.select("tr[data-uid='" + uid + "']");
			}


			var tooltip = $(".day-of-week").kendoTooltip({
				//	filter: "span",
				width: 500,
				height: 80,
				position: "top",
				content: function (e) {
					//	debugger;
					var target = e.target; // the element for which the tooltip is shown
					var dayOfWeekInt = target[0].dataset.dayofweek;
					var dayOfWeek = intToDayOfWeek(dayOfWeekInt);
					return kendo.template($("#dayOfWeeks-tooltip-template").html())({
						dayOfWeek: dayOfWeek
					}); // set the element text as content of the tooltip
				}
			});
			var endTimetooltip = $(".endTime").kendoTooltip({
				//	filter: "span",
				width: 200,
				height: 60,
				position: "top",
				content: function (e) {
					//	debugger;
					var target = e.target; // the element for which the tooltip is shown
					return target[0].dataset.tooltip;
				}
			});


		},
		onChange: function (arg) {
			var grid = arg.sender;
			var selected = grid.dataItem(this.select());
			$("#timebandslice").load("Manager/TimeBandSlice/" + "Index/" + selected.id);
		},
		bindEvent: function () {

			$("#btn-add-timeband").bind("click", function () {
				$("#modal .modal-content").load("Manager/TimeBand/Create", function () {

					$("#modal").modal("show");
				});
			});
		},
	}
	return {
		init: timeband.init,
	}
});
