define(['module/manager', 'knockout', 'kendo.tooltip.min'], function (manager, ko) {

	var spot_approval = {
		configs: {
			url: {
				getAll: "Booking/Spot/" + "GetAllSpot",
			},
			columns: [],
			data: {},
			group: [
				{
					field: "broadcastDate", dir: "asc"
				},
				{
					field: "channelName", dir: "asc"
				},
				{
					field: "timeBandDescription", dir: "asc"
				},
				{
					field: "timeBandSliceDescription", dir: "asc",
				},

			],
		},
		init: function (configs) {
			var _this = spot_approval;
			$.extend(_this.configs.columns, configs.columns);
			$.extend(_this.configs.url, configs.url);
			$.extend(_this.configs.data, configs.data);
			$.extend(_this.configs.group, configs.group);
			_this.initGrid();

		},
		initGrid: function () {
			var _this = spot_approval;
			$("#grid-spot").kendoGrid({
				dataSource: {
					transport: {
						read: {
							url: _this.configs.url.getAll,
							dataType: "JSON",
							type: "GET",
							data: _this.configs.data
						}
					},
					requestStart: function (e) {
						console.time("RequestTime");
						console.time("ToDataBound");
					},
					requestEnd: function (e) {
						console.timeEnd("RequestTime");
					},
					schema: {
						model: {
							id: 'Id',
							fields: {
								broadcastDate: { field: "BroadcastDate", type: "date" },
								timeBandName: { field: "TimeBandName", type: "text" },
								timebandNameToSort: { field: "TimebandNameToSort", type: "text" },
								timeBandId: { field: "TimeBandId", type: "text" },
								timeBandSliceName: { field: "TimeBandSliceName", type: "text" },
								approveOnAir: { field: "ApproveOnAir", type: "bool" },
								positionCost: { field: "PositionCost", type: "bool" },
								position: { field: "Position", type: "number" }, 
								tmpOrder: { field: "TmpOrder", type: "number" },
								index: { field: "Index", type: "number" }, 
								assetCode: { field: "AssetCode", type: "text" },
								assetId: { field: "AssetId", type: "text" },
								assetBlockDuration: { field: "AssetBlockDuration", type: "number" }, 
								bookingAssetType: { field: "BookingAssetType", type: "number" },
								bookingTypeId: { field: "BookingTypeId", type: "number" },
								maxDuration: { field: "MaxDuration", type: "number" },
								spotId: { field: "SpotId", type: "text" },
								spotBookingId: { field: "SpotBookingId", type: "text" },
								contractCode: { field: "ContractCode", type: "text" },
								timeBandDescription: { field: "TimeBandDescription", type: "text" },
								timeBandSliceDescription: { field: "TimeBandSliceDescription", type: "text" },
								channelName: { field: "ChannelName", type: "text" },
								channelId: { field: "ChannelId", type: "text" },
								productName: { field: "ProductName", type: "text" },
								isRealOnAir: { field: "IsRealOnAir", type: "bool" },
								asRunLogId: { field: "asRunLogId", type: "text" },
								mediaCode: { field: "MediaCode", type: "text" },
								onAirTime: { field: "OnAirTime", type: "date" },
								tcIn: { field: "TcIn", type: "text" },
								tcOut: { field: "TcOut", type: "text" },
							}
						},
					//	data: "Data",
					//	total: "Total"
					},
					group: _this.configs.group,
					sort: [
					//	{ field: "approveOnAir", dir: "desc" },
						{ field: "tmpOrder", dir: "asc" },
						{ field: "index", dir: "asc" },
						{ field: "position", dir: "asc" },

					],
					//	serverFiltering: true,

				},
				columns: _this.configs.columns,
			//	selectable: "single",
			//	dataBound: _this.onGridBound,
				resizable: true,
			//	change: onGirdspotBookingChange,
			//	groupable: true,
			//	filterable: true,
			//	sortable: true,
			//	pageable: {
					//pageSize: 2,
			//		refresh: true
				//	}
				noRecords: {
					template: _localizer["No data available"]
				},

			});
		},
	}
	return {
		init: spot_approval.init,
	}
});
