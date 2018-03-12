define(['jquery','kendo.notification.min'], function ($) {

	notification = $("#notification").kendoNotification()
		.data("kendoNotification");

	var submitForm = {
		configs: {
			formId: '',
			responseCallback: function (response) {
				console.log(response);
				if (typeof response == 'object') {
					if (response.result == "OK") {
						$("#modal").modal("hide");
						notification.show(response.message);
						setTimeout(function () {
							var grid = $(".k-grid").data('kendoGrid');
							if (grid) {
								if (response.id != "00000000-0000-0000-0000-000000000000")
									grid.options.settings.dataItemId = response.id;
								else
									if (response.data)
										grid.options.settings.dataItemId = response.data.Id;

								grid.dataSource.read();
							}
							var tree = $(".k-treelist").data('kendoTreeList');
							if (tree)
							{
								if (response.id != "00000000-0000-0000-0000-000000000000")
									tree.options.settings.dataItemId = response.id;
								else
									if (response.data)
										tree.options.settings.dataItemId = response.data.Id;

								tree.dataSource.read();
							}
						}, 300);
					}
					else {
						alert(response.message);
					}
				}
				else {
					alert(response);
				}
			}
		},
		init: function (configs) {
			var _this = submitForm;
			$.extend(_this.configs, configs);
			_this.parseValidate(_this.configs.formId);
			_this.bindEvents(_this.configs.formId);
		},
		bindEvents: function (formId) {
			$('#' + formId).off().on('submit', this.submit);
		},
		parseValidate: function (formId) {
			var form = $("#" + formId);
			form.removeData('validator');
			form.removeData('unobtrusiveValidation');
			$.validator.unobtrusive.parse(form);
		},
		submit: function (e) {
			//	e.preventDefault;
			var form = $(this);
			var _this = submitForm;
			if (form.valid()) {
				$.ajax({
					url: form.attr("action"),
					type: form.attr('method'),
					data: form.serialize(),
					success: _this.configs.responseCallback,
					statusCode: {
						404: function () {
							alert("page not found");
						},
						401: function () {
							//	alert("Session timeout, please login again!");
							//	var returnUrl = location.origin + "/Home/Auth/LogIn?ReturnUrl=" + location.pathname;
							//	location.replace(returnUrl);
						}
					}
				});
			}
			else {
				//	alert("Try again please!");
			}
			return false;
		},
	};
	return {
		init: submitForm.init
	}
});