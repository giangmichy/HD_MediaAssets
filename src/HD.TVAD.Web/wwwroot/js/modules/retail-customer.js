define(['module/manager'], function (manager) {

	var retailCustomer = {
		configs: {
		},
		init: function (configs) {
			var makeTree = manager.common.makeGrid;
			makeTree.init(configs);
		},
	}
	return {
		init: retailCustomer.init,
	}
});
