define(['module/manager'], function (manager) {

	var contract = {
		configs: {
		},
		init: function (configs) {
			var makeGrid = manager.common.makeGrid;
			makeGrid.init(configs);
		},
	}
	return {
		init: contract.init,
	}
});
