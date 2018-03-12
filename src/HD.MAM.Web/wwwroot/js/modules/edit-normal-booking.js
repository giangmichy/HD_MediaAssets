define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {
	function editSuccessCallback (response) {
		console.log(response);
		if (typeof response == 'object') {
			if (response.Succeeded) {
				notification.show(response.Message);
				$("#edit-contract-form").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
			}
			else {
				alert(response.Message);
			}
		}
		else {
			alert(response);
		}
	}
	function createSuccessCallback(response, bookingTypeUrl) {
		console.log(response);
		if (typeof response == 'object') {
			if (response.Succeeded) {
				notification.show(response.Message);
				var urlPath = location.origin + '/Manager/Booking/' + bookingTypeUrl + '/' + response.Id;
				window.location = urlPath;
			}
			else {
				alert(response.Message);
			}
		}
		else {
			alert(response);
		}
	}
	function deleteSuccessCallback(response, bookingTypeUrl) {
		console.log(response);
		if (typeof response == 'object') {
			if (response.Succeeded) {
				notification.show(response.Message);
				var urlPath = location.origin + '/Manager/Booking/' + bookingTypeUrl;
				window.location = urlPath;
			}
			else {
				alert(response.Message);
			}
		}
		else {
			alert(response);
		}
	}
	var contractSelects = [];
	var initContracts = [];
	var Contract = function (id, name) {
		this.id = id;
		this.name = name;
	};
	var viewModel = function (configs) {
		var _this = this;
		this.contractId = ko.observable(configs.model.contractId);
		this.contractSelects = ko.observableArray(configs.initContracts);
		this.customerId = ko.observable(configs.model.customerId);
		this.onCustomerChange = function () {
			var customerId = _this.customerId();
			GetAllContractByCustomerId(customerId);
		};
		this.code = ko.observable(configs.model.code);
		this.onCodeKeyUp = function (d, e) {
			var _this = this;
			if (e.keyCode == 13) {
				detailAnnexContract.findByCode(_this.code(), configs.model.bookingType, configs.url.bookingType);
				return false; // ignore default event
			}
			return false;
		};
		this.onCreateBtnClick = function () {
			var form = $("#edit-contract-form");
			if (form.valid()) {
				var data = form.serialize();
				var url = "Manager/AnnexContract/CreateAnnexContractAPI";
				detailAnnexContract.createAnnexContract(url, data, createSuccessCallback, configs.url.bookingType);
			}
		};
		this.onSaveBtnClick = function () {
			if (confirm(localizer["Edit"])) {
				var form = $("#edit-contract-form");
				if (form.valid()) {
					var data = form.serialize();
					var url = form.attr('action');
					detailAnnexContract.editAnnexContract(url, data, editSuccessCallback);
				}
			}
		};
		this.onDeleteBtnClick = function () {
			if (confirm(localizer["Delete"])) {
				var form = $("#edit-contract-form");
				if (form.valid()) {
					var data = form.serialize();
					var url = "Manager/AnnexContract/DeleteAPI";
					detailAnnexContract.deleteAnnexContract(url, data, deleteSuccessCallback, configs.url.bookingType );
				}
			}

		};
		function GetAllContractByCustomerId(customerId) {
			$.ajax({
				url: "Manager/Contract/GetAllContractByCustomerId",
				type: 'get',
				dataType: 'json',
				data: { customerId: customerId },
				success: function (response) {
					console.log(response);
					if (typeof response == 'object') {
						var contracts = response;
						var contractSelects = $.map(contracts, function (v, i) {
							return new Contract(v.Id, v.Code);
						});
						_this.contractSelects(contractSelects);
					}
				}
			});
		};
	}


	var editNormalBooking = {
		configs: {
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
				bookingType: "",
			}
		},
		init: function (configs) {
			var _this = editNormalBooking;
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
		},
		applyBindings: function () {
			var _this = this;
			//		ko.cleanNode($("#edit-contract-form")[0]);
			var _viewModel = new viewModel(_this.configs);
			ko.applyBindings(_viewModel, $("#edit-contract-form")[0]);
		},

	}
	return {
		init: editNormalBooking.init
	}	

});