define(['module/detail-annex-contract', 'knockout'], function (detailAnnexContract, ko) {

	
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
					var createUrl = "Manager/RetailContract/CreateFromEditFormAPI";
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
	var editRetailBooking = {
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
			url: {
				bookingType: "",
			}
		},
		init: function (configs) {
			var _this = editRetailBooking;
			_this.configs = $.extend(true, {}, _this.configs, configs);
			_this.applyBindings();
		},
		applyBindings: function () {
			var _this = this;
			//		ko.cleanNode($("#edit-contract-form")[0]);
			var _viewModel = new viewModel(_this.configs);
			ko.applyBindings(_viewModel, $("#edit-contract-form")[0]);
		},

	}
	return {
		init: editRetailBooking.init
	}	

});