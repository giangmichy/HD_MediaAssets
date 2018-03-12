define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {

	var Contract = function (id, name) {
		this.id = id;
		this.name = name;
	};
	
	var viewModel = function (model, bookingTypeUrl) {
		var _this = this;
		var initcontractSelects = [];
		this.contractId = ko.observable();
		this.customerId = ko.observable();
		this.contractSelects = ko.observableArray(initcontractSelects);
		this.code = ko.observable(model.code);
		this.onCustomerChange = function () {
			var customerId = _this.customerId();
			GetAllContractByCustomerId(customerId);
		};
		this.onCodeKeyUp = function (d, e) {
			if (e.keyCode == 13) {
				detailAnnexContract.findByCode(_this.code(), model.bookingType, bookingTypeUrl);
				return false; // ignore default event
			}
			return false;
		};
		this.onCreateBtnClick = function () {
			var _this = this;
			var form = $("#create-contract-form");
			form.submit();
		};
		this.onCreateFormSubmit = function (d, e) {
			var _this = this;
			createAnnexContract();
		};
		function createAnnexContract () {
			var form = $("#create-contract-form");
			console.log(form.serialize());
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
								var urlPath = location.href + '/' + response.Id;
								window.location = urlPath;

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
				alert(localizer["Input not valid"]);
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
		}
	}
	var createNormalBooking = {
		configs: {
			model: {
				id: '',
				bookingType: 0,
				code: "",
			},
			url: {
				bookingType: "",
			}
		},
		init: function (configs) {
			var _this = createNormalBooking;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.applyBindings();
		},
		applyBindings: function () {
			var _this = this;
			var _viewModel = new viewModel(_this.configs.model, _this.configs.url.bookingType);
			ko.applyBindings(_viewModel, $("#create-contract-form")[0]);
		},

	}
	return {
		init: createNormalBooking.init
	}	

});