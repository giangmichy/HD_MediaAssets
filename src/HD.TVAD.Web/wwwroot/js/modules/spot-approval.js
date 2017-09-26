define(['module/manager', 'knockout'], function (manager, ko) {

	var spot_approval = {
		configs: {
		},
		init: function (configs) {
			var _this = spot_approval;
			_this.initGrid();
			_this.initBindEvent();

		},
		initGrid: function () {
			var _this = spot_approval;
			$("#grid-spot").kendoGrid({
				dataSource: {
					transport: {
						read: {
							url: "Booking/Spot/" + "GetAllSpot",
							dataType: "JSON",
							type: "GET",
							data: { fromDate: $("#from-date").val(), todate: $("#to-date").val() }
						}
					},
					schema: {
						model: {
							id: 'Id',
							fields: {
								//id: { type: "guid" },
							}
						},
						//data: "Data",
						//total: "Total"
					},
					group: [
						{
							field: "broadcastDate", dir: "desc"
						},
						{
							field: "timeBandName", dir: "asc"
						},
						{
							field: "timeBandSliceName", dir: "asc",
						},

					],
					sort: [
						{ field: "approveOnAir", dir: "desc" },
						{ field: "index", dir: "asc" },

					],
					//	serverFiltering: true,

				},
				columns: [
					{
						field: "broadcastDate", title: "Onair date",
						template: function (dataItem) {
							return kendo.template($('#date-template').html())({ date: dataItem.broadcastDate });
						},
						groupHeaderTemplate: function (dataItem) {
							return kendo.template($('#onAirDate-header-template').html())({ date: dataItem.value });
						},

					},
					{
						field: "timeBandName",
						title: "Timeband",
						width:  "80px",
						groupHeaderTemplate: function (dataItem) {
							return kendo.template($('#timeBand-header-template').html())({ value: dataItem.value });
						},
					},
					{
						field: "timeBandSliceName",
						title: "Slice",
						width: "80px",
						groupHeaderTemplate: function (dataItem) {
							console.log(dataItem.items)
							var total = 0;
							var _uids = [];
							var spotId = "";
							var sliceId = "";
							var timeBandId = "";
							var maxDuration;
							$.each(dataItem.items, function (i, v) {
								if (v.approveOnAir) {
									total = total + v.assetBlockDuration;
								};
								_uids.push({ _uid: v.uid });
								spotId = v.spotId;
								sliceId = v.timeBandSliceId;
								timeBandId = v.timeBandId;
								maxDuration = v.maxDuration;
							});
							var durationPercent = 0;
							durationPercent = Math.floor(total / maxDuration * 100);
							var progressBarClass = "progress-bar-success";
							if (durationPercent > 30 && durationPercent < 50)
								progressBarClass = "progress-bar-info";
							else if (durationPercent > 50 && durationPercent < 80)
								progressBarClass = "progress-bar-warning";
							else if (durationPercent > 80)
								progressBarClass = "progress-bar-danger";
							//debugger;
							var itemsString = JSON.stringify(_uids);
							return kendo.template($('#slice-header-template').html())({
								totalTime: total,
								value: dataItem.value,
								items: itemsString,
								spotId: spotId,
								sliceId: sliceId,
								timeBandId: timeBandId,
								maxDuration: maxDuration,
								durationPercent: durationPercent,
								progressBarClass: progressBarClass,
							});
						},
					},
					{
						field: "approveOnAir", title: "OnAir",
						template: function (dataItem) {
							return kendo.template($("#checkbox-template").html())({
								approve: dataItem.approveOnAir,
								spotId: dataItem.spotId
							})
						},
					},
					{
						field: "positionCost", title: "Position Cost",
						template: function (dataItem) {
							return kendo.template($("#positionCost-template").html())({ checked: dataItem.positionCost })
						},
					},
					{
						field: "position",
						title: "Position Register",
						template: function (dataItem) {
							return kendo.template($("#positionRegister-template").html())({ position: dataItem.position })
						},
					},
					{
						field: "index",
						title: "Position OnAir",
						template: kendo.template($('#position-template').html()),
					},
					{ field: "assetCode", title: "Asset Code" },
					{ field: "assetBlockDuration", title: "Asset Duration" },
					{
						field: "bookingAssetType", title: "Type",
						template: function (dataItem) {
							return kendo.template($('#type-template').html())({ type: dataItem.bookingAssetType });
						}
					},
					{
						field: "approveOnAir",
						title: "Approved",
						template: function (dataItem) {
							return kendo.template($('#approve-template').html())({ approve: dataItem.approveOnAir });
						}
					},
				],
				selectable: "single",
				dataBound: _this.onGridBound,
			//	change: onGirdspotBookingChange,
				groupable: true,
			//	filterable: true,
			//	sortable: true,
				pageable: {
					//pageSize: 2,
					refresh: true
				}

			});
		},
		onGridBound: function () {

			console.log("dataItems:");
			spotDataItems = this.dataSource.data()
			console.log(spotDataItems);
			var grid = this;
			if (SPOT_GRID_CHANGE) //
			{
				$.each(spotDataItems, function (i, spotItem) {
					var itemIndex = spot_approval.util.findRowIndex(spotItem.uid);
					spotItem.index = itemIndex; // reload index
				});
				SPOT_GRID_CHANGE = false;
				grid.dataSource.fetch();
				grid.refresh; // refresh again
			}
			spot_approval.bindEvent();

			this.table.find("tbody > tr:not(.k-grouping-row)").each(function (i, trItem) {
				var spotId = grid.dataSource.getByUid(trItem.dataset.uid).spotId;
				$(trItem).attr('data-spotid', spotId);
				$(trItem).kendoDraggable({
					hint: function (e) {
						var item = $('<div class="k-grid k-widget" style="background-color: DarkOrange; color: black;"><table><tbody><tr>' + e.html() + '</tr></tbody></table></div>');
						return item;
					},
					group: spotId,
				});

				$(trItem).kendoDropTarget({
					group: spotId,
					drop: function (e) {
						var dropTargetUid = $(e.dropTarget[0]).data('uid');
						var currentTargetUid = $(e.draggable.currentTarget[0]).data('uid');
						var grid = $("#grid-spot").data('kendoGrid');
						var dataSource = grid.dataSource;
						var viewItems = dataSource._view;
						var currentTargetIndex = spot_approval.util.findRowIndex(currentTargetUid);
						var dropTargetIndex = spot_approval.util.findRowIndex(dropTargetUid);

						dataSource.getByUid(currentTargetUid).index = dropTargetIndex;
						dataSource.getByUid(dropTargetUid).index = currentTargetIndex;
						SPOT_GRID_CHANGE = true;
						dataSource.fetch();
						grid.refresh();

						spot_approval.util.onUserModifiedGrid(true, spotId);
					}
				});
			});

			//$("button.view-template").each(function (i, v) {
			//	var _button_template = v;
			//	$.ajax({
			//		url: "Manager/Template/GetTemplate",
			//		data: { timeBandId: _button_template.dataset.timebandid },
			//		success: function (response) {
			//			console.log(response);
			//			if (typeof response == 'object') {
			//				var templateItems = response.templateItems;
			//				$(_button_template).empty();
			//				$.each(templateItems, function (i, item) {
			//					var $content = '<span>' + item.name + '  >>  ' + '</span>';
			//					$(_button_template).append($content);
			//				});
			//			}
			//		},
			//		statusCode: {
			//			401: function () {
			//				var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
			//				location.replace(returnUrl);
			//			},
			//		},
			//	});
			//});

		},
		onGridChange: function (arg) {
			var grid = arg.sender;
			var selected = grid.dataItem(this.select());
		},
		util: {
			searchTree:	function (element, matchingUid) {
			if (element.uid == matchingUid) {
				return element;
			} else if (element.items != null) {
				var i;
				var result = null;
				for (i = 0; result == null && i < element.items.length; i++) {
					result = searchTree(element.items[i], matchingUid);
				}
				return result;
			}
			return null;
			},
			findRowIndex: function (rowUid) {
				var grid = $("#grid-spot").data("kendoGrid");
				var rowItem = $("tr[data-uid='" + rowUid + "']");
				var rowIndex = $("tr", grid.tbody).index(rowItem);
				var rowParentIndex = spot_approval.util.searchRowParent(rowUid);
				return rowIndex - rowParentIndex;
			},
			searchRowParent: function (rowUid) {
				var grid = $("#grid-spot").data("kendoGrid");
				var rowItem = $("tr[data-uid='" + rowUid + "']");
				var RowParent = rowItem.prevAll("tr.k-grouping-row")[0];
				var rowParentIndex = $("tr", grid.tbody).index(RowParent);
				return rowParentIndex;
			},
			onUserModifiedGrid: function (changed, spotId) {
				if (changed)
				{
					$("button.save[data-spotid='" + spotId + "']").removeClass("btn-primary-outline").addClass("btn-danger");
				}
				else {
					$("button.save[data-spotid='" + spotId + "']").removeClass("btn-danger").addClass("btn-primary-outline");
				}
			}
		},
		network: {
			saveSpot: function (spotId, spotBookings) {
				$.ajax({
					url: "Booking/Spot/SaveSpot",
					type: 'POST',
					data: { SpotId: spotId, spotBookings: spotBookings }

				}).done(function (response) {
					console.log(response);
					notification.show(response.message);
					if (response.result == 'ok')
					{
						spot_approval.util.onUserModifiedGrid(false, spotId);
					}
				});
			},			
			AddSpotAsset: function (spotId, spotBookings) {
				$.ajax({
					url: "Booking/Spot/AddSpotAsset",
					type: 'POST',
					data: { SpotId: spotId, spotBookings: spotBookings }

				}).done(function (response) {
					console.log(response);
					alert(response.message)
				});
			},
		},
		bindEvent: function () {
			$("button.save").off().on('click', function () {
				var grid = $('#grid-spot').data("kendoGrid");
				console.log("clicked");
				var str = this.dataset.items;
				var items = $.parseJSON(str);
				console.log(items);
				var bookings = [];
				var spotId;
				$.each(items, function (i, item) {
					var spotItem = grid.dataSource.getByUid(item._uid); // get again
					if (spotItem.approveOnAir) {
						bookings.push({
							Id: spotItem.spotBookingId,
							SpotId: spotItem.spotId,
							Index: spotItem.index,
							BookingAssetType: spotItem.bookingAssetType,
							AssetId: spotItem.assetId,
						});
					}
					spotId = spotItem.spotId;
				});
				spot_approval.network.saveSpot(spotId, bookings);
			});

			$("button.download").off().on('click', function () {
				var grid = $('#grid-spot').data("kendoGrid");
				console.log("clicked");
				alert("Not yet support!");
			});

			$("button.send").off().on('click', function () {
				var grid = $('#grid-spot').data("kendoGrid");
				console.log("clicked");
				alert("Not yet support!");
			});
			$("button.preview").off().on('click', function () {
				var grid = $('#grid-spot').data("kendoGrid");
				console.log("clicked");
				alert("Not yet support!");
			});
			
			$("input[type='checkbox'].approveOnAir").off().on('change', function () {
				console.log("checbox changed" + this.checked);
				var trItem = $(this).closest("tr[role='row']");
				var uidItem = trItem.data('uid');
				var grid = $('#grid-spot').data("kendoGrid");
				var item = grid.dataSource.getByUid(uidItem);
				var itemIndex = spot_approval.util.findRowIndex(uidItem);
				item.approveOnAir = this.checked;
				item.index = itemIndex;
				SPOT_GRID_CHANGE = true; // for reload index
				grid.dataSource.fetch();
				grid.refresh;
				spot_approval.util.onUserModifiedGrid(true, this.dataset.spotid);
			});

			$("button.add-asset").off().on('click', function () {
				$("#modal .modal-content").load("Booking/Spot/AddSpotAsset/" + this.dataset.spotid, function () {

					$("#modal").modal("show");
				});
			});
			$("button.view-template").off().on('click', function () {
				$("#modal .modal-content").load("Booking/Spot/ViewTemplate/" + this.dataset.timebandid, function () {

					$("#modal").modal("show");
				});
			});
		},
		initBindEvent: function () {

			var timebandSliceOption = function (id, name) {
				this.name = name;
				this.id = id;
			};
			var addBookingViewModel = {
				timebandSliceOptions: ko.observableArray(),
				onTimeBandSelectChange: function (data, event) {
					if (event.target.value) {
						addBookingViewModel.timebandSliceOptions([]);
						$.ajax({
							url: "Manager/TimeBand/GetAllTimeBandSliceByTimeBandId",
							type: 'GET',
							data: { TimeBandId: event.target.value },
							success: function (response) {
								console.log(response);
								var data = response.data;
								$.each(data, function (i, v) {
									addBookingViewModel.timebandSliceOptions.push(
										new timebandSliceOption(v.id, v.name));
								});
							}
						});
					}
				}
			};

			ko.applyBindings(addBookingViewModel, $("#search-panel")[0]);

			$("#btn-search").on('click', function (e) {
				e.preventDefault();
				var grid = $("#grid-spot").data("kendoGrid");
				var dataSource = grid.dataSource;
				dataSource.read({ fromDate: $("#from-date").val(), todate: $("#to-date").val(), timeBandId: $("#TimeBandId").val(), timeBandSliceId: $("#TimeBandSliceId").val() });
			});

			function searchSpot() {
				$("#btn-search").click();
			};

			$("#TimeBandId").on("change", function (e) {
				searchSpot();
			});
			$("#TimeBandSliceId").on("change", function (e) {
				searchSpot();
			});
		}
	}
	return {
		init: spot_approval.init,
	}
});
