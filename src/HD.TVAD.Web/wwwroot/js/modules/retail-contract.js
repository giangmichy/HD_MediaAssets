define(['module/manager'], function (manager) {

	var retailContract = {
		configs: {
		},
		init: function (configs) {
			var makeTree = manager.common.makeGrid;
			makeTree.init(configs);
		},
	}
	return {
		init: retailContract.init,
	}
});
