define(['module/manager'], function (manager) {

	var retailPrice = {
		configs: {
		},
		init: function (configs) {
			var makeGrid = manager.common.makeGrid;
			makeGrid.init(configs);
			console.log("This in retailPrice.init: ", this);
		},
	}
	return {
		init: retailPrice.init,
	}
});
