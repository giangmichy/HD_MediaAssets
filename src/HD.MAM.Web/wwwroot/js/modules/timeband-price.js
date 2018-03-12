define(['module/make-grid', 'module/search'], function (makeGrid, search) {

	var timeBandPrice = {
		configs: {
			filter: function (filterText) {
			}
		},
		init: function (configs) {
			var _this = timeBandPrice;
			$.extend(_this.configs, configs);
			makeGrid.init(configs);
			search.init(_this.configs);
		},
	}
	return {
		init: timeBandPrice.init,
	}
});
