define(['module/manager', 'knockout'], function (manager, ko) {

	var detailAnnexContract = {
		findByCode: function (code, bookingType, bookingTypeUrl) {
			var url = "Manager/AnnexContract/FindByCodeAPI"
			$.ajax({
				url: url,
				method: 'GET',
				data: { code: code, bookingType: bookingType },
				success: function (response) {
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
				},
				error: function () {

				}
			});
		},
		editAnnexContract: function (url, data, responseCallback) {
			$.ajax({
				url: url,
				method: "POST",
				data: data,
				success: function (response) {
					responseCallback(response);
				},
				error: function () {

				}
			});
		},
		createAnnexContract: function (url, data, responseCallback, bookingTypeUrl) {
			$.ajax({
				url: url,
				method: 'POST',
				data: data,
				success: function (response) {
					responseCallback(response, bookingTypeUrl);
				},
				error: function () {

				}
			})
		},
		deleteAnnexContract: function (url, data, responseCallback, bookingTypeUrl) {
			$.ajax({
				url: url,
				method: 'POST',
				data: data,
				success: function (response) {
					responseCallback(response, bookingTypeUrl);
				},
				error: function () {

				}
			});
		}
	}

	return {
		findByCode: detailAnnexContract.findByCode,
		editAnnexContract: detailAnnexContract.editAnnexContract,
		createAnnexContract: detailAnnexContract.createAnnexContract,
		deleteAnnexContract: detailAnnexContract.deleteAnnexContract
	};

});