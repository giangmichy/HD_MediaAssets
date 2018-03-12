define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {

	var AnnexContractType = function (id, name) {
		this.id = id;
		this.name = name;
	};
	
	var viewModel = function (configs) {
		return {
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
			sponsorProgramSelectShow: ko.observable(true),
			sponsorProgramId: ko.observable(configs.model.sponsorProgramId),
			annexContractTypeId: ko.observable(configs.model.annexContractTypeId),
			AnnexContractTypeSelects: ko.observableArray(),
			onSponsorProgramSelectChange: function (e) {
				var _this = this;
				GetDefaultAnnexContractTypeOfSponsorProgram(_this.sponsorProgramId());
			},
			onCreateBtnClick: function () {
				console.log("onCreateBtnClick");
				var _this = this;
				_this.network.createAnnexContract();
			},
			onSaveBtnClick: function () {
				console.log("onSaveBtnClick");
				if (confirm(configs.localizer.edit)) {
					$("#edit-contract-form").submit();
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
			},
			onImportBtnClick: function () {
				console.log("onImportBtnClick");

			},
			onEditFormSubmit: function (d, e) {
				var _this = this;
				console.log("onDetailFormSubmit");
				_this.network.editAnnexContract();
			},
			network: {
				editAnnexContract: function () {
					var form = $("#edit-contract-form");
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
										$("#edit-contract-form").animate({ opacity: 0.1 }, 0).animate({ opacity: 1 }, 200);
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
					var form = $("#edit-contract-form");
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
					}
					else
						alert(configs.localizer.inputNotValid);
				},
				deleteAnnexContract: function () {
					var form = $("#edit-contract-form");
					var deleteUrl = "Manager/AnnexContract/DeleteAPI";
					console.log(form.serialize());
					$.ajax({
						url: deleteUrl,
						method: form.attr('method'),
						data: form.serialize(),
						success: function (response) {
							console.log(response);
							if (typeof response == 'object') {
								if (response.Succeeded) {
									notification.show(response.Message);
									var urlPath = location.origin + '/Manager/Booking/' + configs.url.bookingType;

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
				findByCode: function (code) {
					var url = "Manager/AnnexContract/FindByCodeAPI"
					$.ajax({
						url: url,
						method: 'GET',
						data: { code: code, bookingType: configs.model.bookingType },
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
			},
		}
	}
	var editSponsorBooking = {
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
				sponsorProgramId: "",
				annexContractTypeId: "",
			}, 
			url: {
				bookingType: "",
			}
		},
		init: function (configs) {
			var _this = editSponsorBooking;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.applyBindings();
			GetRightAnnexContractTypes(configs.model.bookingType); // init
		},
		applyBindings: function () {
			var _this = this;
			//		ko.cleanNode($("#edit-contract-form")[0]);
			var _viewModel = new viewModel(_this.configs);
			window.__viewModel = _viewModel;
			ko.applyBindings(__viewModel, $("#edit-contract-form")[0]);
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
					__viewModel.annexContractTypeId(editSponsorBooking.configs.model.annexContractTypeId.toUpperCase()); // set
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
		init: editSponsorBooking.init
	}	

});