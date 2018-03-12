define(['module/make-grid-v2', 'module/search'], function (makeGrid, search) {

	var timeband = {
		configs: {
			filter: function (filterText) {
			}
		},
		init: function (configs) {
			var _this = timeband;
			$.extend(timeband.configs, configs);
			var _makeGrid = new makeGrid.make(); // get new instance
			_makeGrid.init(configs);
			search.init(_this.configs);
		},
		listByChannelId: function (channelId) {
			var url = "Manager/TimeBand/GetAllTimeBandByChannelId";
			var result = [];
			$.ajax({
				url: url,
				async: false,
				data: { channelId: channelId },
				success: function (response) {
					console.log(response);
					if (typeof response == 'object') {
						result = response;
					}
				},
				error: function () {
					alert('error');
				}
			});
			return result;
		}
	}
	return {
		init: timeband.init,
		listByChannelId: timeband.listByChannelId,
	}
});
