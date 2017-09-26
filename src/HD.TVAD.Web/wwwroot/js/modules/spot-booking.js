define(['module/manager'], function (manager) {

	var spotBooking = {
		configs: {
		},
		init: function (configs) {
			var makeTree = manager.common.makeGrid;
			makeTree.init(configs);
		},
	}
	return {
		init: spotBooking.init,
	}
});
