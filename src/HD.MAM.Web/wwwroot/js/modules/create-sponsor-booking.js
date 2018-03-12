define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {

	var AnnexContractType = function (id, name) {
		this.id = id;
		this.name = name;
	};
	
	var viewModel = function (configs) {
		var initSelects = [];
		initSelects.push(new AnnexContractType('', configs.localizer.choose));
		return {
			annexContractTypeId: ko.observable(),
			AnnexContractTypeSelects: ko.observableArray(),
			sponsorProgramId: ko.observable(),
			onSponsorProgramSelectChange: function (e) {
				var _this = this;
				GetDefaultAnnexContractTypeOfSponsorProgram(_this.sponsorProgramId());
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
				var form = $("#create-contract-form");
				form.submit();
			},
			onCreateFormSubmit: function (d, e) {
				var _this = this;
				console.log("onCreateFormSubmit");
				_this.network.createAnnexContract();
			},
			network: {
				createAnnexContract: function () {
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
						alert(configs.localizer.inputNotValid);
				},
				findByCode: function (code) {
					var url = "Manager/AnnexContract/FindByCodeAPI"
					$.ajax({
						url: url,
						method: 'GET',
						data: { code: code, bookingType: configs.bookingType },
						success: function (response) {
							console.log(response);
							if (typeof response == 'object') {
								if (response.Succeeded) {
									notification.show(response.Message);
									var urlPath = location.origin + '/Manager/Booking/' + configs.url.bookingType + '/' + response.Id;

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
				},
			}
		}
	}
	var createSponsorBooking = {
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
			},
			bookingType: 0,
			url: {
				bookingType: "",
			}
		},
		init: function (configs) {
			var _this = createSponsorBooking;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.applyBindings();
			GetRightAnnexContractTypes(configs.bookingType); // init
		},
		applyBindings: function () {
			var _this = this;
			//		ko.cleanNode($("#edit-contract-form")[0]);
			var _viewModel = new viewModel(_this.configs);
			window.__viewModel = _viewModel; // export global
			ko.applyBindings(__viewModel, $("#create-contract-form")[0]);
		},

	}

	function GetRightAnnexContractTypes(bookingTypeId) {

		$.ajax({
			url: "Manager/AnnexContract/GetRightAnnexContractTypeByBookingTypeId",
			type: 'get',
			dataType: 'json',
			data: { bookingTypeId: bookingTypeId },
			success: function (response) {
				console.log(response);
				if (typeof response == 'object') {
					$.each(response.Data, function (i, v) {
						__viewModel.AnnexContractTypeSelects.push(new AnnexContractType(v.Id.toUpperCase(), v.Name));
					});
				//	__viewModel.annexContractTypeId(createSponsorBooking.configs.model.annexContractTypeId.toUpperCase()); // set
				}
			}
		});
	}
	function GetDefaultAnnexContractTypeOfSponsorProgram(sponsorProgramId) {

		$.ajax({
			url: "Manager/SponsorProgram/GetDefaultAnnexContractTypeOfSponsorProgram",
			type: 'get',
			dataType: 'json',
			data: { sponsorProgramId: sponsorProgramId },
			success: function (response) {
				console.log(response);
				if (typeof response == 'string') {
					var annexContractTypeId = response.toUpperCase();
					console.log(annexContractTypeId);
					__viewModel.annexContractTypeId(annexContractTypeId);
				}
				if (typeof response == 'number') { // program not has default contract type
					console.log(response);
					__viewModel.annexContractTypeId("");
				}
			}
		});
	}
	return {
		init: createSponsorBooking.init
	}	

});