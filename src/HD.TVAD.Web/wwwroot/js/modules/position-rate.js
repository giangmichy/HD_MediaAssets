define(['module/manager'], function (manager) {

	var position_rate = {
		configs: {
		},
		init: function (configs) {
			var makeGrid = manager.common.makeGrid;
			makeGrid.init(configs);
			console.log("This in position_rate.init: ", this);
		},
	}
	return {
		init: position_rate.init,
	}
});
