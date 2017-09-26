define(['module/manager'], function (manager) {

	var retailSpotBooking = {
		configs: {
		},
		init: function (configs) {
			var makeTree = manager.common.makeGrid;
			makeTree.init(configs);
		},
	}
	return {
		init: retailSpotBooking.init,
	}
});
