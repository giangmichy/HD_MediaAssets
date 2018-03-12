define(['module/manager', 'module/search'], function (manager, search) {

	var annexContractPrice = {
		configs: {
		},
		init: function (configs) {
			var _this = annexContractPrice;
			$.extend(_this.configs, configs);
			var makeGrid = manager.common.makeGrid;
			makeGrid.init(configs);
			search.init(_this.configs);
		},
	}
	return {
		init: annexContractPrice.init,
	}
});
