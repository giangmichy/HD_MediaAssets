define(['module/make-grid', 'module/search'], function (makeGrid, search) {

	var customer = {
		configs: {
			filter: function (filterText) {
			}
		},
		init: function (configs) {
			var _this = customer;
			$.extend(_this.configs, configs);
			makeGrid.init(configs);
			search.init(_this.configs);
		},
	}
	return {
		init: customer.init,
	}
});
