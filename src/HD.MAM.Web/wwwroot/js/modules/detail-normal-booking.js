define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {

	var contractSelects = [];
	var initContracts = [];
	var Contract = function (id, name) {
		this.id = id;
		this.name = name;
	};
	
	var viewModel = function (configs) {
		return {
			contractId: ko.observable(configs.model.contractId),
			contractSelects: ko.observableArray(configs.initContracts),
			customerId: ko.observable(configs.model.customerId),
			onCustomerChange: function () {
				var _this = this;
				var customerId = _this.customerId();
				_this.GetAllContractByCustomerId(customerId);
			},
			code: ko.observable(configs.model.code),
			onCodeKeyUp: function (d, e) {
				console.log("onCodeKeyUp");
				var _this = this;
				if (e.keyCode == 13) {
					_this.network.findByCode(_this.code());
					return false; // ignore default event
				}
				return false;
			},
			onCreateBtnClick: function () {
				console.log("onCreateBtnClick");
				var _this = this;
				_this.network.createAnnexContract();
			},
			onSaveBtnClick: function () {
				console.log("onSaveBtnClick");
				if (confirm(configs.localizer.edit)) {
					$("#detail-form").submit();
				}
			},
			onDeleteBtnClick: function () {
				console.log("onDeleteBtnClick");
				var _this = this;
				if (confirm(configs.localizer.delete)) {
					_this.network.deleteAnnexContract();
				}
				else {

				}

			},
			onManageBtnClick: function () {
				console.log("onManageBtnClick");
			//	var urlPath = location.origin + "/Manager/Booking/CreateSpotBooking/" + model.id;
			//	window.location = urlPath;
			},
			onImportBtnClick: function () {
				console.log("onImportBtnClick");

			},
			onDetailFormSubmit: function (d, e) {
				var _this = this;
				console.log("onDetailFormSubmit");
				_this.network.editAnnexContract();
			},
			printContractOption: {
				optionChecked: ko.observable("selected"),
				month: ko.observable(),
				onOkClick: function () {
					var _this = this; // printContractOption
					var option = _this.optionChecked();
					var month = _this.month();
					console.log(option);
					console.log(month);
					var urlPath = "";
					switch (option) {
						case "selected":
							var grid = $("#grid").data("kendoGrid");
							var rowSelect = grid.select();
							var selectedItem = grid.dataItem(rowSelect);
							urlPath = location.origin + '/Report/Report/BroadcastCertificateWithValueContract/' + selectedItem.id;
							window.open(urlPath, '_blank');
							break;
						case "selecteds":
							var itemChecked = $('input.contract[type="checkbox"]:checked');
							if (itemChecked.length > 1) {
								var query = "?";
								itemChecked.each(function (i, v) {
									query += '&ids=' + v.dataset.id;
								});
								urlPath = location.origin + '/Report/Report/BroadcastCertificateWithValueSomeContract' + query;
								window.open(urlPath, '_blank');
							}
							else
								alert("Select contracts please!");

							break;
						case "inMonth":
							_this.network.getAnnexContractsInMonth(month, _this);
							break;
						default:
							alert("Select option please!");
							break;
					}
					$("#print-contract-modal").modal('hide');
				},
				printContractInMonthAction(contracts) {
					if (contracts.length > 0) {
						var query = "?";
						$.each(contracts, function (i, v) {
							query += '&ids=' + v.Id;
						});
						urlPath = location.origin + '/Report/Report/BroadcastCertificateWithValueSomeContract' + query;
						window.open(urlPath, '_blank');
					}
					else
						alert("No contract!");
				},
				network: {
					getAnnexContractsInMonth: function (month, _this) {
						$.ajax({
							url: "/Manager/AnnexContract/GetAnnexContractInMonth",
							method: 'GET',
							data: {
								month: month,
								bookingType: model.bookingType
							},
							success: function (response) {
								debugger;
								console.log(response);
								if (typeof response == 'object') {
									var data = response;
									_this.printContractInMonthAction(data);

								}
								else {
									alert(response);
								}
							}
						});
					}
				}

			},
			onPrintContractBtnClick: function () {
				console.log("onPrintContractBtnClick");
				$("#print-contract-modal").modal('show');
			},
			printCertificateOption: {
				optionChecked: ko.observable("selected"),
				month: ko.observable(),
				onOkClick: function () {
					var _this = this; // printContractOption
					var option = _this.optionChecked();
					var month = _this.month();
					console.log(option);
					console.log(month);
					var urlPath = "";
					switch (option) {
						case "selected":
							var grid = $("#grid").data("kendoGrid");
							var rowSelect = grid.select();
							var selectedItem = grid.dataItem(rowSelect);
							urlPath = location.origin + '/Report/Report/BroadcastCertificate/' + selectedItem.id;
							window.open(urlPath, '_blank');
							break;
						case "selecteds":
							var itemChecked = $('input.contract[type="checkbox"]:checked');
							if (itemChecked.length > 1) {
								var query = "?";
								itemChecked.each(function (i, v) {
									query += '&ids=' + v.dataset.id;
								});
								urlPath = location.origin + '/Report/Report/BroadcastCertificateSomeContract' + query;
								window.open(urlPath, '_blank');
							}
							else
								alert("Select contracts please!");

							break;
						case "inMonth":
							_this.network.getAnnexContractsInMonth(month, _this);
							break;
						default:
							alert("Select option please!");
							break;
					}

					$("#print-certificate-modal").modal('hide');
				},
				printContractInMonthAction(contracts) {
					if (contracts.length > 0) {
						var query = "?";
						$.each(contracts, function (i, v) {
							query += '&ids=' + v.Id;
						});
						urlPath = location.origin + '/Report/Report/BroadcastCertificateSomeContract' + query;
						window.open(urlPath, '_blank');
					}
					else
						alert("No contract!");
				},
				network: {
					getAnnexContractsInMonth: function (month, _this) {
						$.ajax({
							url: "/Manager/AnnexContract/GetAnnexContractInMonth",
							method: 'GET',
							data: {
								month: month,
								bookingType: model.bookingType
							},
							success: function (response) {
								debugger;
								console.log(response);
								if (typeof response == 'object') {
									var data = response;
									_this.printContractInMonthAction(data);

								}
								else {
									alert(response);
								}
							}
						});
					}
				}
			},
			onPrintCertificateBtnClick: function () {
				console.log("onPrintCertificateBtnClick");
				$("#print-certificate-modal").modal('show');
			},
			network: {
				editAnnexContract: function () {
					var form = $("#detail-form");
					if (form.valid()) {
						$.ajax({
							url: form.attr('action'),
							method: form.attr('method'),
							data: form.serialize(),
							success: function (response) {
								console.log(response);
								if (typeof response == 'object') {
									if (response.Succeeded) {
										notification.show(response.Message);
										$("#detail-panel-body").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);

									}
									else {
										alert(response.Message);
									}
								}
								else {
									alert(response);
								}
							},
							error: function () {

							}
						});

					}
					else
						alert(configs.localizer.inputNotValid);
				},
				createAnnexContract: function () {
					var form = $("#detail-form");
					var createUrl = "Manager/AnnexContract/CreateAPIFromEditForm";
					if (form.valid()) {
						$.ajax({
							url: createUrl,
							method: form.attr('method'),
							data: form.serialize(),
							success: function (response) {
								console.log(response);
								if (typeof response == 'object') {
									if (response.Succeeded) {
										notification.show(response.Message);
										var urlPath = '/AnnexContract/'+ configs.url.controller +'/Detail/' + response.Id
										$('#detail-panel-body').load(urlPath, function () {
											$("#detail-panel-body").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
										});
										//	refreshGrid(response.Id);

									}
									else {
										alert(response.Message);
									}
								}
								else {
									alert(response);
								}
							},
							error: function () {

							}
						});
					}
					else
						alert(configs.localizer.inputNotValid);
				},
				deleteAnnexContract: function () {
					var form = $("#detail-form");
					var deleteUrl = "Manager/AnnexContract/DeleteAPI";
					$.ajax({
						url: deleteUrl,
						method: form.attr('method'),
						data: form.serialize(),
						success: function (response) {
							console.log(response);
							if (typeof response == 'object') {
								if (response.Succeeded) {
									notification.show(response.Message);
									refreshGrid();
								}
								else {
									alert(response.Message);
								}
							}
							else {
								alert(response);
							}
						},
						error: function () {

						}
					});
				},
				findByCode: function (code) {
					var url = "/Manager/AnnexContract/FindByCodeAPI";
					$.ajax({
						url: url,
						method: 'GET',
						data: {
							code: code,
							bookingType: configs.model.bookingType
						},
						success: function (response) {
							console.log(response);
							if (typeof response == 'object') {
								if (response.Succeeded) {
									notification.show(response.Message);
									var urlPath = '/AnnexContract/' + configs.url.controller + '/Detail/' + response.Id
									$('#detail-panel-body').load(urlPath);
								}
								else {
									alert(response.Message);
								}
							}
							else {
								alert(response);
							}
						},
						error: function () {

						}
					});
				},
			},
			GetAllContractByCustomerId: function (customerId) {
				var _this = this;
				$.ajax({
					url: "Manager/Contract/GetAllContractByCustomerId",
					type: 'get',
					dataType: 'json',
					data: { customerId: customerId },
					success: function (response) {
						console.log(response);
						if (typeof response == 'object') {
							var contracts = response;
							_this.contractSelects([]);
							$.each(contracts, function (i, v) {
								_this.contractSelects.push(new Contract(v.Id, v.Code));
							});
						}
					}
				});
			}
		}
	}
	var detailNormalBooking = {
		configs: {
			localizer: {
				delete: "",
				edit: "",
				inputNotValid: "",
				choose: "",
			},
			model: {
				id: '',
				bookingType: 0,
				code: "",
				customerId: '123',
				contractId: '',
			}, 
			contractSelects: [],
			initContracts: [],
			url: {
				controller: "",
			}
		},
		init: function (configs) {
			var _this = detailNormalBooking;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.initContractSelect();
			_this.applyBindings();
		},
		initContractSelect: function () {
			var _this = this;
			initContracts = [];
			$.each(_this.configs.contractSelects, function (i, v) {
				initContracts.push(new Contract(v.Value, v.Text));
			});
			_this.configs.initContracts = initContracts;
			_this.configs.contractSelects = []; // clean
		},
		applyBindings: function () {
			var _this = this;
			//		ko.cleanNode($("#detail-form")[0]);
			var _viewModel = new viewModel(_this.configs);
			ko.applyBindings(_viewModel, $("#detail-form")[0]);
		},

	}

	function refreshGrid(id) {
		var grid = $("#grid").data("kendoGrid");
		grid.options.settings.dataItemId = id;
		if (grid)
			grid.dataSource.read();

		grid.options.settings.dataItemId = '';
	}
	return {
		init: detailNormalBooking.init
	}	

});